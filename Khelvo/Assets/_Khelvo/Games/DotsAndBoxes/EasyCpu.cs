using System.Collections.Generic;
using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>Often plays at random, sometimes misses a free box and sometimes gives boxes away.</summary>
    public sealed class EasyCpu : ICpuBrain
    {
        private const int RandomPercent = 25;
        private const int MissBoxPercent = 15;
        private const int CarelessPercent = 25;

        public int Choose(CpuView view, IRandomSource random)
        {
            List<int> all = LineLists.All(view);
            if (Happens(RandomPercent, random))
            {
                return LineLists.Pick(all, random);
            }

            List<int> completing = LineLists.Completing(view);
            if (completing.Count > 0 && !Happens(MissBoxPercent, random))
            {
                return LineLists.Pick(completing, random);
            }

            List<int> safe = LineLists.Safe(view);
            return safe.Count > 0 && !Happens(CarelessPercent, random)
                ? LineLists.Pick(safe, random)
                : LineLists.Pick(all, random);
        }

        private static bool Happens(int percent, IRandomSource random) => random.Next(100) < percent;
    }
}
