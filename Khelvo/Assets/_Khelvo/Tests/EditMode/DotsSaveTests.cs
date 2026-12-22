using System;
using System.IO;
using System.Text.RegularExpressions;
using Khelvo.Core;
using Khelvo.Games.DotsAndBoxes;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Khelvo.Tests
{
    public sealed class DotsSaveTests
    {
        private string folder;
        private SaveStore store;
        private GameSaveSlot slot;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "KhelvoTests-" + Guid.NewGuid().ToString("N"));
            store = new SaveStore(folder);
            slot = new GameSaveSlot(store, "dots-and-boxes");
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
        public void FirstTime_IsEasyNormalAndPlayerFirst()
        {
            DotsSave save = DotsSave.Load(slot, new SeededRandom(1), out DotsSession session);
            Assert.That(session, Is.Null);
            Assert.That(save.lastDifficulty, Is.EqualTo((int)CpuDifficulty.Easy));
            Assert.That(save.lastSize, Is.EqualTo((int)BoardSize.Normal));
            Assert.That(save.nextFirstTurn, Is.EqualTo((int)Side.Player));
        }

        [TestCase(CpuDifficulty.Easy, BoardSize.Large)]
        [TestCase(CpuDifficulty.Medium, BoardSize.Normal)]
        [TestCase(CpuDifficulty.Hard, BoardSize.Small)]
        public void Match_CanBeSavedAndLoadedAfterEveryStep(CpuDifficulty difficulty, BoardSize size)
        {
            var save = new DotsSave();
            var picker = new SeededRandom(7);
            var session = new DotsSession(size, difficulty, Side.Cpu, new SeededRandom(3));
            while (!session.Match.IsOver)
            {
                session = Reload(save, session);
                if (!session.IsCpuTurn)
                {
                    int line = picker.Next(session.Match.Shape.LineCount);
                    if (session.Match.CanDraw(line))
                    {
                        session.PlayPlayer(line);
                    }

                    continue;
                }

                int choice = session.Think(session.ViewForCpu());
                session.KeepCpuChoice(choice);

                // Closing the app here must not let the CPU choose again.
                session = Reload(save, session);
                Assert.That(session.HasCpuChoice, Is.True);
                session.PlayCpu();
                Assert.That(session.Match.Lines[session.Match.Lines.Count - 1], Is.EqualTo(choice));
            }

            save.SetMatch(session, 0f);
            Assert.That(save.hasMatch, Is.False);
        }

        [Test]
        public void FinishedMatch_InAFileIsNotOffered()
        {
            var session = new DotsSession(BoardSize.Small, CpuDifficulty.Easy, Side.Player, new SeededRandom(1));
            for (int line = 0; line < 24; line++)
            {
                session.Match.Draw(line);
            }

            slot.Write(DotsSave.Version, new DotsSave { hasMatch = true, match = session.ToState(1f) });
            Assert.That(DotsSave.Load(slot, new SeededRandom(1), out DotsSession loaded).hasMatch, Is.False);
            Assert.That(loaded, Is.Null);
        }

        [Test]
        public void DamagedFile_StartsFresh()
        {
            slot.Write(DotsSave.Version, new DotsSave());
            File.WriteAllText(store.PathFor("game-dots-and-boxes"), "{\"version\":1,");
            LogAssert.Expect(LogType.Warning, new Regex("Ignored damaged save"));
            DotsSave.Load(slot, new SeededRandom(1), out DotsSession session);
            Assert.That(session, Is.Null);
        }

        [Test]
        public void DamagedMatch_KeepsTheRecord()
        {
            Action<DotsState>[] damages =
            {
                state => state.lines = new[] { 1, 1 },
                state => state.lines = new[] { 99 },
                state => state.lines = new[] { -1 },
                state => state.size = 7,
                state => state.difficulty = -1,
                state => state.firstTurn = 2,
                state => state.cpuLine = 0,
                state => state.cpuLine = 400,
                state => state.playSeconds = -1f
            };
            foreach (Action<DotsState> damage in damages)
            {
                var session = new DotsSession(BoardSize.Small, CpuDifficulty.Easy, Side.Player, new SeededRandom(1));
                session.PlayPlayer(0);
                var save = new DotsSave();
                save.record.Add(CpuDifficulty.Hard, BoardSize.Large, GameOutcome.Win);
                save.SetMatch(session, 5f);
                damage(save.match);
                slot.Write(DotsSave.Version, save);

                DotsSave loaded = DotsSave.Load(slot, new SeededRandom(1), out DotsSession none);
                Assert.That(none, Is.Null);
                Assert.That(loaded.hasMatch, Is.False);
                Assert.That(loaded.record.Wins(CpuDifficulty.Hard, BoardSize.Large), Is.EqualTo(1));
            }
        }

        [Test]
        public void FirstTurn_AlternatesAfterEachCountedMatch()
        {
            var save = new DotsSave();
            foreach (Side expected in new[] { Side.Player, Side.Cpu, Side.Player, Side.Cpu })
            {
                Assert.That(save.nextFirstTurn, Is.EqualTo((int)expected));
                var session = new DotsSession(BoardSize.Small, CpuDifficulty.Easy, (Side)save.nextFirstTurn, new SeededRandom(1));
                Assert.That(session.Match.Turn, Is.EqualTo(expected));
                save.Count(session, GameOutcome.Draw);
            }
        }

        [Test]
        public void Record_CountsEachGroupAndKeepsStreaks()
        {
            var record = new DotsRecord();
            record.Add(CpuDifficulty.Easy, BoardSize.Small, GameOutcome.Win);
            record.Add(CpuDifficulty.Hard, BoardSize.Large, GameOutcome.Win);
            record.Add(CpuDifficulty.Hard, BoardSize.Large, GameOutcome.Draw);
            Assert.That(record.currentStreak, Is.EqualTo(2));
            record.Add(CpuDifficulty.Medium, BoardSize.Normal, GameOutcome.Lose);
            Assert.That(record.currentStreak, Is.Zero);
            Assert.That(record.bestStreak, Is.EqualTo(2));
            Assert.That(record.Wins(CpuDifficulty.Hard, BoardSize.Large), Is.EqualTo(1));
            Assert.That(record.Draws(CpuDifficulty.Hard, BoardSize.Large), Is.EqualTo(1));
            Assert.That(record.Losses(CpuDifficulty.Medium, BoardSize.Normal), Is.EqualTo(1));
            Assert.That(record.Wins(CpuDifficulty.Easy, BoardSize.Large), Is.Zero);
        }

        private DotsSession Reload(DotsSave save, DotsSession session)
        {
            save.SetMatch(session, 2f);
            slot.Write(DotsSave.Version, save);
            DotsSave.Load(slot, new SeededRandom(session.Match.Lines.Count), out DotsSession loaded);
            Assert.That(loaded, Is.Not.Null);
            Assert.That(loaded.Match.Lines, Is.EqualTo(session.Match.Lines));
            Assert.That(loaded.Match.Turn, Is.EqualTo(session.Match.Turn));
            Assert.That(loaded.Match.ScoreOf(Side.Cpu), Is.EqualTo(session.Match.ScoreOf(Side.Cpu)));
            Assert.That(loaded.Difficulty, Is.EqualTo(session.Difficulty));
            return loaded;
        }
    }
}
