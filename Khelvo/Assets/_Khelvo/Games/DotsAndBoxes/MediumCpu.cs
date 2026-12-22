using System.Collections.Generic;
using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>Takes every free box, then plays safe, then gives away as little as possible.</summary>
    public sealed class MediumCpu : ICpuBrain
    {
        public int Choose(CpuView view, IRandomSource random)
        {
            List<int> choices = LineLists.Completing(view);
            if (choices.Count == 0)
            {
                choices = LineLists.Safe(view);
            }

            if (choices.Count == 0)
            {
                choices = LineLists.SmallestGiveaways(view);
            }

            return LineLists.Pick(choices, random);
        }
    }
}
