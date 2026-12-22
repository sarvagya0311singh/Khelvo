using System;
using System.Collections.Generic;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// The rules of Tower Stack. Plain C# with no Unity code, no random numbers and no frames:
    /// the block's position depends only on how long it has been moving.
    /// </summary>
    public sealed class TowerRules
    {
        /// <summary>How many of the newest blocks are remembered, for drawing and saving.</summary>
        public const int RememberedBlocks = 20;

        // Hides tiny rounding errors, so "exactly on the limit" is always treated the same way.
        private const double Tiny = 0.000001;

        private readonly TowerSettings settings;
        private readonly List<TowerBlock> recentBlocks = new List<TowerBlock>(RememberedBlocks + 1);

        public TowerRules(TowerSettings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
            recentBlocks.Add(new TowerBlock(0, settings.startWidth));
        }

        private TowerRules(TowerSettings settings, TowerState state)
        {
            this.settings = settings;
            for (int i = 0; i < state.centers.Length; i++)
            {
                recentBlocks.Add(new TowerBlock(state.centers[i], state.widths[i]));
            }

            Height = state.height;
            PerfectStreak = state.perfectStreak;
            BestPerfectStreak = state.bestPerfectStreak;
            HasContinued = state.hasContinued;
        }

        /// <summary>Blocks placed, not counting the base. This is also the score.</summary>
        public int Height { get; private set; }
        public int PerfectStreak { get; private set; }
        public int BestPerfectStreak { get; private set; }
        public bool IsOver { get; private set; }
        public bool HasContinued { get; private set; }

        /// <summary>The newest blocks, oldest first. The last one is the top of the tower.</summary>
        public IReadOnlyList<TowerBlock> RecentBlocks => recentBlocks;
        public TowerBlock Top => recentBlocks[recentBlocks.Count - 1];

        public double Speed => Math.Min(settings.maxSpeed, settings.startSpeed + settings.speedPerBlock * Height);
        public bool StartsFromLeft => Height % 2 == 0;
        public bool CanContinue => IsOver && !HasContinued;

        /// <summary>The moving block after the given time. It turns around when its edge reaches the side.</summary>
        public TowerBlock MovingBlockAt(double seconds)
        {
            double width = Top.Width;
            double travel = Math.Max(0, settings.areaWidth - width);
            if (travel <= 0)
            {
                return new TowerBlock(0, width);
            }

            double distance = Math.Max(0, seconds) * Speed % (travel * 2);
            double fromStart = distance <= travel ? distance : travel * 2 - distance;
            double fromMiddle = fromStart - travel / 2;
            return new TowerBlock(StartsFromLeft ? fromMiddle : -fromMiddle, width);
        }

        /// <summary>Drops the block at the place it had after moving for the given time.</summary>
        public DropResult Drop(double seconds)
        {
            if (IsOver)
            {
                throw new InvalidOperationException("The game is over.");
            }

            TowerBlock moving = MovingBlockAt(seconds);
            double offset = moving.Center - Top.Center;
            double distance = Math.Abs(offset);

            if (distance <= settings.perfectTolerance + Tiny)
            {
                return PlacePerfect();
            }

            if (distance >= Top.Width - Tiny)
            {
                IsOver = true;
                PerfectStreak = 0;
                return new DropResult(DropKind.Miss, default, moving);
            }

            PerfectStreak = 0;
            TowerBlock kept = TowerBlock.FromEdges(
                Math.Max(moving.Left, Top.Left), Math.Min(moving.Right, Top.Right));
            TowerBlock cut = offset > 0
                ? TowerBlock.FromEdges(Top.Right, moving.Right)
                : TowerBlock.FromEdges(moving.Left, Top.Left);
            Place(kept);
            return new DropResult(DropKind.Cut, kept, cut);
        }

        /// <summary>Carries on after a miss, from the last placed block. Works once per game.</summary>
        public bool TryContinue()
        {
            if (!CanContinue)
            {
                return false;
            }

            HasContinued = true;
            IsOver = false;
            return true;
        }

        public TowerState ToState(int bestHeightBefore, float playSeconds)
        {
            var state = new TowerState
            {
                height = Height,
                perfectStreak = PerfectStreak,
                bestPerfectStreak = BestPerfectStreak,
                hasContinued = HasContinued,
                bestHeightBefore = bestHeightBefore,
                playSeconds = playSeconds,
                centers = new double[recentBlocks.Count],
                widths = new double[recentBlocks.Count]
            };

            for (int i = 0; i < recentBlocks.Count; i++)
            {
                state.centers[i] = recentBlocks[i].Center;
                state.widths[i] = recentBlocks[i].Width;
            }

            return state;
        }

        /// <summary>Rebuilds a saved game. Returns false if the save makes no sense.</summary>
        public static bool TryRestore(TowerSettings settings, TowerState state, out TowerRules rules)
        {
            rules = null;
            if (state?.centers == null || state.widths == null || state.height < 0
                || state.centers.Length != state.widths.Length
                || state.centers.Length != Math.Min(state.height + 1, RememberedBlocks)
                || state.perfectStreak < 0 || state.bestPerfectStreak < state.perfectStreak
                || state.bestPerfectStreak > state.height || state.bestHeightBefore < 0
                || !(state.playSeconds >= 0f) || float.IsInfinity(state.playSeconds))
            {
                return false;
            }

            for (int i = 0; i < state.centers.Length; i++)
            {
                // Written this way round so that "not a number" also fails.
                double reach = Math.Abs(state.centers[i]) + state.widths[i] / 2;
                bool isGood = state.widths[i] > 0 && state.widths[i] <= settings.startWidth + Tiny
                    && reach <= settings.areaWidth / 2 + Tiny;
                if (!isGood)
                {
                    return false;
                }
            }

            rules = new TowerRules(settings, state);
            return true;
        }

        private DropResult PlacePerfect()
        {
            PerfectStreak++;
            BestPerfectStreak = Math.Max(BestPerfectStreak, PerfectStreak);

            TowerBlock placed = Top;
            if (PerfectStreak >= settings.perfectsToRegrow && Top.Width < settings.startWidth)
            {
                double width = Math.Min(settings.startWidth, Top.Width + settings.regrowWidth);

                // Near the side of the play area, grow inwards so the block stays inside.
                double limit = (settings.areaWidth - width) / 2;
                placed = new TowerBlock(Math.Max(-limit, Math.Min(limit, Top.Center)), width);
            }

            Place(placed);
            return new DropResult(DropKind.Perfect, placed, default);
        }

        private void Place(TowerBlock block)
        {
            Height++;
            recentBlocks.Add(block);
            if (recentBlocks.Count > RememberedBlocks)
            {
                recentBlocks.RemoveAt(0);
            }
        }
    }
}
