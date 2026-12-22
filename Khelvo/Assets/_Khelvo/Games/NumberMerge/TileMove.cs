namespace Khelvo.Games.NumberMerge
{
    /// <summary>One tile's journey during a move. Used to animate it.</summary>
    public readonly struct TileMove
    {
        public TileMove(int from, int to, bool mergesIntoOther)
        {
            From = from;
            To = to;
            MergesIntoOther = mergesIntoOther;
        }

        public int From { get; }
        public int To { get; }

        /// <summary>True if this tile joins the tile that is already going to <see cref="To"/>.</summary>
        public bool MergesIntoOther { get; }
    }
}
