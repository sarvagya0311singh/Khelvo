using System;
using System.Linq;
using Khelvo.Games.TowerStack;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class TowerRulesTests
    {
        private const double Close = 0.0000001;
        private readonly TowerSettings settings = new TowerSettings();

        // The time at which the slab, on its first pass, is this far past the middle of the tower.
        private double TimeFor(TowerRules rules, double offset) => (settings.range + offset) / rules.Speed;

        private DropResult DropAt(TowerRules rules, double offset) => rules.Drop(TimeFor(rules, offset));

        private TowerRules WithPerfects(int count)
        {
            var rules = new TowerRules(settings);
            for (int i = 0; i < count; i++)
            {
                Assert.That(DropAt(rules, 0).Kind, Is.EqualTo(DropKind.Perfect));
            }

            return rules;
        }

        [Test]
        public void SettingsAsset_HasTheNumbersFromTheSpec()
        {
            TowerSettings asset = UnityEditor.AssetDatabase.LoadAssetAtPath<TowerStackSettings>(
                "Assets/_Khelvo/Games/TowerStack/TowerStackSettings.asset").Rules;
            Assert.That(UnityEngine.JsonUtility.ToJson(asset),
                Is.EqualTo(UnityEngine.JsonUtility.ToJson(new TowerSettings())));
        }

        [Test]
        public void NewGame_StartsWithOneFullSlab()
        {
            var rules = new TowerRules(settings);
            Assert.That(rules.Height, Is.Zero);
            Assert.That(rules.Score, Is.Zero);
            Assert.That(rules.Top, Is.EqualTo(new Slab(0, 0, 3, 3)));
        }

        [Test]
        public void Slabs_AlternateBetweenXAndZ()
        {
            var rules = new TowerRules(settings);
            foreach (SlideAxis axis in new[] { SlideAxis.X, SlideAxis.Z, SlideAxis.X, SlideAxis.Z })
            {
                Assert.That(rules.Axis, Is.EqualTo(axis));
                Slab start = rules.MovingSlabAt(0);
                Assert.That(start.CenterOn(axis), Is.EqualTo(-4.8).Within(Close));
                Assert.That(start.CenterOn(axis == SlideAxis.X ? SlideAxis.Z : SlideAxis.X), Is.Zero.Within(Close));
                DropAt(rules, 0);
            }
        }

        [Test]
        public void Slab_TurnsRoundAtBothEnds()
        {
            var rules = new TowerRules(settings);
            double trip = 9.6 / rules.Speed;
            Assert.That(rules.MovingSlabAt(trip).X, Is.EqualTo(4.8).Within(Close));
            Assert.That(rules.MovingSlabAt(trip * 1.25).X, Is.EqualTo(2.4).Within(Close));
            Assert.That(rules.MovingSlabAt(trip * 2).X, Is.EqualTo(-4.8).Within(Close));
            Assert.That(rules.MovingSlabAt(trip * 2.25).X, Is.EqualTo(-2.4).Within(Close));
        }

        [TestCase(SlideAxis.X, 1)]
        [TestCase(SlideAxis.X, -1)]
        [TestCase(SlideAxis.Z, 1)]
        [TestCase(SlideAxis.Z, -1)]
        public void Overhang_IsCutOffExactly(SlideAxis axis, int side)
        {
            TowerRules rules = WithPerfects(axis == SlideAxis.X ? 0 : 1);
            DropResult result = DropAt(rules, side * 0.8);
            SlideAxis other = axis == SlideAxis.X ? SlideAxis.Z : SlideAxis.X;
            Assert.That(result.Kind, Is.EqualTo(DropKind.Cut));
            Assert.That(result.Axis, Is.EqualTo(axis));
            Assert.That(result.Side, Is.EqualTo(side));
            Assert.That(result.Placed.SizeOn(axis), Is.EqualTo(2.2).Within(Close));
            Assert.That(result.Placed.CenterOn(axis), Is.EqualTo(side * 0.4).Within(Close));
            Assert.That(result.Fallen.SizeOn(axis), Is.EqualTo(0.8).Within(Close));
            Assert.That(result.Fallen.CenterOn(axis), Is.EqualTo(side * 1.9).Within(Close));
            Assert.That(result.Placed.SizeOn(other), Is.EqualTo(3));
            Assert.That(result.Fallen.SizeOn(other), Is.EqualTo(3));
            Assert.That(rules.MovingSlabAt(0).SizeOn(axis), Is.EqualTo(2.2).Within(Close));
            Assert.That(rules.Streak, Is.Zero);
        }

        [Test]
        public void Miss_EndsTheRunAndKeepsTheDirection()
        {
            var rules = new TowerRules(settings);
            DropResult early = DropAt(rules, -3.5);
            Assert.That(early.Kind, Is.EqualTo(DropKind.Miss));
            Assert.That(early.Side, Is.EqualTo(1));
            Assert.That(early.Fallen.Width, Is.EqualTo(3));
            Assert.That(rules.IsOver, Is.True);
            Assert.That(rules.Height, Is.Zero);
            Assert.That(rules.Score, Is.Zero);
            Assert.Throws<InvalidOperationException>(() => rules.Drop(0));

            var second = new TowerRules(settings);
            Assert.That(second.Drop(9.6 / second.Speed + 0.1).Side, Is.EqualTo(-1));
        }

        [TestCase(0.12, DropKind.Perfect)]
        [TestCase(-0.12, DropKind.Perfect)]
        [TestCase(0.1201, DropKind.Cut)]
        [TestCase(-0.1201, DropKind.Cut)]
        [TestCase(2.999, DropKind.Cut)]
        [TestCase(3, DropKind.Miss)]
        [TestCase(-3, DropKind.Miss)]
        public void Limits_AreExact(double offset, DropKind expected) =>
            Assert.That(DropAt(new TowerRules(settings), offset).Kind, Is.EqualTo(expected));

        [Test]
        public void Tolerance_DoesNotDependOnTheSize()
        {
            var rules = new TowerRules(settings);
            DropAt(rules, 2.95);
            DropAt(rules, 0);
            Assert.That(rules.Top.Width, Is.EqualTo(0.05).Within(Close));
            Assert.That(DropAt(rules, 0.119).Kind, Is.EqualTo(DropKind.Perfect));
        }

        [Test]
        public void Growth_StartsAtTheThirdPerfectOnBothSidesAndStopsAtThree()
        {
            var rules = new TowerRules(settings);
            DropAt(rules, 0.4);
            DropAt(rules, 0.3);
            Slab before = rules.Top;
            DropAt(rules, 0);
            DropAt(rules, 0);
            Assert.That(rules.Top, Is.EqualTo(before));

            double[] widths = { 2.76, 2.92, 3, 3 };
            double[] depths = { 2.86, 3, 3, 3 };
            for (int i = 0; i < widths.Length; i++)
            {
                DropAt(rules, 0.1);
                Assert.That(rules.Top.Width, Is.EqualTo(widths[i]).Within(Close));
                Assert.That(rules.Top.Depth, Is.EqualTo(depths[i]).Within(Close));
                Assert.That(rules.Top.X, Is.EqualTo(before.X));
                Assert.That(rules.Top.Z, Is.EqualTo(before.Z));
            }
        }

        [Test]
        public void SloppyDrop_ResetsTheStreak()
        {
            TowerRules rules = WithPerfects(4);
            DropAt(rules, 0.5);
            Assert.That(rules.Streak, Is.Zero);
            Assert.That(rules.BestStreak, Is.EqualTo(4));
            Slab small = rules.Top;
            DropAt(rules, 0);
            DropAt(rules, 0);
            Assert.That(rules.Top, Is.EqualTo(small));
        }

        [Test]
        public void Score_PaysTheStreakUpToFive()
        {
            var rules = new TowerRules(settings);
            int[] expected = { 2, 5, 9, 14, 20, 26, 32 };
            foreach (int score in expected)
            {
                DropAt(rules, 0);
                Assert.That(rules.Score, Is.EqualTo(score));
            }

            DropAt(rules, 0.5);
            Assert.That(rules.Score, Is.EqualTo(33));
            Assert.That(rules.Height, Is.EqualTo(8));
        }

        [Test]
        public void TwentySixPerfects_GiveExactly146() => Assert.That(WithPerfects(26).Score, Is.EqualTo(146));

        [Test]
        public void Speed_StopsRisingAtLevel70()
        {
            var rules = new TowerRules(settings);
            for (int level = 1; level < 90; level++)
            {
                Assert.That(rules.Speed, Is.EqualTo(3.4 + Math.Min(level, 70) * 0.055).Within(Close));
                DropAt(rules, 0);
            }

            Assert.That(rules.Speed, Is.EqualTo(7.25).Within(Close));
        }

        [Test]
        public void Continue_WorksOnceFromTheLastPlacedSlab()
        {
            TowerRules rules = WithPerfects(2);
            Assert.That(rules.TryContinue(), Is.False);
            Slab top = rules.Top;
            DropAt(rules, 3.5);
            Assert.That(rules.TryContinue(), Is.True);
            Assert.That(rules.IsOver, Is.False);
            Assert.That(rules.Top, Is.EqualTo(top));
            Assert.That(rules.Score, Is.EqualTo(5));
            Assert.That(rules.Streak, Is.Zero);

            // The old streak must not join the new one, now or after loading.
            DropAt(rules, 0);
            DropAt(rules, 0);
            Assert.That(rules.Streak, Is.EqualTo(2));
            Assert.That(rules.Score, Is.EqualTo(10));

            Assert.That(TowerRules.TryRestore(settings, rules.ToState(0, 0f), out TowerRules loaded), Is.True);
            Assert.That(loaded.Streak, Is.EqualTo(2));
            Assert.That(loaded.Score, Is.EqualTo(10));
            DropAt(loaded, 3.5);
            Assert.That(loaded.TryContinue(), Is.False);
        }

        [Test]
        public void SameTapTime_GivesTheSameResultAtAnyFrameRate()
        {
            double[] taps = { 1.41, 1.33, 1.37, 1.3, 1.29, 1.31, 1.2, 1.26 };
            TowerRules[] finals = new[] { 30, 60, 120 }.Select(fps => PlayWithFrames(fps, taps)).ToArray();
            Assert.That(finals[0].Height, Is.GreaterThan(4));
            foreach (TowerRules rules in finals)
            {
                Assert.That(rules.Height, Is.EqualTo(finals[0].Height));
                Assert.That(rules.Score, Is.EqualTo(finals[0].Score));
                Assert.That(rules.Top.Width, Is.EqualTo(finals[0].Top.Width).Within(1e-9));
                Assert.That(rules.Top.Depth, Is.EqualTo(finals[0].Top.Depth).Within(1e-9));
            }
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
    }
}
