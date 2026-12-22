using System;
using System.Linq;
using Khelvo.Games.TowerStack;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class TowerRulesTests
    {
        private const double Close = 0.00001;
        // Fixed here, so tuning the game does not change what these tests check.
        private readonly TowerSettings settings = new TowerSettings
        {
            startSpeed = 4, speedPerBlock = 0.06, perfectTolerance = 0.15
        };

        // Drops the block so that it lands this far to the right (or left, if negative) of the top block.
        private static DropResult DropAt(TowerRules rules, double offset) => rules.Drop(TimeFor(rules, offset));

        private static double TimeFor(TowerRules rules, double offset)
        {
            double start = rules.MovingBlockAt(0).Center;
            return Math.Abs(rules.Top.Center + offset - start) / rules.Speed;
        }

        [Test]
        public void NewGame_HasOnlyTheBase()
        {
            var rules = new TowerRules(settings);
            Assert.That(rules.Height, Is.Zero);
            Assert.That(rules.Top.Width, Is.EqualTo(5));
            Assert.That(rules.Top.Center, Is.Zero);
        }

        [Test]
        public void Overhang_OnTheRight_IsCutOff()
        {
            var rules = new TowerRules(settings);
            DropResult result = DropAt(rules, 1);
            Assert.That(result.Kind, Is.EqualTo(DropKind.Cut));
            Assert.That(result.Placed.Left, Is.EqualTo(-1.5).Within(Close));
            Assert.That(result.Placed.Right, Is.EqualTo(2.5).Within(Close));
            Assert.That(result.Fallen.Left, Is.EqualTo(2.5).Within(Close));
            Assert.That(result.Fallen.Right, Is.EqualTo(3.5).Within(Close));
            Assert.That(rules.MovingBlockAt(0).Width, Is.EqualTo(4).Within(Close));
            Assert.That(rules.Height, Is.EqualTo(1));
        }

        [Test]
        public void Overhang_OnTheLeft_IsCutOff()
        {
            var rules = new TowerRules(settings);
            DropResult result = DropAt(rules, -2);
            Assert.That(result.Kind, Is.EqualTo(DropKind.Cut));
            Assert.That(result.Placed.Left, Is.EqualTo(-2.5).Within(Close));
            Assert.That(result.Placed.Right, Is.EqualTo(0.5).Within(Close));
            Assert.That(result.Fallen.Left, Is.EqualTo(-4.5).Within(Close));
            Assert.That(result.Fallen.Right, Is.EqualTo(-2.5).Within(Close));
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void CompleteMiss_EndsTheGameWithoutScoring(int side)
        {
            var rules = new TowerRules(settings);
            DropAt(rules, 2.4 * side);
            Assert.That(rules.Top.Width, Is.EqualTo(2.6).Within(Close));

            // The next block can be anywhere from -3.7 to 3.7, so it can miss on the far side.
            DropResult result = DropAt(rules, -3 * side);
            Assert.That(result.Kind, Is.EqualTo(DropKind.Miss));
            Assert.That(result.Fallen.Width, Is.EqualTo(2.6).Within(Close));
            Assert.That(rules.IsOver, Is.True);
            Assert.That(rules.Height, Is.EqualTo(1));
            Assert.Throws<InvalidOperationException>(() => rules.Drop(0));
        }

        [Test]
        public void TouchingOnlyAtTheEdge_IsAMiss()
        {
            var rules = new TowerRules(settings);
            DropAt(rules, 2.4);
            Assert.That(DropAt(rules, -2.6).Kind, Is.EqualTo(DropKind.Miss));
        }

        [Test]
        public void AVerySmallOverlap_StillCounts()
        {
            var rules = new TowerRules(settings);
            DropAt(rules, 2.4);
            Assert.That(DropAt(rules, -2.59).Kind, Is.EqualTo(DropKind.Cut));
            Assert.That(rules.Top.Width, Is.EqualTo(0.01).Within(Close));
        }

        [TestCase(0)]
        [TestCase(0.15)]
        [TestCase(-0.15)]
        public void NearlyExact_SnapsIntoPlace(double offset)
        {
            var rules = new TowerRules(settings);
            DropResult result = DropAt(rules, offset);
            Assert.That(result.Kind, Is.EqualTo(DropKind.Perfect));
            Assert.That(rules.Top.Center, Is.Zero);
            Assert.That(rules.Top.Width, Is.EqualTo(5));
            Assert.That(rules.PerfectStreak, Is.EqualTo(1));
        }

        [TestCase(0.151)]
        [TestCase(-0.151)]
        public void JustOutsideTheTolerance_IsCut(double offset) =>
            Assert.That(DropAt(new TowerRules(settings), offset).Kind, Is.EqualTo(DropKind.Cut));

        [Test]
        public void ANormalDrop_ResetsTheStreak()
        {
            var rules = new TowerRules(settings);
            DropAt(rules, 0);
            DropAt(rules, 0);
            DropAt(rules, 0.5);
            Assert.That(rules.PerfectStreak, Is.Zero);
            Assert.That(rules.BestPerfectStreak, Is.EqualTo(2));
        }

        [Test]
        public void Regrow_StartsAtTheThirdPerfectAndStopsAtTheStartingWidth()
        {
            var rules = new TowerRules(settings);
            DropAt(rules, 0.6);
            double[] expected = { 4.4, 4.4, 4.65, 4.9, 5, 5 };
            foreach (double width in expected)
            {
                DropAt(rules, 0);
                Assert.That(rules.Top.Width, Is.EqualTo(width).Within(Close));
            }
        }

        [Test]
        public void Regrow_NearTheSide_StaysInsideThePlayArea()
        {
            var state = new TowerState
            {
                height = 1, centers = new[] { 0.0, 4.5 }, widths = new[] { 5.0, 1.0 }
            };
            Assert.That(TowerRules.TryRestore(settings, state, out TowerRules rules), Is.True);
            for (int i = 0; i < 10; i++)
            {
                Assert.That(DropAt(rules, 0).Kind, Is.EqualTo(DropKind.Perfect));
                Assert.That(rules.Top.Right, Is.LessThanOrEqualTo(5 + Close));
            }

            Assert.That(rules.Top.Width, Is.EqualTo(3).Within(Close));
        }

        [Test]
        public void Speed_RisesEvenlyUpToTheMaximum()
        {
            var rules = new TowerRules(settings);
            for (int height = 0; height < 120; height++)
            {
                Assert.That(rules.Height, Is.EqualTo(height));
                Assert.That(rules.Speed, Is.EqualTo(Math.Min(9, 4 + 0.06 * height)).Within(Close));
                DropAt(rules, 0);
            }

            Assert.That(rules.Speed, Is.EqualTo(9));
        }

        [Test]
        public void PerfectDrops_ScoreOnlyOneEach()
        {
            var rules = new TowerRules(settings);
            for (int i = 0; i < 5; i++)
            {
                DropAt(rules, 0);
            }

            Assert.That(rules.Height, Is.EqualTo(5));
        }

        [Test]
        public void Block_StartsFromOppositeSidesAndTurnsAtTheEdge()
        {
            var rules = new TowerRules(settings);
            Assert.That(rules.MovingBlockAt(0).Left, Is.EqualTo(-5).Within(Close));
            Assert.That(rules.MovingBlockAt(1.25).Right, Is.EqualTo(5).Within(Close));
            Assert.That(rules.MovingBlockAt(1.5).Right, Is.EqualTo(4).Within(Close));
            Assert.That(rules.MovingBlockAt(2.5).Left, Is.EqualTo(-5).Within(Close));
            DropAt(rules, 0);
            Assert.That(rules.MovingBlockAt(0).Right, Is.EqualTo(5).Within(Close));
        }

        [Test]
        public void Continue_WorksOnceFromTheLastPlacedBlock()
        {
            var rules = new TowerRules(settings);
            Assert.That(rules.TryContinue(), Is.False);
            DropAt(rules, 2.4);
            TowerBlock top = rules.Top;
            DropAt(rules, -3);
            Assert.That(rules.CanContinue, Is.True);
            Assert.That(rules.TryContinue(), Is.True);
            Assert.That(rules.IsOver, Is.False);
            Assert.That(rules.Height, Is.EqualTo(1));
            Assert.That(rules.Top, Is.EqualTo(top));

            // The one continue is remembered in the save.
            Assert.That(TowerRules.TryRestore(settings, rules.ToState(0, 0f), out TowerRules loaded), Is.True);
            DropAt(loaded, -3);
            Assert.That(loaded.IsOver, Is.True);
            Assert.That(loaded.TryContinue(), Is.False);
        }

        [Test]
        public void SameTapTime_GivesTheSameResultAtAnyFrameRate()
        {
            double[] taps = { 0.61, 0.7003, 0.655, 0.5871, 0.9, 0.642, 0.71 };
            var finals = new[] { 30, 60, 120 }.Select(fps => PlayWithFrames(fps, taps)).ToArray();
            Assert.That(finals[0].Height, Is.GreaterThan(3));
            foreach (TowerRules rules in finals)
            {
                Assert.That(rules.Height, Is.EqualTo(finals[0].Height));
                Assert.That(rules.Top.Center, Is.EqualTo(finals[0].Top.Center).Within(1e-9));
                Assert.That(rules.Top.Width, Is.EqualTo(finals[0].Top.Width).Within(1e-9));
            }
        }

        // Like the real game: a tap is noticed on the next frame, but it carries its own exact time.
        private TowerRules PlayWithFrames(int fps, double[] tapsAfterStart)
        {
            var rules = new TowerRules(settings);
            var clock = new BlockClock();
            double now = 100;
            foreach (double tap in tapsAfterStart)
            {
                if (rules.IsOver)
                {
                    break;
                }

                clock.Reset();
                clock.Run(now);
                double tapTime = now + tap;
                while (now < tapTime)
                {
                    now += 1.0 / fps;
                }

                rules.Drop(clock.SecondsAt(tapTime));
            }

            return rules;
        }

        [Test]
        public void Clock_CarriesOnAfterAPause()
        {
            var clock = new BlockClock();
            clock.Run(10);
            clock.Stop(10.5);
            Assert.That(clock.SecondsAt(50), Is.EqualTo(0.5));
            clock.Run(60);
            Assert.That(clock.SecondsAt(60.25), Is.EqualTo(0.75).Within(Close));
            Assert.That(clock.SecondsAt(1), Is.Zero);
        }

        [Test]
        public void TallTower_RemembersOnlyTheNewestBlocks()
        {
            var rules = new TowerRules(settings);
            for (int i = 0; i < 500; i++)
            {
                DropAt(rules, 0);
            }

            Assert.That(rules.Height, Is.EqualTo(500));
            Assert.That(rules.RecentBlocks.Count, Is.EqualTo(TowerRules.RememberedBlocks));
        }
    }
}
