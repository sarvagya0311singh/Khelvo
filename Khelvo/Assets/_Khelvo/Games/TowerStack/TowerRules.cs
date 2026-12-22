using System;
using System.Collections.Generic;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// The rules of Sky Stack. Plain C# with no Unity code, no random numbers and no frames:
    /// the slab's position depends only on how long it has been sliding.
    /// </summary>
    public sealed class TowerRules
    {
        private const int NotContinued = -1;

        // Hides tiny rounding errors, so "exactly on the limit" is always treated the same way.
        private const double Tiny = 0.000000001;

        private readonly TowerSettings settings;
        private readonly List<Slab> slabs = new List<Slab>();
        private readonly List<double> offsets = new List<double>();
        private int continuedAt = NotContinued;

        public TowerRules(TowerSettings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
            slabs.Add(new Slab(0, 0, settings.startSize, settings.startSize));
        }

        public int Score { get; private set; }

        /// <summary>Slabs placed, not counting the first one.</summary>
        public int Height => slabs.Count - 1;
        public int Streak { get; private set; }
        public int BestStreak { get; private set; }
        public bool IsOver { get; private set; }
        public bool HasContinued => continuedAt != NotContinued;

        /// <summary>The whole tower. The first slab is at the bottom.</summary>
        public IReadOnlyList<Slab> Slabs => slabs;
        public Slab Top => slabs[slabs.Count - 1];

        /// <summary>The number of slabs in the tower. The sliding slab has this level too.</summary>
        public int Level => slabs.Count;
        public double Speed =>
            settings.startSpeed + Math.Min(Level, settings.lastFasterLevel) * settings.speedPerLevel;
        public SlideAxis Axis => Height % 2 == 0 ? SlideAxis.X : SlideAxis.Z;
        public bool CanContinue => IsOver && !HasContinued;

        /// <summary>The sliding slab after the given time. It turns round at once at each end.</summary>
        public Slab MovingSlabAt(double seconds)
        {
            double fromStart = Travelled(seconds, out bool isGoingBack);
            double offset = isGoingBack ? settings.range * 3 - fromStart : fromStart - settings.range;
            return Top.MovedTo(Axis, Top.CenterOn(Axis) + offset);
        }

        /// <summary>Drops the slab at the place it had after sliding for the given time.</summary>
        public DropResult Drop(double seconds)
        {
            double offset = MovingSlabAt(seconds).CenterOn(Axis) - Top.CenterOn(Axis);
            Travelled(seconds, out bool isGoingBack);
            return DropAt(offset, isGoingBack ? -1 : 1);
        }

        /// <summary>Carries on after a miss, from the last placed slab. Works once per game.</summary>
        public bool TryContinue()
        {
            if (!CanContinue)
            {
                return false;
            }

            continuedAt = Height;
            IsOver = false;
            return true;
        }

        public TowerState ToState(int bestScoreBefore, float playSeconds) => new TowerState
        {
            offsets = offsets.ToArray(),
            continuedAt = continuedAt,
            bestScoreBefore = bestScoreBefore,
            playSeconds = playSeconds
        };

        /// <summary>Builds a saved tower again, drop by drop. Returns false if the save makes no sense.</summary>
        public static bool TryRestore(TowerSettings settings, TowerState state, out TowerRules rules)
        {
            rules = null;
            if (state?.offsets == null || state.bestScoreBefore < 0
                || !(state.playSeconds >= 0f) || float.IsInfinity(state.playSeconds))
            {
                return false;
            }

            var restored = new TowerRules(settings);
            for (int i = 0; i <= state.offsets.Length; i++)
            {
                if (i == state.continuedAt)
                {
                    restored.continuedAt = i;
                    restored.Streak = 0;
                }

                if (i == state.offsets.Length)
                {
                    break;
                }

                double offset = state.offsets[i];

                // Written this way round so that "not a number" also fails.
                bool isInRange = Math.Abs(offset) <= settings.range + Tiny;
                if (!isInRange || restored.DropAt(offset, 1).Kind == DropKind.Miss)
                {
                    return false;
                }
            }

            if (restored.continuedAt != state.continuedAt)
            {
                return false;
            }

            rules = restored;
            return true;
        }

        // The distance along one full trip there and back.
        private double Travelled(double seconds, out bool isGoingBack)
        {
            double distance = Math.Max(0, seconds) * Speed % (settings.range * 4);
            isGoingBack = distance > settings.range * 2;
            return distance;
        }

        private DropResult DropAt(double offset, int direction)
        {
            if (IsOver)
            {
                throw new InvalidOperationException("The game is over.");
            }

            SlideAxis axis = Axis;
            double speed = Speed;
            Slab top = Top;
            double size = top.SizeOn(axis);
            double distance = Math.Abs(offset);

            if (distance <= settings.perfectTolerance + Tiny)
            {
                Streak++;
                BestStreak = Math.Max(BestStreak, Streak);
                Slab snapped = Streak >= settings.perfectsToGrow ? Grown(top) : top;
                Place(snapped, 0, 1 + Math.Min(settings.maxPerfectBonus, Streak));
                return new DropResult(DropKind.Perfect, axis, snapped, default, 0, speed);
            }

            Slab moving = top.MovedTo(axis, top.CenterOn(axis) + offset);
            double overlap = size - distance;
            Streak = 0;
            if (overlap <= Tiny)
            {
                IsOver = true;
                return new DropResult(DropKind.Miss, axis, default, moving, direction, speed);
            }

            int side = Math.Sign(offset);
            double keptCenter = top.CenterOn(axis) + offset / 2;
            Slab kept = top.With(axis, keptCenter, overlap);
            Slab cut = top.With(axis, keptCenter + side * size / 2, distance);
            Place(kept, offset, 1);
            return new DropResult(DropKind.Cut, axis, kept, cut, side, speed);
        }

        // Grows from the centre on both axes, so it repairs mistakes but never passes the first size.
        private Slab Grown(Slab slab) => new Slab(slab.X, slab.Z,
            Math.Min(settings.startSize, slab.Width + settings.growth),
            Math.Min(settings.startSize, slab.Depth + settings.growth));

        private void Place(Slab slab, double offset, int points)
        {
            slabs.Add(slab);
            offsets.Add(offset);
            Score += points;
        }
    }
}
