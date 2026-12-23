using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Khelvo.App;
using Khelvo.Core;
using Khelvo.Games.DotsAndBoxes;
using Khelvo.Games.HandCricket;
using Khelvo.Games.NumberMerge;
using Khelvo.Games.TowerStack;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Khelvo.Tests
{
    /// <summary>The cards, the game to continue, and the layout of the lobby.</summary>
    public sealed class LobbyTests
    {
        private string folder;
        private SaveStore store;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "KhelvoTests-" + Guid.NewGuid().ToString("N"));
            store = new SaveStore(folder);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }

        [Test]
        public void EveryGame_IsNewUntilItIsPlayed()
        {
            foreach (GameDefinition game in Games)
            {
                GameCardInfo info = Read(game.Id);
                Assert.That(info.Detail, Is.EqualTo("New"), game.name);
                Assert.That(info.CanContinue, Is.False, game.name);
            }

            Assert.That(Directory.Exists(folder), Is.False, "Reading must not write anything.");
        }

        [Test]
        public void Details_UseCommasAndTheRightWord()
        {
            Assert.That(GameCardInfo.ForScore(12480).Detail, Is.EqualTo("Best 12,480"));
            Assert.That(GameCardInfo.ForWins(1, 3).Detail, Is.EqualTo("1 win"));
            Assert.That(GameCardInfo.ForWins(0, 3).Detail, Is.EqualTo("0 wins"));
            Assert.That(GameCardInfo.ForWins(1200, 3000).Detail, Is.EqualTo("1,200 wins"));
        }

        [Test]
        public void NumberMerge_CanContinueOnlyAGameWithPoints()
        {
            var state = new NumberMergeState { cells = new int[16], score = 0 };
            state.cells[0] = state.cells[1] = 2;
            Slot("number-merge").Write(NumberMergeGame.SaveVersion, state);
            Assert.That(Read("number-merge").CanContinue, Is.False);

            state.score = 3240;
            Slot("number-merge").Write(NumberMergeGame.SaveVersion, state);
            Assert.That(Read("number-merge", 5000).Unfinished, Is.EqualTo("Score 3,240"));
            Assert.That(Read("number-merge", 5000).Detail, Is.EqualTo("Best 5,000"));
        }

        [Test]
        public void HandCricket_AddsWinsOfEveryDifficultyAndDescribesTheMatch()
        {
            var save = new HandCricketSave();
            save.record.wins = new[] { 1, 5, 2 };
            Slot("hand-cricket").Write(HandCricketSave.Version, save);
            Assert.That(Read("hand-cricket").Detail, Is.EqualTo("8 wins"));
            Assert.That(Read("hand-cricket").CanContinue, Is.False);

            var match = new HandCricketMatch(MatchFormat.Quick, Khelvo.Games.HandCricket.Side.Cpu);
            Assert.That(HandCricketText.Unfinished(match), Does.StartWith("First innings, "));
            while (!match.IsSecondInnings)
            {
                match.Play(1, 2);
            }

            Assert.That(HandCricketText.Unfinished(match),
                Is.EqualTo($"Need {match.RunsNeeded} from {match.BallsLeft} balls"));
        }

        [Test]
        public void DotsAndBoxes_AddsWinsAndShowsTheScore()
        {
            var save = new DotsSave();
            save.record.wins[0] = 2;
            save.record.wins[8] = 3;
            save.SetMatch(new DotsSession(BoardSize.Small, CpuDifficulty.Easy,
                Khelvo.Games.DotsAndBoxes.Side.Player, new SeededRandom(1)), 1f);
            Slot("dots-and-boxes").Write(DotsSave.Version, save);
            Assert.That(Read("dots-and-boxes").Detail, Is.EqualTo("5 wins"));
            Assert.That(Read("dots-and-boxes").Unfinished, Is.EqualTo("You 0, CPU 0"));
        }

        [Test]
        public void SkyStack_ShowsHeightAndScore()
        {
            var settings = new TowerSettings();
            var rules = new TowerRules(settings);
            rules.Drop(settings.range / rules.Speed);
            var save = new TowerSave();
            save.Record(rules, 1f);
            Slot("tower-stack").Write(TowerSave.Version, save);
            Assert.That(Read("tower-stack", 146).Unfinished, Is.EqualTo("Height 1, score 2"));
            Assert.That(Read("tower-stack", 146).Detail, Is.EqualTo("Best 146"));
        }

        [Test]
        public void Continue_PicksTheUnfinishedGamePlayedLast()
        {
            LobbyEntry[] entries = Games.Select((game, i) => new LobbyEntry(game,
                GameCardInfo.ForScore(1, i == 3 ? null : "x"))).ToArray();
            string[] ids = entries.Select(entry => entry.Game.Id).ToArray();

            Assert.That(LobbyEntry.FindToContinue(entries, new[] { ids[3], ids[2], ids[0] }), Is.SameAs(entries[2]));
            Assert.That(LobbyEntry.FindToContinue(entries, new string[0]), Is.SameAs(entries[0]));
            Assert.That(LobbyEntry.FindToContinue(new[] { entries[3] }, ids), Is.Null);
        }

        [Test]
        public void RecentGames_AreRememberedInOrder()
        {
            var profile = new PlayerProfile(store);
            foreach (string id in new[] { "a", "b", "a", "a", "c", "b" })
            {
                profile.MarkOpened(id);
            }

            Assert.That(new PlayerProfile(store).RecentGames, Is.EqualTo(new[] { "b", "c", "a" }));
        }

        [TestCase(894f, 2)]
        [TestCase(1008f, 2)]
        [TestCase(1066f, 3)]
        [TestCase(1175f, 3)]
        [TestCase(1450f, 4)]
        [TestCase(3000f, 4)]
        public void Columns_FitTheScreen(float width, int columns) =>
            Assert.That(CardGrid.ColumnsFor(width, 330f, 28f), Is.EqualTo(columns));

        [TestCase(1)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(20)]
        public void Grid_ShowsEveryCardInsideAndApart(int count)
        {
            var grid = (RectTransform)new GameObject("Grid", typeof(RectTransform), typeof(CardGrid)).transform;
            try
            {
                grid.sizeDelta = new Vector2(894f, 100f);
                var cards = new List<RectTransform>();
                for (int i = 0; i < count; i++)
                {
                    var card = (RectTransform)new GameObject("Card", typeof(RectTransform)).transform;
                    card.SetParent(grid, false);
                    cards.Add(card);
                }

                grid.sizeDelta = new Vector2(894f, 0f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(grid);
                float height = LayoutUtility.GetPreferredHeight(grid);
                grid.sizeDelta = new Vector2(894f, height);
                LayoutRebuilder.ForceRebuildLayoutImmediate(grid);

                Rect[] places = cards.Select(card => new Rect(card.localPosition.x + card.rect.x,
                    card.localPosition.y + card.rect.y, card.rect.width, card.rect.height)).ToArray();
                foreach (Rect place in places)
                {
                    Assert.That(place.xMin, Is.GreaterThanOrEqualTo(grid.rect.xMin - 0.5f));
                    Assert.That(place.xMax, Is.LessThanOrEqualTo(grid.rect.xMax + 0.5f));
                    Assert.That(place.yMin, Is.GreaterThanOrEqualTo(grid.rect.yMin - 0.5f));
                    Assert.That(places.Count(other => other.Overlaps(place)), Is.EqualTo(1));
                }
            }
            finally
            {
                Object.DestroyImmediate(grid.gameObject);
            }
        }

        private static IReadOnlyList<GameDefinition> Games =>
            AssetDatabase.LoadAssetAtPath<GameCatalogue>("Assets/_Khelvo/Settings/GameCatalogue.asset").Games;

        private GameSaveSlot Slot(string id) => new GameSaveSlot(store, id);

        private GameCardInfo Read(string id, int bestScore = 0) =>
            Games.Single(game => game.Id == id).CardReader.Read(Slot(id), bestScore);
    }
}
