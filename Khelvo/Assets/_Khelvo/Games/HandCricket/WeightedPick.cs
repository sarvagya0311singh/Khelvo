using System;
using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>Helps a CPU pick a number when some numbers are more likely than others.</summary>
    public static class WeightedPick
    {
        private const int Precision = 1000000;

        /// <param name="weights">Six weights. The first is for number 1.</param>
        public static int Choose(double[] weights, IRandomSource random)
        {
            double total = 0;
            foreach (double weight in weights)
            {
                total += weight;
            }

            double roll = random.Next(Precision) * total / Precision;
            for (int i = 0; i < weights.Length - 1; i++)
            {
                roll -= weights[i];
                if (roll < 0)
                {
                    return i + 1;
                }
            }

            return weights.Length;
        }

        public static int Any(IRandomSource random) => random.Next(HandCricketMatch.HighestPick) + 1;
    }
}
