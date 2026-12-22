using System;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>An unfinished match, in the form that is written to the save file.</summary>
    [Serializable]
    public sealed class DotsState
    {
        public int size;
        public int difficulty;
        public int firstTurn;

        /// <summary>Every drawn line, oldest first. Scores and turns are worked out from these.</summary>
        public int[] lines;

        /// <summary>The line the CPU has already chosen but not drawn, or -1.</summary>
        public int cpuLine = -1;
        public float playSeconds;
    }
}
