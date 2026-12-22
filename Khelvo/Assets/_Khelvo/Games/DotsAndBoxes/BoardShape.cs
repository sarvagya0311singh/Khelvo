using System;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>
    /// Numbers every line and box of a board and knows which lines surround which box. Row 0 is the top.
    /// Horizontal lines come first, then vertical ones. All drawn lines fit in one ulong, one bit per line.
    /// </summary>
    public sealed class BoardShape
    {
        public const int Outside = -1;

        private readonly int[] firstBox;
        private readonly int[] secondBox;
        private readonly int[] boxLines;

        public BoardShape(int boxesPerSide)
        {
            if (boxesPerSide < 1 || boxesPerSide > 5)
            {
                throw new ArgumentOutOfRangeException(nameof(boxesPerSide));
            }

            BoxesPerSide = boxesPerSide;
            BoxCount = boxesPerSide * boxesPerSide;
            LineCount = 2 * boxesPerSide * (boxesPerSide + 1);
            AllLines = (1UL << LineCount) - 1;
            firstBox = new int[LineCount];
            secondBox = new int[LineCount];
            boxLines = new int[BoxCount * 4];
            Array.Fill(firstBox, Outside);
            Array.Fill(secondBox, Outside);

            for (int box = 0; box < BoxCount; box++)
            {
                int row = box / boxesPerSide;
                int column = box % boxesPerSide;
                Connect(box, 0, HorizontalLine(row, column));
                Connect(box, 1, HorizontalLine(row + 1, column));
                Connect(box, 2, VerticalLine(row, column));
                Connect(box, 3, VerticalLine(row, column + 1));
            }
        }

        public int BoxesPerSide { get; }
        public int BoxCount { get; }
        public int LineCount { get; }

        /// <summary>The value when every line is drawn.</summary>
        public ulong AllLines { get; }

        private int HorizontalCount => BoxesPerSide * (BoxesPerSide + 1);

        /// <summary>The line from dot (row, column) to the dot on its right.</summary>
        public int HorizontalLine(int row, int column) => row * BoxesPerSide + column;

        /// <summary>The line from dot (row, column) to the dot below it.</summary>
        public int VerticalLine(int row, int column) => HorizontalCount + row * (BoxesPerSide + 1) + column;

        public bool IsHorizontal(int line) => line < HorizontalCount;

        /// <summary>The upper or left dot of a line.</summary>
        public (int row, int column) StartDot(int line)
        {
            int perRow = IsHorizontal(line) ? BoxesPerSide : BoxesPerSide + 1;
            int index = IsHorizontal(line) ? line : line - HorizontalCount;
            return (index / perRow, index % perRow);
        }

        /// <summary>One of the four lines around a box. The side is 0 to 3.</summary>
        public int LineOf(int box, int side) => boxLines[box * 4 + side];

        /// <summary>A box beside the line. Every line has at least this one.</summary>
        public int FirstBox(int line) => firstBox[line];

        /// <summary>The other box beside the line, or Outside for a line on the edge.</summary>
        public int SecondBox(int line) => secondBox[line];

        /// <summary>The box on the other side of the line, or Outside.</summary>
        public int Across(int line, int box) => firstBox[line] == box ? secondBox[line] : firstBox[line];

        /// <summary>How many of the box's four sides are still missing.</summary>
        public int MissingSides(ulong drawn, int box)
        {
            int start = box * 4;
            return 4 - (int)((drawn >> boxLines[start] & 1) + (drawn >> boxLines[start + 1] & 1)
                + (drawn >> boxLines[start + 2] & 1) + (drawn >> boxLines[start + 3] & 1));
        }

        /// <summary>How many boxes this undrawn line would complete: 0, 1 or 2.</summary>
        public int BoxesCompletedBy(ulong drawn, int line)
        {
            int count = MissingSides(drawn, firstBox[line]) == 1 ? 1 : 0;
            int second = secondBox[line];
            return second != Outside && MissingSides(drawn, second) == 1 ? count + 1 : count;
        }

        /// <summary>True if drawing the line does not give the opponent a box or claim one.</summary>
        public bool IsSafe(ulong drawn, int line)
        {
            int second = secondBox[line];
            return MissingSides(drawn, firstBox[line]) > 2
                && (second == Outside || MissingSides(drawn, second) > 2);
        }

        private void Connect(int box, int side, int line)
        {
            boxLines[box * 4 + side] = line;
            if (firstBox[line] == Outside)
            {
                firstBox[line] = box;
            }
            else
            {
                secondBox[line] = box;
            }
        }
    }
}
