using System;
using Khelvo.Core;
using Khelvo.Games.HandCricket;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class HandCricketMatchTests
    {
        private static HandCricketMatch Match(MatchFormat format = MatchFormat.Quick, Side first = Side.Player) =>
            new HandCricketMatch(format, first);

        // Plays balls where the batter scores "runs" each time.
        private static void Score(HandCricketMatch match, params int[] runs)
        {
            foreach (int run in runs)
            {
                int other = run == 1 ? 2 : 1;
                bool playerBats = match.Batter == Side.Player;
                match.Play(playerBats ? run : other, playerBats ? other : run);
            }
        }

        private static void Out(HandCricketMatch match, int times = 1)
        {
            for (int i = 0; i < times; i++)
            {
                match.Play(3, 3);
            }
        }

        [Test]
        public void Toss_FollowsTheTotal()
        {
            for (int cpu = 1; cpu <= 6; cpu++)
            {
                var toss = new Toss(new FixedRandom(cpu - 1));
                Assert.That(toss.CpuNumber, Is.EqualTo(cpu));
                for (int player = 1; player <= 6; player++)
                {
                    bool isOdd = (cpu + player) % 2 != 0;
                    Assert.That(toss.DoesPlayerWin(true, player), Is.EqualTo(isOdd));
                    Assert.That(toss.DoesPlayerWin(false, player), Is.EqualTo(!isOdd));
                }
            }
        }

        [Test]
        public void Toss_CpuCanChooseEither()
        {
            Assert.That(new Toss(new FixedRandom(0, 0)).ChooseFirstBatterForCpu(), Is.EqualTo(Side.Cpu));
            Assert.That(new Toss(new FixedRandom(0, 1)).ChooseFirstBatterForCpu(), Is.EqualTo(Side.Player));
        }

        [Test]
        public void Runs_AreTheBattersNumber([Values] Side batter)
        {
            HandCricketMatch match = Match(first: batter);
            CompletedBall ball = match.Play(4, 2);
            int expected = batter == Side.Player ? 4 : 2;
            Assert.That(ball.Runs, Is.EqualTo(expected));
            Assert.That(ball.IsWicket, Is.False);
            Assert.That(match.ScoreOf(batter).Runs, Is.EqualTo(expected));
            Assert.That(match.BallsLeft, Is.EqualTo(11));
        }

        [Test]
        public void SameNumber_IsAWicketWithNoRuns()
        {
            HandCricketMatch match = Match(MatchFormat.Classic);
            CompletedBall ball = match.Play(6, 6);
            Assert.That(ball.IsWicket, Is.True);
            Assert.That(ball.Runs, Is.Zero);
            Assert.That(match.WicketsLeft, Is.EqualTo(2));
            Assert.That(match.ScoreOf(Side.Player).Balls, Is.EqualTo(1));
        }

        [TestCase(MatchFormat.Quick, 1)]
        [TestCase(MatchFormat.Classic, 3)]
        public void Innings_EndsWhenAllWicketsAreLost(MatchFormat format, int wickets)
        {
            HandCricketMatch match = Match(format);
            Score(match, 5);
            Out(match, wickets - 1);
            Assert.That(match.IsSecondInnings, Is.False);
            Out(match);
            Assert.That(match.IsInningsBreak, Is.True);
            Assert.That(match.Batter, Is.EqualTo(Side.Cpu));
            Assert.That(match.Target, Is.EqualTo(6));
            Assert.That(match.RunsNeeded, Is.EqualTo(6));
        }

        [TestCase(MatchFormat.Quick, 12)]
        [TestCase(MatchFormat.Classic, 30)]
        public void Innings_EndsWhenAllBallsAreUsed(MatchFormat format, int balls)
        {
            HandCricketMatch match = Match(format);
            for (int i = 0; i < balls; i++)
            {
                Assert.That(match.IsSecondInnings, Is.False);
                Score(match, 2);
            }

            Assert.That(match.IsInningsBreak, Is.True);
            Assert.That(match.Target, Is.EqualTo(balls * 2 + 1));
            Assert.That(match.BallsLeft, Is.EqualTo(balls));
        }

        [Test]
        public void Chase_StopsAsSoonAsTheTargetIsReached()
        {
            HandCricketMatch match = Match(MatchFormat.Classic, Side.Cpu);
            Score(match, 6);
            Out(match, 3);
            Out(match);
            Score(match, 6);
            Assert.That(match.IsOver, Is.False);
            Assert.That(match.RunsNeeded, Is.EqualTo(1));
            Score(match, 4);

            Assert.That(match.IsOver, Is.True);
            Assert.That(match.Outcome, Is.EqualTo(GameOutcome.Win));
            Assert.That(match.WonByWickets, Is.True);
            Assert.That(match.Margin, Is.EqualTo(2));
            Assert.Throws<InvalidOperationException>(() => match.Play(1, 2));
        }

        [Test]
        public void Defence_WinsByRuns()
        {
            HandCricketMatch match = Match();
            Score(match, 6, 6);
            Out(match);
            Score(match, 5);
            Out(match);

            Assert.That(match.IsOver, Is.True);
            Assert.That(match.Outcome, Is.EqualTo(GameOutcome.Win));
            Assert.That(match.WonByWickets, Is.False);
            Assert.That(match.Margin, Is.EqualTo(7));
        }

        [Test]
        public void CpuChase_IsALossByWickets()
        {
            HandCricketMatch match = Match();
            Out(match);
            Score(match, 1);
            Assert.That(match.Outcome, Is.EqualTo(GameOutcome.Lose));
            Assert.That(match.WonByWickets, Is.True);
            Assert.That(match.Margin, Is.EqualTo(1));
        }

        [Test]
        public void EqualScores_AreADraw()
        {
            HandCricketMatch match = Match();
            Score(match, 4);
            Out(match);
            Score(match, 4);
            Assert.That(match.IsOver, Is.False);
            Out(match);
            Assert.That(match.IsOver, Is.True);
            Assert.That(match.Outcome, Is.EqualTo(GameOutcome.Draw));
            Assert.That(match.Margin, Is.Zero);
        }

        [TestCase(0)]
        [TestCase(7)]
        public void OtherNumbers_AreRefused(int pick)
        {
            HandCricketMatch match = Match();
            Assert.Throws<ArgumentOutOfRangeException>(() => match.Play(pick, 1));
            Assert.That(match.Balls, Is.Empty);
        }
    }
}
