using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>Mostly random, but leans towards numbers that make sense in the match situation.</summary>
    public sealed class MediumCpu : ICpuBrain
    {
        private const int RandomPercent = 60;

        public int Choose(CpuView view, IRandomSource random)
        {
            if (random.Next(100) < RandomPercent)
            {
                return WeightedPick.Any(random);
            }

            // Near the end of a chase, any number that finishes it is equally useful to both sides.
            // Otherwise big numbers matter most: they score most, and stop the most runs.
            bool canFinish = view.IsChase && view.RunsNeeded <= HandCricketMatch.HighestPick;
            var weights = new double[HandCricketMatch.HighestPick];
            for (int number = 1; number <= weights.Length; number++)
            {
                weights[number - 1] = !canFinish ? number : number >= view.RunsNeeded ? 1 : 0;
            }

            return WeightedPick.Choose(weights, random);
        }
    }
}
