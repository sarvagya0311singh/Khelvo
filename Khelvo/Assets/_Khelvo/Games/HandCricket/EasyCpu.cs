using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>Has a favourite number for the match and often repeats itself. A player can notice both.</summary>
    public sealed class EasyCpu : ICpuBrain
    {
        private const int FavouritePercent = 40;
        private const int RepeatPercent = 20;

        private readonly int favourite;

        public EasyCpu(int favourite) => this.favourite = favourite;

        public int Choose(CpuView view, IRandomSource random)
        {
            int roll = random.Next(100);
            if (roll < FavouritePercent)
            {
                return favourite;
            }

            if (roll < FavouritePercent + RepeatPercent && view.CompletedBalls.Count > 0)
            {
                return view.CompletedBalls[view.CompletedBalls.Count - 1].CpuPick;
            }

            return WeightedPick.Any(random);
        }
    }
}
