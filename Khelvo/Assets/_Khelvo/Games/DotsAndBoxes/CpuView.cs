namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>
    /// The only thing the CPU sees: the board and the lines already drawn. It never sees the line the
    /// player is previewing. It is a copy, so the CPU can think in the background.
    /// </summary>
    public readonly struct CpuView
    {
        public CpuView(BoardShape shape, ulong drawn)
        {
            Shape = shape;
            Drawn = drawn;
        }

        public BoardShape Shape { get; }
        public ulong Drawn { get; }
    }
}
