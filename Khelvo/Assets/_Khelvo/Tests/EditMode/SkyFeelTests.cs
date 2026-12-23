using System;
using System.Linq;
using Khelvo.Core;
using Khelvo.Games.TowerStack;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Khelvo.Tests
{
    /// <summary>Sky Stack's sounds, words, text movement and own look.</summary>
    public sealed class SkyFeelTests
    {
        private const int Rate = 48000;

        [Test]
        public void Sine_HasTheRightPitchLoudnessAndEnd()
        {
            float[] tone = new ToneMaker(0.4, Rate).Sine(660, 660, 0.35, 0.12).Samples;
            Assert.That(tone.Max(), Is.EqualTo(0.12f).Within(0.005f));
            Assert.That(tone.Skip((int)(0.349 * Rate)).All(sample => Math.Abs(sample) < 0.001f), Is.True);

            int rises = Enumerable.Range(1, Rate / 10).Count(i => tone[i - 1] <= 0f && tone[i] > 0f);
            Assert.That(rises, Is.EqualTo(66).Within(1));
        }

        [Test]
        public void DelayedNote_IsSilentUntilItStarts()
        {
            float[] tone = new ToneMaker(0.6, Rate).Sine(990, 990, 0.45, 0.1, 0.11).Samples;
            Assert.That(tone.Take((int)(0.11 * Rate)).All(sample => sample == 0f), Is.True);
            Assert.That(tone.Max(), Is.GreaterThan(0.09f));
        }

        [Test]
        public void EverySound_IsQuietAndNeverBroken()
        {
            float[] sounds = new ToneMaker(0.27, Rate).Buzz(220, 110, 0.25, 0.06).Samples
                .Concat(new ToneMaker(0.07, Rate).Click(0.03, 2600, 3, 0.28).Sine(1900, 1500, 0.05, 0.096).Samples)
                .ToArray();
            Assert.That(sounds.All(sample => Math.Abs(sample) < 0.5f), Is.True);
            Assert.That(sounds.Any(sample => Math.Abs(sample) > 0.05f), Is.True);
        }

        [Test]
        public void PerfectText_StartsAndEndsInvisible()
        {
            Assert.That(PerfectMotion.At(0f).opacity, Is.EqualTo(0f).Within(0.01f));
            Assert.That(PerfectMotion.At(0f).size, Is.EqualTo(0.85f).Within(0.01f));
            Assert.That(PerfectMotion.At(0.1f).opacity, Is.EqualTo(1f).Within(0.05f));
            Assert.That(PerfectMotion.At(PerfectMotion.Seconds).opacity, Is.EqualTo(0f).Within(0.01f));
            Assert.That(PerfectMotion.At(PerfectMotion.Seconds).height, Is.EqualTo(22f).Within(0.1f));
        }

        [Test]
        public void Words_MatchTheSpec()
        {
            Assert.That(SkyWords.Perfect(1), Is.EqualTo("PERFECT"));
            Assert.That(SkyWords.Perfect(3), Is.EqualTo("PERFECT ×3"));
            Assert.That(SkyWords.Streak(0), Is.EqualTo("—"));
            Assert.That(SkyWords.Streak(2), Is.EqualTo("×2"));

            ResultWords words = SkyWords.Result(12, 34, 5, Color.grey, Color.white);
            Assert.That(words.SmallLine, Is.EqualTo("TOWER DOWN"));
            Assert.That(words.Title, Is.EqualTo("12 high"));
            Assert.That(words.PlayAgain, Is.EqualTo("Stack again"));
            string plain = System.Text.RegularExpressions.Regex.Replace(words.Body, "<[^>]+>", "");
            Assert.That(plain, Is.EqualTo("Score 34 · best perfect streak 5"));
        }

        [Test]
        public void OnlySkyStack_HasItsOwnLook()
        {
            var catalogue = AssetDatabase.LoadAssetAtPath<GameCatalogue>("Assets/_Khelvo/Settings/GameCatalogue.asset");
            foreach (GameDefinition game in catalogue.Games)
            {
                bool isSkyStack = game.Id == "tower-stack";
                Assert.That(game.Theme != null, Is.EqualTo(isSkyStack), game.name);
                Assert.That(game.ShowsOwnScore, Is.EqualTo(isSkyStack), game.name);
                Assert.That(game.RecordsVersion, Is.EqualTo(isSkyStack ? 2 : 1), game.name);
            }

            Assert.That(catalogue.Games.Single(game => game.Id == "tower-stack").DisplayName, Is.EqualTo("Sky Stack"));
        }

        [Test]
        public void SharedTheme_ChangesNoFontsOrPictures()
        {
            var shared = AssetDatabase.LoadAssetAtPath<KhelvoTheme>("Assets/_Khelvo/Settings/KhelvoTheme.asset");
            foreach (ThemeTextSize size in Enum.GetValues(typeof(ThemeTextSize)))
            {
                Assert.That(shared.GetTextLook(size, false).font == null, Is.True);
                Assert.That(shared.GetTextLook(size, true).font == null, Is.True);
            }

            foreach (ThemeColor color in Enum.GetValues(typeof(ThemeColor)))
            {
                Assert.That(shared.GetSprite(color) == null, Is.True);
            }
        }
    }
}
