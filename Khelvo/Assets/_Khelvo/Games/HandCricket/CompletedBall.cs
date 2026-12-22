namespace Khelvo.Games.HandCricket
{
    /// <summary>One ball that has already been played.</summary>
    public readonly struct CompletedBall
    {
        public CompletedBall(Side batter, int playerPick, int cpuPick)
        {
            Batter = batter;
            PlayerPick = playerPick;
            CpuPick = cpuPick;
        }

        public Side Batter { get; }
        public int PlayerPick { get; }
        public int CpuPick { get; }

        public bool IsWicket => PlayerPick == CpuPick;
        public int Runs => IsWicket ? 0 : Batter == Side.Player ? PlayerPick : CpuPick;
    }
}
