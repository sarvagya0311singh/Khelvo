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
        public void Game_CanBeSavedAndLoadedAfterEveryBlock()
        {
            var rules = new TowerRules(settings);
            for (int i = 0; i < 40; i++)
            {
                // Slightly early or late each time, so there are cuts and perfect drops.
                double middle = Math.Abs(rules.Top.Center - rules.MovingBlockAt(0).Center) / rules.Speed;
                rules.Drop(middle + (i % 5 == 0 ? 0.05 : 0.01));
                Write(rules);

                TowerSave save = TowerSave.Load(slot, settings, out TowerRules loaded);
                Assert.That(save.bestHeight, Is.EqualTo(i + 1));
                Assert.That(loaded.Height, Is.EqualTo(rules.Height));
                Assert.That(loaded.PerfectStreak, Is.EqualTo(rules.PerfectStreak));
                Assert.That(loaded.RecentBlocks.Select(block => block.Center),
                    Is.EqualTo(rules.RecentBlocks.Select(block => block.Center)).Within(1e-9));
                Assert.That(loaded.RecentBlocks.Select(block => block.Width),
                    Is.EqualTo(rules.RecentBlocks.Select(block => block.Width)).Within(1e-9));
                rules = loaded;
            }
        }

        [Test]
        public void EndedGame_IsNotOfferedButRecordsAreKept()
        {
            var rules = new TowerRules(settings);
            Place(rules, 3);
            var save = new TowerSave();
            save.Record(rules, 0, 0f);
            slot.Write(TowerSave.Version, save);
            while (!rules.IsOver)
            {
                rules.Drop(0);
            }

            save.Record(rules, 0, 0f);
            slot.Write(TowerSave.Version, save);

            TowerSave loaded = TowerSave.Load(slot, settings, out TowerRules none);
            Assert.That(none, Is.Null);
            Assert.That(loaded.hasGame, Is.False);
            Assert.That(loaded.bestHeight, Is.EqualTo(rules.Height));
            Assert.That(loaded.bestPerfectStreak, Is.EqualTo(3));
        }

        [Test]
        public void DamagedFile_StartsFresh()
        {
            var rules = new TowerRules(settings);
            Place(rules, 1);
            Write(rules);
            File.WriteAllText(store.PathFor("game-tower-stack"), "{\"version\":1,");
            LogAssert.Expect(LogType.Warning, new Regex("Ignored damaged save"));
            Assert.That(TowerSave.Load(slot, settings, out TowerRules loaded).bestHeight, Is.Zero);
            Assert.That(loaded, Is.Null);
        }

        [Test]
        public void DamagedGame_KeepsTheRecords()
        {
            Action<TowerState>[] damages =
            {
                state => state.centers = null,
                state => state.widths = new[] { 5.0 },
                state => state.widths[1] = 0,
                state => state.widths[1] = 5.5,
                state => state.centers[1] = 4,
                state => state.height = -1,
                state => state.height = 50,
                state => state.perfectStreak = 3,
                state => state.bestPerfectStreak = 99,
                state => state.playSeconds = -1f
            };

            foreach (Action<TowerState> damage in damages)
            {
                var rules = new TowerRules(settings);
                Place(rules, 2);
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

        private static void Place(TowerRules rules, int perfects)
        {
            for (int i = 0; i < perfects; i++)
            {
                rules.Drop(Math.Abs(rules.Top.Center - rules.MovingBlockAt(0).Center) / rules.Speed);
            }
        }

        private void Write(TowerRules rules)
        {
            var save = new TowerSave();
            save.Record(rules, 0, 0f);
            slot.Write(TowerSave.Version, save);
        }
    }
}
