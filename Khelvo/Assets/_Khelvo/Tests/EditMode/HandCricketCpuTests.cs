using System.Collections.Generic;
using System.Linq;
using Khelvo.Core;
using Khelvo.Games.HandCricket;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class HandCricketCpuTests
    {
        [Test]
        public void CpuPick_IsLockedBeforeThePlayerPicks()
        {
            var brain = new SpyBrain();
            var session = new HandCricketSession(MatchFormat.Quick, CpuDifficulty.Hard, Side.Player,
                new SeededRandom(1), brain);

            // The CPU has already chosen for ball 1, and it saw no balls.
            Assert.That(session.IsCpuPickLocked, Is.True);
            Assert.That(brain.BallsSeen, Is.EqualTo(new[] { 0 }));

            CompletedBall ball = session.PlayBall(5);

            // Playing the ball used that same choice. The only new question was about ball 2.
            Assert.That(ball.CpuPick, Is.EqualTo(brain.Picks[0]));
            Assert.That(brain.BallsSeen, Is.EqualTo(new[] { 0, 1 }));
            Assert.That(session.IsCpuPickLocked, Is.True);
        }

        [Test]
        public void CpuPick_IsTheSameWhateverThePlayerPicks([Values] CpuDifficulty difficulty,
            [Values] Side firstBatter)
        {
            for (int seed = 0; seed < 50; seed++)
            {
                var cpuPicks = new HashSet<int>();
                for (int playerPick = 1; playerPick <= 6; playerPick++)
                {
                    var session = new HandCricketSession(MatchFormat.Classic, difficulty, firstBatter,
                        new SeededRandom(seed));
                    session.PlayBall(1);
                    session.PlayBall(4);
                    cpuPicks.Add(session.PlayBall(playerPick).CpuPick);
                }

                Assert.That(cpuPicks.Count, Is.EqualTo(1), $"Seed {seed}");
            }
        }

        [Test]
        public void LockedPick_SurvivesSavingAndLoading()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                var session = new HandCricketSession(MatchFormat.Classic, CpuDifficulty.Hard, Side.Player,
                    new SeededRandom(seed));
                session.PlayBall(2);
                MatchState state = session.ToState(3f);
                Assert.That(HandCricketSession.TryRestore(state, new SeededRandom(999), out HandCricketSession loaded));
                Assert.That(loaded.PlayBall(6).CpuPick, Is.EqualTo(session.PlayBall(6).CpuPick));
            }
        }

        [Test]
        public void Hard_BowlsMostlyAtAPlayersOnlyNumber()
        {
            var random = new SeededRandom(3);
            int[] picks = NextPicks(new HardCpu(), Side.Player, new[] { 4, 4, 4, 4, 4, 4 }, new[] { 1, 2, 3, 5, 6, 1 }, random);
            Assert.That(picks.Count(pick => pick == 4), Is.GreaterThan(1000));
        }

        [Test]
        public void Hard_NoticesWhatFollowsWhat()
        {
            // The player goes 2, 5, 2, 5... The last pick was a 2, so a 5 is likely next.
            int[] picks = NextPicks(new HardCpu(), Side.Player, new[] { 2, 5, 2, 5, 2, 5, 2 },
                new[] { 1, 3, 4, 6, 1, 3, 4 }, new SeededRandom(3));
            Assert.That(picks.Count(pick => pick == 5), Is.GreaterThan(2 * picks.Count(pick => pick == 2)));
        }

        [Test]
        public void Hard_StillUsesEveryNumber()
        {
            int[] picks = NextPicks(new HardCpu(), Side.Player, new[] { 4, 4, 4, 4, 4, 4 },
                new[] { 1, 2, 3, 5, 6, 1 }, new SeededRandom(3));
            Assert.That(picks.Distinct().Count(), Is.EqualTo(6));
        }

        [Test]
        public void Easy_HasAFavouriteNumber()
        {
            int[] picks = NextPicks(new EasyCpu(2), Side.Player, new int[0], new int[0], new SeededRandom(3));
            Assert.That(picks.Count(pick => pick == 2), Is.GreaterThan(800));
        }

        // Asks the CPU 2,000 times what it would pick after the given balls.
        private static int[] NextPicks(ICpuBrain brain, Side batter, int[] playerPicks, int[] cpuPicks,
            IRandomSource random)
        {
            var match = new HandCricketMatch(MatchFormat.Classic, batter);
            for (int i = 0; i < playerPicks.Length; i++)
            {
                match.Play(playerPicks[i], cpuPicks[i]);
            }

            return Enumerable.Range(0, 2000).Select(_ => brain.Choose(new CpuView(match), random)).ToArray();
        }

        private sealed class SpyBrain : ICpuBrain
        {
            public List<int> BallsSeen { get; } = new List<int>();
            public List<int> Picks { get; } = new List<int>();

            public int Choose(CpuView view, IRandomSource random)
            {
                BallsSeen.Add(view.CompletedBalls.Count);
                Picks.Add(WeightedPick.Any(random));
                return Picks[Picks.Count - 1];
            }
        }
    }
}
