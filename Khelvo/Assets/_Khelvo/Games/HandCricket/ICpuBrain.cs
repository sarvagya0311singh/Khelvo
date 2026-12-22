using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    public interface ICpuBrain
    {
        /// <summary>Picks a number from 1 to 6 for the next ball.</summary>
        int Choose(CpuView view, IRandomSource random);
    }
}
