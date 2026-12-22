using System;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>Finds the line a finger is pointing at. One unit is the gap between two dots.</summary>
    public static class LinePicker
    {
        public const int None = -1;

        /// <summary>How far from a line a finger may be. Half a gap reaches the middle of a box.</summary>
        public const float Reach = 0.6f;

        /// <param name="x">Distance from the left dots.</param>
        /// <param name="y">Distance down from the top dots.</param>
        /// <returns>The nearest undrawn line, or None if there is none within reach.</returns>
        public static int Nearest(BoardShape shape, ulong drawn, float x, float y)
        {
            int nearest = None;
            float shortest = Reach * Reach;
            for (int line = 0; line < shape.LineCount; line++)
            {
                if ((drawn >> line & 1) != 0)
                {
                    continue;
                }

                (int row, int column) = shape.StartDot(line);
                float along = shape.IsHorizontal(line) ? x - column : y - row;
                float aside = shape.IsHorizontal(line) ? y - row : x - column;
                float beyond = Math.Max(0f, Math.Max(-along, along - 1f));
                float distance = aside * aside + beyond * beyond;
                if (distance <= shortest)
                {
                    shortest = distance;
                    nearest = line;
                }
            }

            return nearest;
        }
    }
}
