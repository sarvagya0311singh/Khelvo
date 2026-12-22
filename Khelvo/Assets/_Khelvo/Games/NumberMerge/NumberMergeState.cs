using System;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>An unfinished game, in the form that is written to the save file.</summary>
    [Serializable]
    public sealed class NumberMergeState
    {
        public int[] cells;
        public int score;
        public bool winAnswered;
        public float playSeconds;
    }
}
