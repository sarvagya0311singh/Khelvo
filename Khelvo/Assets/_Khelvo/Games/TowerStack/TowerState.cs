using System;

namespace Khelvo.Games.TowerStack
{
    /// <summary>An unfinished game, in the form that is written to the save file.</summary>
    [Serializable]
    public sealed class TowerState
    {
        public int height;
        public int perfectStreak;
        public int bestPerfectStreak;
        public bool hasContinued;

        /// <summary>The best height when this game began, so "New best!" is right after reopening.</summary>
        public int bestHeightBefore;
        public float playSeconds;

        /// <summary>The newest blocks only, so the save stays small however tall the tower is.</summary>
        public double[] centers;
        public double[] widths;
    }
}
