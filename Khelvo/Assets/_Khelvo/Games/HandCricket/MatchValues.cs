using System;
using System.Collections.Generic;

namespace Khelvo.Games.HandCricket
{
    /// <summary>
    /// Works out how good a match situation is for the batting side when both sides play well.
    /// In the first innings the value is expected runs. In a chase it is the chance of winning.
    /// </summary>
    public sealed class MatchValues
    {
        private const int Picks = HandCricketMatch.HighestPick;

        private readonly Dictionary<(bool chase, int needed, int balls, int wickets), double> known =
            new Dictionary<(bool chase, int needed, int balls, int wickets), double>();

        /// <summary>The value after the batter scores with each number, and after a wicket.</summary>
        public (double[] afterRuns, double afterWicket) Outcomes(bool chase, int needed, int balls, int wickets)
        {
            var afterRuns = new double[Picks];
            for (int i = 0; i < Picks; i++)
            {
                int runs = i + 1;
                afterRuns[i] = chase
                    ? Value(true, needed - runs, balls - 1, wickets)
                    : runs + Value(false, 0, balls - 1, wickets);
            }

            return (afterRuns, Value(chase, needed, balls - 1, wickets - 1));
        }

        /// <summary>
        /// The mix of numbers a perfect bowler would use, and the value it holds the batter to.
        /// Against this mix, no useful number is better for the batter than any other.
        /// </summary>
        public static (double[] mix, double value) BestBowling(double[] afterRuns, double afterWicket)
        {
            var mix = new double[Picks];

            // Numbers worth less than the final value are not worth guarding, so drop them from the bottom.
            for (int lowest = 0; lowest < Picks; lowest++)
            {
                double inverse = 0;
                double share = 0;
                for (int i = lowest; i < Picks; i++)
                {
                    double gap = afterRuns[i] - afterWicket;
                    if (gap <= 0)
                    {
                        continue;
                    }

                    inverse += 1 / gap;
                    share += afterRuns[i] / gap;
                }

                if (inverse == 0)
                {
                    break;
                }

                double value = (share - 1) / inverse;
                if (lowest < Picks - 1 && afterRuns[lowest] < value)
                {
                    continue;
                }

                for (int i = lowest; i < Picks; i++)
                {
                    double gap = afterRuns[i] - afterWicket;
                    mix[i] = gap > 0 ? Math.Max(0, (afterRuns[i] - value) / gap) : 0;
                }

                return (mix, value);
            }

            for (int i = 0; i < Picks; i++)
            {
                mix[i] = 1.0 / Picks;
            }

            return (mix, afterWicket);
        }

        /// <summary>The mix of numbers a perfect batter would use against a perfect bowler.</summary>
        public static double[] BestBatting(double[] afterRuns, double afterWicket)
        {
            double value = BestBowling(afterRuns, afterWicket).value;
            var mix = new double[Picks];
            double total = 0;
            for (int i = 0; i < Picks; i++)
            {
                double gap = afterRuns[i] - afterWicket;
                mix[i] = gap > 0 && afterRuns[i] >= value ? 1 / gap : 0;
                total += mix[i];
            }

            for (int i = 0; i < Picks; i++)
            {
                mix[i] = total > 0 ? mix[i] / total : 1.0 / Picks;
            }

            return mix;
        }

        private double Value(bool chase, int needed, int balls, int wickets)
        {
            if (chase && needed <= 0)
            {
                return 1;
            }

            if (balls <= 0 || wickets <= 0)
            {
                // One run short of the target means equal scores, which is a draw.
                return chase && needed == 1 ? 0.5 : 0;
            }

            var key = (chase, needed, balls, wickets);
            if (!known.TryGetValue(key, out double value))
            {
                (double[] afterRuns, double afterWicket) = Outcomes(chase, needed, balls, wickets);
                value = BestBowling(afterRuns, afterWicket).value;
                known[key] = value;
            }

            return value;
        }
    }
}
