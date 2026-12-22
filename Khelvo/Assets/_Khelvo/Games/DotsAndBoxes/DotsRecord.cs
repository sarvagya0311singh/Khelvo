using System;
using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>Wins, losses and draws for each difficulty and board size, and winning streaks.</summary>
    [Serializable]
    public sealed class DotsRecord
    {
        private const int Sizes = 3;
        private const int Groups = 3 * Sizes;

        public int[] wins = new int[Groups];
        public int[] losses = new int[Groups];
        public int[] draws = new int[Groups];
        public int currentStreak;
        public int bestStreak;

        public bool IsValid => IsCountList(wins) && IsCountList(losses) && IsCountList(draws)
            && currentStreak >= 0 && bestStreak >= currentStreak;

        public int Wins(CpuDifficulty difficulty, BoardSize size) => wins[Group(difficulty, size)];

        public int Losses(CpuDifficulty difficulty, BoardSize size) => losses[Group(difficulty, size)];

        public int Draws(CpuDifficulty difficulty, BoardSize size) => draws[Group(difficulty, size)];

        /// <summary>A win adds to the streak, a loss ends it, and a draw leaves it alone.</summary>
        public void Add(CpuDifficulty difficulty, BoardSize size, GameOutcome outcome)
        {
            int group = Group(difficulty, size);
            switch (outcome)
            {
                case GameOutcome.Win:
                    wins[group]++;
                    currentStreak++;
                    bestStreak = Math.Max(bestStreak, currentStreak);
                    break;
                case GameOutcome.Lose:
                    losses[group]++;
                    currentStreak = 0;
                    break;
                case GameOutcome.Draw:
                    draws[group]++;
                    break;
            }
        }

        private static int Group(CpuDifficulty difficulty, BoardSize size) => (int)difficulty * Sizes + (int)size;

        private static bool IsCountList(int[] counts) =>
            counts != null && counts.Length == Groups && Array.TrueForAll(counts, count => count >= 0);
    }
}
