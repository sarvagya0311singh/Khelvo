using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Khelvo.Core;
using Khelvo.Games.HandCricket;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Khelvo.Tests
{
    public sealed class HandCricketSaveTests
    {
        private string folder;
        private SaveStore store;
        private GameSaveSlot slot;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "KhelvoTests-" + Guid.NewGuid().ToString("N"));
            store = new SaveStore(folder);
            slot = new GameSaveSlot(store, "hand-cricket");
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
        public void Streaks_FollowWinsLossesAndDraws()
        {
            var record = new HandCricketRecord();
            record.Add(CpuDifficulty.Easy, GameOutcome.Win);
            record.Add(CpuDifficulty.Hard, GameOutcome.Win);
            record.Add(CpuDifficulty.Hard, GameOutcome.Draw);
            Assert.That(record.currentStreak, Is.EqualTo(2));
            record.Add(CpuDifficulty.Hard, GameOutcome.Win);
            record.Add(CpuDifficulty.Medium, GameOutcome.Lose);
            Assert.That(record.currentStreak, Is.Zero);
            Assert.That(record.bestStreak, Is.EqualTo(3));
            Assert.That(record.wins, Is.EqualTo(new[] { 1, 0, 2 }));
            Assert.That(record.losses, Is.EqualTo(new[] { 0, 1, 0 }));
            Assert.That(record.draws, Is.EqualTo(new[] { 0, 0, 1 }));
        }

        [Test]
        public void Match_CanBeSavedAndLoadedAfterEveryBall([Values] MatchFormat format, [Values] CpuDifficulty difficulty)
        {
            var random = new SeededRandom(8);
            var session = new HandCricketSession(format, difficulty, Side.Cpu, random);
            while (!session.Match.IsOver)
            {
                WriteMatch(session, 7.5f);
                HandCricketSave.Load(slot, random, out HandCricketSession loaded);
                Assert.That(loaded, Is.Not.Null);
                Assert.That(loaded.Difficulty, Is.EqualTo(difficulty));
                Assert.That(loaded.Match.Format, Is.EqualTo(format));
                Assert.That(loaded.Match.Batter, Is.EqualTo(session.Match.Batter));
                Assert.That(loaded.Match.Balls.ToArray(), Is.EqualTo(session.Match.Balls.ToArray()));
                Assert.That(loaded.Match.ScoreOf(Side.Cpu), Is.EqualTo(session.Match.ScoreOf(Side.Cpu)));
                Assert.That(loaded.Match.RunsNeeded, Is.EqualTo(session.Match.RunsNeeded));
                session = loaded;
                session.PlayBall(random.Next(6) + 1);
            }
        }

        [Test]
        public void DamagedFile_StartsFresh()
        {
            WriteMatch(NewSession(), 0f);
            File.WriteAllText(store.PathFor("game-hand-cricket"), "{\"version\":1,");
            LogAssert.Expect(LogType.Warning, new Regex("Ignored damaged save"));

            HandCricketSave save = HandCricketSave.Load(slot, new SeededRandom(1), out HandCricketSession session);
            Assert.That(session, Is.Null);
            Assert.That(save.record.bestStreak, Is.Zero);
        }

        [Test]
        public void DamagedMatch_KeepsTheRecord()
        {
            Action<MatchState>[] damages =
            {
                state => state.playerPicks = null,
                state => state.playerPicks = new[] { 1, 2, 3 },
                state => state.playerPicks[0] = 9,
                state => state.lockedCpuPick = 0,
                state => state.format = 5,
                state => state.difficulty = -1,
                state => state.firstBatter = 2,
                state => state.playSeconds = -1f,
                state => state.playerPicks = state.cpuPicks = new[] { 1, 1, 1, 1, 1, 1, 1 } // One ball too many.
            };

            foreach (Action<MatchState> damage in damages)
            {
                HandCricketSession session = NewSession();
                session.PlayBall(1);
                var save = new HandCricketSave();
                save.record.Add(CpuDifficulty.Hard, GameOutcome.Win);
                save.SetMatch(session, 0f);
                damage(save.match);
                slot.Write(HandCricketSave.Version, save);

                HandCricketSave loaded = HandCricketSave.Load(slot, new SeededRandom(1), out HandCricketSession none);
                Assert.That(none, Is.Null);
                Assert.That(loaded.hasMatch, Is.False);
                Assert.That(loaded.record.wins[(int)CpuDifficulty.Hard], Is.EqualTo(1));
            }
        }

        [Test]
        public void Choices_AreRemembered()
        {
            slot.Write(HandCricketSave.Version, new HandCricketSave
            {
                lastDifficulty = (int)CpuDifficulty.Hard,
                lastFormat = (int)MatchFormat.Classic
            });
            HandCricketSave save = HandCricketSave.Load(slot, new SeededRandom(1), out _);
            Assert.That(save.lastDifficulty, Is.EqualTo((int)CpuDifficulty.Hard));
            Assert.That(save.lastFormat, Is.EqualTo((int)MatchFormat.Classic));
        }

        private static HandCricketSession NewSession() =>
            new HandCricketSession(MatchFormat.Classic, CpuDifficulty.Easy, Side.Player, new SeededRandom(1));

        private void WriteMatch(HandCricketSession session, float playSeconds)
        {
            var save = new HandCricketSave();
            save.SetMatch(session, playSeconds);
            slot.Write(HandCricketSave.Version, save);
        }
    }
}
