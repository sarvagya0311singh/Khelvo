using System.Collections.Generic;
using System.Linq;

namespace Khelvo.Games.HandCricket
{
    /// <summary>
    /// Everything the CPU is allowed to know: the match situation and the balls already completed.
    /// The player's current pick is not here, because it has not been made yet.
    /// </summary>
    public sealed class CpuView
    {
        public CpuView(HandCricketMatch match)
        {
            IsCpuBatting = match.Batter == Side.Cpu;
            BallsLeft = match.BallsLeft;
            WicketsLeft = match.WicketsLeft;
            IsChase = match.IsSecondInnings;
            RunsNeeded = match.RunsNeeded;
            CompletedBalls = match.Balls.ToArray();
        }

        public bool IsCpuBatting { get; }
        public int BallsLeft { get; }
        public int WicketsLeft { get; }
        public bool IsChase { get; }

        /// <summary>Runs the batting side still needs. 0 during the first innings.</summary>
        public int RunsNeeded { get; }

        public IReadOnlyList<CompletedBall> CompletedBalls { get; }
    }
}
