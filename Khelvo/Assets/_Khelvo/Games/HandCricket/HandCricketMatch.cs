using System;
using System.Collections.Generic;
using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>
    /// The rules of one match after the toss. Plain C# with no Unity code.
    /// It receives both numbers for a ball together, and knows nothing about how they were picked.
    /// </summary>
    public sealed class HandCricketMatch
    {
        public const int LowestPick = 1;
        public const int HighestPick = 6;

        private readonly List<CompletedBall> balls = new List<CompletedBall>();
        private InningsScore first;
        private InningsScore second;

        public HandCricketMatch(MatchFormat format, Side firstBatter)
        {
            Format = format;
            FirstBatter = firstBatter;
            Rules = FormatRules.For(format);
        }

        public MatchFormat Format { get; }
        public FormatRules Rules { get; }
        public Side FirstBatter { get; }
        public IReadOnlyList<CompletedBall> Balls => balls;

        public bool IsSecondInnings => IsAllDone(first);
        public Side Batter => IsSecondInnings ? Other(FirstBatter) : FirstBatter;

        /// <summary>The second side needs this many runs to win.</summary>
        public int Target => first.Runs + 1;

        public int BallsLeft => Rules.Balls - Current.Balls;
        public int WicketsLeft => Rules.Wickets - Current.Wickets;

        /// <summary>Runs the second side still needs. 0 during the first innings.</summary>
        public int RunsNeeded => IsSecondInnings ? Math.Max(0, Target - second.Runs) : 0;

        public bool IsInningsBreak => IsSecondInnings && second.Balls == 0;
        public bool IsOver => IsSecondInnings && (second.Runs >= Target || IsAllDone(second));

        /// <summary>The result for the player. Only correct once the match is over.</summary>
        public GameOutcome Outcome
        {
            get
            {
                int player = ScoreOf(Side.Player).Runs;
                int cpu = ScoreOf(Side.Cpu).Runs;
                return player > cpu ? GameOutcome.Win : player < cpu ? GameOutcome.Lose : GameOutcome.Draw;
            }
        }

        /// <summary>True if the side batting second won, so the margin is counted in wickets.</summary>
        public bool WonByWickets => second.Runs > first.Runs;

        /// <summary>Wickets still standing for a winning chase, runs for a winning defence, 0 for a draw.</summary>
        public int Margin => WonByWickets ? Rules.Wickets - second.Wickets : first.Runs - second.Runs;

        private InningsScore Current => IsSecondInnings ? second : first;

        public static Side Other(Side side) => side == Side.Player ? Side.Cpu : Side.Player;

        public static bool IsPick(int number) => number >= LowestPick && number <= HighestPick;

        public InningsScore ScoreOf(Side side) => side == FirstBatter ? first : second;

        public CompletedBall Play(int playerPick, int cpuPick)
        {
            if (IsOver)
            {
                throw new InvalidOperationException("The match is over.");
            }

            if (!IsPick(playerPick) || !IsPick(cpuPick))
            {
                throw new ArgumentOutOfRangeException(nameof(playerPick), "Numbers must be from 1 to 6.");
            }

            var ball = new CompletedBall(Batter, playerPick, cpuPick);
            if (IsSecondInnings)
            {
                second.Add(ball);
            }
            else
            {
                first.Add(ball);
            }

            balls.Add(ball);
            return ball;
        }

        private bool IsAllDone(InningsScore innings) =>
            innings.Wickets >= Rules.Wickets || innings.Balls >= Rules.Balls;
    }
}
