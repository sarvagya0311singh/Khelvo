using System;
using System.Collections.Generic;
using Khelvo.Core;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>
    /// The rules of Number Merge. Plain C# with no Unity code.
    /// Cells are numbered 0 to 15, left to right, starting from the top row. 0 means empty.
    /// </summary>
    public sealed class NumberMergeRules
    {
        public const int Size = 4;
        public const int CellCount = Size * Size;
        public const int WinningValue = 2048;

        private const int StartingTiles = 2;
        private const int HighestPossibleValue = 131072;

        private readonly int[] cells = new int[CellCount];
        private readonly IRandomSource random;

        /// <summary>Starts a new game.</summary>
        public NumberMergeRules(IRandomSource random)
        {
            this.random = random ?? throw new ArgumentNullException(nameof(random));

            for (int i = 0; i < StartingTiles; i++)
            {
                AddRandomTile();
            }
        }

        /// <summary>Continues a saved game.</summary>
        public NumberMergeRules(IRandomSource random, NumberMergeState state)
        {
            this.random = random ?? throw new ArgumentNullException(nameof(random));

            if (!IsValid(state))
            {
                throw new ArgumentException("The saved board is not valid.", nameof(state));
            }

            Array.Copy(state.cells, cells, CellCount);
            Score = state.score;
            WinAnswered = state.winAnswered;
        }

        public int Score { get; private set; }

        /// <summary>True once the player has replied to the win message, so it is shown only once.</summary>
        public bool WinAnswered { get; private set; }

        /// <summary>Tiles never shrink, so a tile of 2048 or more means the player has won.</summary>
        public bool HasWon
        {
            get
            {
                foreach (int value in cells)
                {
                    if (value >= WinningValue)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        public bool ShouldShowWin => HasWon && !WinAnswered;

        public bool IsGameOver
        {
            get
            {
                for (int cell = 0; cell < CellCount; cell++)
                {
                    int value = cells[cell];
                    bool matchesRight = cell % Size < Size - 1 && cells[cell + 1] == value;
                    bool matchesBelow = cell + Size < CellCount && cells[cell + Size] == value;

                    if (value == 0 || matchesRight || matchesBelow)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public int GetValue(int cell) => cells[cell];

        public void AnswerWin() => WinAnswered = true;

        public MoveResult Move(MoveDirection direction)
        {
            var tileMoves = new List<TileMove>(CellCount);
            int gained = 0;
            bool moved = false;

            for (int line = 0; line < Size; line++)
            {
                gained += SlideLine(direction, line, tileMoves, ref moved);
            }

            if (!moved)
            {
                return MoveResult.NothingMoved;
            }

            Score += gained;
            return new MoveResult(true, tileMoves, gained, AddRandomTile());
        }

        public NumberMergeState ToState(float playSeconds) => new NumberMergeState
        {
            cells = (int[])cells.Clone(),
            score = Score,
            winAnswered = WinAnswered,
            playSeconds = playSeconds
        };

        /// <summary>Checks a loaded save, so a damaged one is never played.</summary>
        public static bool IsValid(NumberMergeState state)
        {
            if (state?.cells == null || state.cells.Length != CellCount || state.score < 0
                || !(state.playSeconds >= 0f) || float.IsInfinity(state.playSeconds))
            {
                return false;
            }

            int tiles = 0;
            foreach (int value in state.cells)
            {
                bool isPowerOfTwo = (value & (value - 1)) == 0;
                if (value < 0 || value == 1 || value > HighestPossibleValue || !isPowerOfTwo)
                {
                    return false;
                }

                tiles += value > 0 ? 1 : 0;
            }

            return tiles >= StartingTiles;
        }

        // Works from the edge the tiles slide towards, so the pair nearest that edge merges first.
        private int SlideLine(MoveDirection direction, int line, List<TileMove> tileMoves, ref bool moved)
        {
            int gained = 0;
            int filled = 0;
            bool lastCanMerge = false;

            for (int step = 0; step < Size; step++)
            {
                int from = CellAt(direction, line, step);
                int value = cells[from];
                if (value == 0)
                {
                    continue;
                }

                cells[from] = 0;
                int lastCell = filled > 0 ? CellAt(direction, line, filled - 1) : -1;

                if (lastCanMerge && cells[lastCell] == value)
                {
                    cells[lastCell] = value * 2;
                    gained += value * 2;
                    lastCanMerge = false;
                    moved = true;
                    tileMoves.Add(new TileMove(from, lastCell, true));
                    continue;
                }

                int to = CellAt(direction, line, filled);
                cells[to] = value;
                filled++;
                lastCanMerge = true;
                moved |= from != to;
                tileMoves.Add(new TileMove(from, to, false));
            }

            return gained;
        }

        private static int CellAt(MoveDirection direction, int line, int stepsFromEdge)
        {
            int fromFarEdge = Size - 1 - stepsFromEdge;
            switch (direction)
            {
                case MoveDirection.Up: return stepsFromEdge * Size + line;
                case MoveDirection.Down: return fromFarEdge * Size + line;
                case MoveDirection.Left: return line * Size + stepsFromEdge;
                case MoveDirection.Right: return line * Size + fromFarEdge;
                default: throw new ArgumentOutOfRangeException(nameof(direction));
            }
        }

        // First random number picks the empty cell. Second picks the value: 1 in 10 is a 4.
        private int AddRandomTile()
        {
            var emptyCells = new List<int>(CellCount);
            for (int cell = 0; cell < CellCount; cell++)
            {
                if (cells[cell] == 0)
                {
                    emptyCells.Add(cell);
                }
            }

            int chosen = emptyCells[random.Next(emptyCells.Count)];
            cells[chosen] = random.Next(10) == 0 ? 4 : 2;
            return chosen;
        }
    }
}
