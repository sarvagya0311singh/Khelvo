using System;

namespace Khelvo.Games.TowerStack
{
    /// <summary>The numbers of the rules, from docs/sky-stack/spec.md. Lengths are in units, not pixels.</summary>
    [Serializable]
    public sealed class TowerSettings
    {
        /// <summary>Width and depth of the first slab, and the largest a slab can ever be.</summary>
        public double startSize = 3;

        /// <summary>How far a slab slides to either side of the tower.</summary>
        public double range = 4.8;

        public double startSpeed = 3.4;
        public double speedPerLevel = 0.055;
        public int lastFasterLevel = 70;

        public double perfectTolerance = 0.12;
        public int perfectsToGrow = 3;
        public double growth = 0.16;
        public int maxPerfectBonus = 5;
    }
}
