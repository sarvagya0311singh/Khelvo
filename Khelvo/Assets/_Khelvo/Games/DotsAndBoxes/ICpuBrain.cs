using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    public interface ICpuBrain
    {
        /// <summary>Picks an undrawn line. The board must have at least one left.</summary>
        int Choose(CpuView view, IRandomSource random);
    }
}
