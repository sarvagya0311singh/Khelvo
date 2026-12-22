using System;
using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>
    /// Runs a match against the CPU. The CPU's number for the next ball is locked as soon as the ball
    /// before it is finished, so it is always fixed before the player picks.
    /// </summary>
    public sealed class HandCricketSession
    {
        private readonly ICpuBrain brain;
        private readonly IRandomSource random;
        private readonly int cpuFavourite;
        private int lockedCpuPick;

        /// <param name="brain">Leave out for the normal CPU of this difficulty. Tests can pass their own.</param>
        public HandCricketSession(MatchFormat format, CpuDifficulty difficulty, Side firstBatter,
            IRandomSource random, ICpuBrain brain = null)
        {
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            Difficulty = difficulty;
            Match = new HandCricketMatch(format, firstBatter);
            cpuFavourite = WeightedPick.Any(random);
            this.brain = brain ?? CreateBrain(difficulty, cpuFavourite);
            LockCpuPick();
        }

        private HandCricketSession(MatchState state, HandCricketMatch match, IRandomSource random)
        {
            this.random = random;
            Difficulty = (CpuDifficulty)state.difficulty;
            Match = match;
            cpuFavourite = state.cpuFavourite;
            brain = CreateBrain(Difficulty, cpuFavourite);
            lockedCpuPick = state.lockedCpuPick;
        }

        public HandCricketMatch Match { get; }
        public CpuDifficulty Difficulty { get; }

        public bool IsCpuPickLocked => lockedCpuPick != 0;

        /// <summary>Reveals both numbers. The CPU's number was locked before this was called.</summary>
        public CompletedBall PlayBall(int playerPick)
        {
            CompletedBall ball = Match.Play(playerPick, lockedCpuPick);
            lockedCpuPick = 0;
            if (!Match.IsOver)
            {
                LockCpuPick();
            }

            return ball;
        }

        public MatchState ToState(float playSeconds)
        {
            int count = Match.Balls.Count;
            var state = new MatchState
            {
                format = (int)Match.Format,
                difficulty = (int)Difficulty,
                firstBatter = (int)Match.FirstBatter,
                cpuFavourite = cpuFavourite,
                lockedCpuPick = lockedCpuPick,
                playSeconds = playSeconds,
                playerPicks = new int[count],
                cpuPicks = new int[count]
            };

            for (int i = 0; i < count; i++)
            {
                state.playerPicks[i] = Match.Balls[i].PlayerPick;
                state.cpuPicks[i] = Match.Balls[i].CpuPick;
            }

            return state;
        }

        /// <summary>Rebuilds a saved match by replaying its balls. Returns false if the save makes no sense.</summary>
        public static bool TryRestore(MatchState state, IRandomSource random, out HandCricketSession session)
        {
            session = null;
            if (state?.playerPicks == null || state.cpuPicks == null
                || state.playerPicks.Length != state.cpuPicks.Length
                || !Enum.IsDefined(typeof(MatchFormat), state.format)
                || !Enum.IsDefined(typeof(CpuDifficulty), state.difficulty)
                || !Enum.IsDefined(typeof(Side), state.firstBatter)
                || !HandCricketMatch.IsPick(state.cpuFavourite)
                || !HandCricketMatch.IsPick(state.lockedCpuPick)
                || !(state.playSeconds >= 0f) || float.IsInfinity(state.playSeconds))
            {
                return false;
            }

            var match = new HandCricketMatch((MatchFormat)state.format, (Side)state.firstBatter);
            for (int i = 0; i < state.playerPicks.Length; i++)
            {
                if (match.IsOver || !HandCricketMatch.IsPick(state.playerPicks[i])
                    || !HandCricketMatch.IsPick(state.cpuPicks[i]))
                {
                    return false;
                }

                match.Play(state.playerPicks[i], state.cpuPicks[i]);
            }

            if (match.IsOver)
            {
                return false;
            }

            session = new HandCricketSession(state, match, random);
            return true;
        }

        private static ICpuBrain CreateBrain(CpuDifficulty difficulty, int favourite)
        {
            switch (difficulty)
            {
                case CpuDifficulty.Easy: return new EasyCpu(favourite);
                case CpuDifficulty.Medium: return new MediumCpu();
                case CpuDifficulty.Hard: return new HardCpu();
                default: throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }

        private void LockCpuPick()
        {
            int pick = brain.Choose(new CpuView(Match), random);
            lockedCpuPick = HandCricketMatch.IsPick(pick)
                ? pick
                : throw new InvalidOperationException($"The CPU picked {pick}.");
        }
    }
}
