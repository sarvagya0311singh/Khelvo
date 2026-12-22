using System;

namespace Khelvo.Games.HandCricket
{
    /// <summary>An unfinished match, in the form that is written to the save file.</summary>
    [Serializable]
    public sealed class MatchState
    {
        public int format;
        public int difficulty;
        public int firstBatter;
        public int cpuFavourite;
        public int lockedCpuPick;
        public float playSeconds;
        public int[] playerPicks;
        public int[] cpuPicks;
    }
}
