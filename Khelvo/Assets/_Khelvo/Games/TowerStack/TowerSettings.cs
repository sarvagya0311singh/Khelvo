using System;

namespace Khelvo.Games.TowerStack
{
    /// <summary>The numbers that decide how hard the game is. Lengths are in units, not pixels.</summary>
    [Serializable]
    public sealed class TowerSettings
    {
        public double areaWidth = 10;
        public double startWidth = 5;

        public double startSpeed = 3;
        public double speedPerBlock = 0.03;
        public double maxSpeed = 9;

        public double perfectTolerance = 0.18;
        public double regrowWidth = 0.25;
        public int perfectsToRegrow = 3;
    }
}
