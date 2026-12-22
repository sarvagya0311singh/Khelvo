using System;

namespace Khelvo.Games.TowerStack
{
    /// <summary>An unfinished tower, in the form that is written to the save file.</summary>
    [Serializable]
    public sealed class TowerState
    {
        /// <summary>
        /// How far each slab landed from the one below, oldest first, and 0 for a perfect drop.
        /// The whole tower, the score and the streaks are worked out again from these.
        /// </summary>
        public double[] offsets;

        /// <summary>How many slabs were placed when the player continued after a miss, or -1.</summary>
        public int continuedAt = -1;

        /// <summary>The best score when this game began.</summary>
        public int bestScoreBefore;
        public float playSeconds;
    }
}
