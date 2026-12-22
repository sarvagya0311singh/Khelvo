using System;
using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>Wins, losses and draws for each difficulty, and winning streaks.</summary>
    [Serializable]
    public sealed class HandCricketRecord
    {
        public int[] wins = new int[3];
        public int[] losses = new int[3];
        public int[] draws = new int[3];
        public int currentStreak;
        public int bestStreak;

        public bool IsValid => IsCountList(wins) && IsCountList(losses) && IsCountList(draws)
            && currentStreak >= 0 && bestStreak >= currentStreak;

        /// <summary>A win adds to the streak, a loss ends it, and a draw leaves it alone.</summary>
        public void Add(CpuDifficulty difficulty, GameOutcome outcome)
        {
            switch (outcome)
            {
                case GameOutcome.Win:
                    wins[(int)difficulty]++;
                    currentStreak++;
                    bestStreak = Math.Max(bestStreak, currentStreak);
                    break;
                case GameOutcome.Lose:
                    losses[(int)difficulty]++;
                    currentStreak = 0;
                    break;
                case GameOutcome.Draw:
                    draws[(int)difficulty]++;
                    break;
            }
        }

        private static bool IsCountList(int[] counts) =>
            counts != null && counts.Length == 3 && Array.TrueForAll(counts, count => count >= 0);
    }
}
