using System;
using System.Collections.Generic;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>Everything that happened in one move.</summary>
    public sealed class MoveResult
    {
        public static readonly MoveResult NothingMoved =
            new MoveResult(false, Array.Empty<TileMove>(), 0, -1);

        public MoveResult(bool moved, IReadOnlyList<TileMove> tileMoves, int scoreGained, int newTileCell)
        {
            Moved = moved;
            TileMoves = tileMoves;
            ScoreGained = scoreGained;
            NewTileCell = newTileCell;
        }

        public bool Moved { get; }
        public IReadOnlyList<TileMove> TileMoves { get; }
        public int ScoreGained { get; }

        /// <summary>The cell where the new tile appeared, or -1.</summary>
        public int NewTileCell { get; }
    }
}
