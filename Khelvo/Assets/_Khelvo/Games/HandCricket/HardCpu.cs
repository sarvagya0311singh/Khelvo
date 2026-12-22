using System;
using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>
    /// Guesses what the player may do next from their earlier picks in this match: favourite numbers,
    /// and what usually follows their last number. Until it has seen enough, it plays a balanced mix.
    /// Some picks are always random, so it cannot be predicted.
    /// </summary>
    public sealed class HardCpu : ICpuBrain
    {
        private const int Picks = HandCricketMatch.HighestPick;

        // How many balls' worth of trust to give the balanced guess before believing the player's habits.
        private const double StartingTrust = 3;
        private const double OtherRoleWeight = 0.6;
        private const double FollowWeight = 1.5;
        private const double MemoryFade = 0.97;

        private const double RandomShare = 0.12;

        // Smaller numbers make the CPU go for its best guess more often.
        private const double FirstInningsSpread = 0.45;
        private const double ChaseSpread = 0.035;

        private readonly MatchValues values = new MatchValues();

        public int Choose(CpuView view, IRandomSource random)
        {
            (double[] afterRuns, double afterWicket) = values.Outcomes(
                view.IsChase, view.RunsNeeded, view.BallsLeft, view.WicketsLeft);

            double[] balanced = view.IsCpuBatting
                ? MatchValues.BestBowling(afterRuns, afterWicket).mix
                : MatchValues.BestBatting(afterRuns, afterWicket);
            double[] guess = GuessPlayer(view, balanced);

            var scores = new double[Picks];
            double best = double.MinValue;
            for (int i = 0; i < Picks; i++)
            {
                double wicketGap = afterRuns[i] - afterWicket;
                scores[i] = view.IsCpuBatting
                    ? afterRuns[i] - guess[i] * wicketGap
                    : guess[i] * wicketGap;
                best = Math.Max(best, scores[i]);
            }

            double spread = view.IsChase ? ChaseSpread : FirstInningsSpread;
            var weights = new double[Picks];
            double total = 0;
            for (int i = 0; i < Picks; i++)
            {
                weights[i] = Math.Exp((scores[i] - best) / spread);
                total += weights[i];
            }

            for (int i = 0; i < Picks; i++)
            {
                weights[i] = weights[i] / total * (1 - RandomShare) + RandomShare / Picks;
            }

            return WeightedPick.Choose(weights, random);
        }

        /// <summary>How likely each number is to be the player's next pick. Adds up to 1.</summary>
        private static double[] GuessPlayer(CpuView view, double[] balanced)
        {
            var guess = new double[Picks];
            double total = 0;
            for (int i = 0; i < Picks; i++)
            {
                guess[i] = balanced[i] * StartingTrust;
                total += guess[i];
            }

            int count = view.CompletedBalls.Count;
            double memory = 1;
            for (int i = count - 1; i >= 0; i--)
            {
                CompletedBall ball = view.CompletedBalls[i];
                bool isSameRole = ball.Batter == Side.Cpu == view.IsCpuBatting;
                double weight = memory * (isSameRole ? 1 : OtherRoleWeight);

                bool followsLastPick = i > 0
                    && view.CompletedBalls[i - 1].PlayerPick == view.CompletedBalls[count - 1].PlayerPick;
                weight *= followsLastPick ? 1 + FollowWeight : 1;

                guess[ball.PlayerPick - 1] += weight;
                total += weight;
                memory *= MemoryFade;
            }

            for (int i = 0; i < Picks; i++)
            {
                guess[i] /= total;
            }

            return guess;
        }
    }
}
