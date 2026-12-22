using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Khelvo.Core;
using Khelvo.Games.TowerStack;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Khelvo.Tests
{
    public sealed class TowerSaveTests
    {
        private readonly TowerSettings settings = new TowerSettings();
        private string folder;
        private SaveStore store;
        private GameSaveSlot slot;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "KhelvoTests-" + Guid.NewGuid().ToString("N"));
            store = new SaveStore(folder);
            slot = new GameSaveSlot(store, "tower-stack");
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
        public void Game_CanBeSavedAndLoadedAfterEverySlab()
        {
            var rules = new TowerRules(settings);
            for (int i = 0; i < 60; i++)
            {
                Drop(rules, i % 9 == 0 ? (i % 2 == 0 ? 0.31 : -0.27) : 0.03);
                Write(rules);
                TowerSave save = TowerSave.Load(slot, settings, out TowerRules loaded);
                Assert.That(save.bestHeight, Is.EqualTo(i + 1));
                Assert.That(loaded.Score, Is.EqualTo(rules.Score));
                Assert.That(loaded.Streak, Is.EqualTo(rules.Streak));
                Assert.That(loaded.BestStreak, Is.EqualTo(rules.BestStreak));
                Assert.That(loaded.Axis, Is.EqualTo(rules.Axis));
                Assert.That(Numbers(loaded), Is.EqualTo(Numbers(rules)).Within(1e-9));
                rules = loaded;
            }
        }

        [Test]
        public void EndedGame_IsNotOfferedButRecordsAreKept()
        {
            var rules = new TowerRules(settings);
            for (int i = 0; i < 3; i++)
            {
                Drop(rules, 0);
            }

            Drop(rules, 4);
            Assert.That(rules.IsOver, Is.True);
            Write(rules);
            TowerSave loaded = TowerSave.Load(slot, settings, out TowerRules none);
            Assert.That(none, Is.Null);
            Assert.That(loaded.hasGame, Is.False);
            Assert.That(loaded.bestScore, Is.EqualTo(9));
            Assert.That(loaded.bestHeight, Is.EqualTo(3));
            Assert.That(loaded.bestStreak, Is.EqualTo(3));
        }

        [Test]
        public void OldTowerStackSave_StartsFreshAndLeavesOtherGamesAlone()
        {
            var other = new GameSaveSlot(store, "number-merge");
            other.Write(1, new TowerSave { bestScore = 77 });
            slot.Write(1, new OldSave { bestHeight = 40, bestPerfectStreak = 9, hasGame = true });

            TowerSave loaded = TowerSave.Load(slot, settings, out TowerRules none);
            Assert.That(none, Is.Null);
            Assert.That(loaded.hasGame, Is.False);
            Assert.That(loaded.bestHeight, Is.Zero);
            Assert.That(loaded.bestScore, Is.Zero);
            Assert.That(other.TryLoad(1, out TowerSave kept), Is.True);
            Assert.That(kept.bestScore, Is.EqualTo(77));
        }

        [Test]
        public void DamagedFile_StartsFresh()
        {
            Write(new TowerRules(settings));
            File.WriteAllText(store.PathFor("game-tower-stack"), "{\"version\":2,");
            LogAssert.Expect(LogType.Warning, new Regex("Ignored damaged save"));
            Assert.That(TowerSave.Load(slot, settings, out TowerRules loaded).bestScore, Is.Zero);
            Assert.That(loaded, Is.Null);
        }

        [Test]
        public void DamagedGame_KeepsTheRecords()
        {
            Action<TowerState>[] damages =
            {
                state => state.offsets[1] = 3.5,
                state => state.offsets[1] = 99,
                state => state.playSeconds = -1f,
                state => state.bestScoreBefore = -1,
                state => state.continuedAt = 7
            };
            foreach (Action<TowerState> damage in damages)
            {
                var rules = new TowerRules(settings);
                Drop(rules, 0);
                Drop(rules, 0);
                var save = new TowerSave();
                save.Record(rules, 0, 0f);
                damage(save.game);
                slot.Write(TowerSave.Version, save);
                TowerSave loaded = TowerSave.Load(slot, settings, out TowerRules none);
                Assert.That(none, Is.Null);
                Assert.That(loaded.hasGame, Is.False);
                Assert.That(loaded.bestHeight, Is.EqualTo(2));
            }
        }

        private static double[] Numbers(TowerRules rules) =>
            rules.Slabs.SelectMany(slab => new[] { slab.X, slab.Z, slab.Width, slab.Depth }).ToArray();

        private void Drop(TowerRules rules, double offset) => rules.Drop((settings.range + offset) / rules.Speed);

        private void Write(TowerRules rules)
        {
            var save = new TowerSave();
            save.Record(rules, 0, 0f);
            slot.Write(TowerSave.Version, save);
        }

        [Serializable]
        private sealed class OldSave
        {
            public int bestHeight;
            public int bestPerfectStreak;
            public bool hasGame;
        }
    }
}
