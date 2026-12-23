using System.Collections.Generic;
using System.Linq;
using Khelvo.App;
using Khelvo.Core;
using Khelvo.Games.DotsAndBoxes;
using Khelvo.Games.HandCricket;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Tests
{
    /// <summary>The shared neon look, the bar inside games, and the lobby's motion.</summary>
    public sealed class SharedLookTests
    {
        private const string Root = "Assets/_Khelvo/";

        private static KhelvoTheme Theme => AssetDatabase.LoadAssetAtPath<KhelvoTheme>(Root + "Settings/KhelvoTheme.asset");

        [Test]
        public void EveryTextSize_HasAFont()
        {
            foreach (ThemeTextSize size in System.Enum.GetValues(typeof(ThemeTextSize)))
            {
                Assert.That(Theme.GetTextLook(size, false).font != null, Is.True, size.ToString());
                Assert.That(Theme.GetTextLook(size, true).font != null, Is.True, size.ToString());
            }
        }

        [Test]
        public void Fonts_HaveEveryLetterTheGamesWrite()
        {
            string credits = AssetDatabase.LoadAssetAtPath<TextAsset>(Root + "Settings/Credits.txt").text;
            var match = new HandCricketMatch(MatchFormat.Classic, Khelvo.Games.HandCricket.Side.Player);
            string words = credits + HandCricketText.Situation(match) + HandCricketText.Record(new HandCricketRecord(), CpuDifficulty.Easy)
                + DotsText.Record(new DotsRecord(), CpuDifficulty.Hard, BoardSize.Small)
                + DotsText.Turn(Khelvo.Games.DotsAndBoxes.Side.Cpu) + "3 + 2 = 5, odd (Medium) 12,480 You vs CPU? 1.2";
            AssertHasLetters(Theme.GetTextLook(ThemeTextSize.Detail, false), words);
            AssertHasLetters(Theme.GetTextLook(ThemeTextSize.Name, false), words);
            AssertHasLetters(Theme.GetTextLook(ThemeTextSize.Number, false), words);
        }

        [TestCase("Scenes/Home.unity")]
        [TestCase("Scenes/GameShell.unity")]
        [TestCase("Games/NumberMerge/NumberMerge.unity")]
        [TestCase("Games/HandCricket/HandCricket.unity")]
        [TestCase("Games/DotsAndBoxes/DotsAndBoxes.unity")]
        [TestCase("Games/TowerStack/TowerStack.unity")]
        public void WordsInTheScene_UseOurFontsAndHaveEveryLetter(string path)
        {
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenPreviewScene(Root + path);
            try
            {
                IEnumerable<TMP_Text> texts = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<TMP_Text>(true));
                foreach (TMP_Text text in texts)
                {
                    Assert.That(AssetDatabase.GetAssetPath(text.font), Does.StartWith(Root), text.name);
                    bool isUpper = (text.fontStyle & FontStyles.UpperCase) != 0;
                    AssertHasLetters(text.font, isUpper ? text.text.ToUpperInvariant() : text.text, text.name);
                }
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        [Test]
        public void TopBar_HasBigButtonsAndCatchesTouches()
        {
            var bar = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefabs/GameTopBar.prefab");
            Button[] buttons = bar.GetComponentsInChildren<Button>(true);
            Assert.That(buttons.Length, Is.EqualTo(2));
            foreach (Button button in buttons)
            {
                // 48 dp is 144 units on a phone 720 pixels wide, where the canvas is 1080 units.
                var size = button.GetComponent<LayoutElement>();
                Assert.That(size.preferredWidth, Is.GreaterThanOrEqualTo(144f));
                Assert.That(size.preferredHeight, Is.GreaterThanOrEqualTo(144f));
            }

            Assert.That(bar.transform.Find("TouchBlocker").GetComponent<Image>().raycastTarget, Is.True);
            Assert.That(((RectTransform)bar.transform).sizeDelta.y, Is.LessThanOrEqualTo(220f), "Games leave 220 units free.");
        }

        [Test]
        public void Cards_AreAllInPlaceWithinFourTenthsOfASecond()
        {
            Assert.That(CardMotion.LongestEntrance, Is.LessThan(0.4f));
            for (int order = 0; order < 25; order++)
            {
                Assert.That(CardMotion.Entrance(0f, order), Is.EqualTo(0f));
                Assert.That(CardMotion.Entrance(CardMotion.LongestEntrance + 0.001f, order), Is.EqualTo(1f));
            }

            Assert.That(CardMotion.Entrance(0.1f, 0), Is.GreaterThan(CardMotion.Entrance(0.1f, 3)));
        }

        private static void AssertHasLetters(TextLook look, string words) =>
            AssertHasLetters(look.font, look.upperCase ? words.ToUpperInvariant() : words, look.font.name);

        private static void AssertHasLetters(TMP_FontAsset font, string words, string where)
        {
            string plain = System.Text.RegularExpressions.Regex.Replace(words, "<.*?>|[\\r\\n]", string.Empty);
            string missing = new string(plain.Distinct().Where(letter => !font.HasCharacter(letter)).ToArray());
            Assert.That(missing, Is.Empty, $"{where}: {font.name}");
        }
    }
}
