using System.Collections.Generic;
using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>Sorts the undrawn lines into simple groups for the CPU.</summary>
    internal static class LineLists
    {
        public static List<int> All(CpuView view)
        {
            var lines = new List<int>();
            for (int line = 0; line < view.Shape.LineCount; line++)
            {
                if ((view.Drawn >> line & 1) == 0)
                {
                    lines.Add(line);
                }
            }

            return lines;
        }

        public static List<int> Completing(CpuView view) =>
            All(view).FindAll(line => view.Shape.BoxesCompletedBy(view.Drawn, line) > 0);

        public static List<int> Safe(CpuView view) =>
            All(view).FindAll(line => view.Shape.IsSafe(view.Drawn, line));

        /// <summary>The lines that let the opponent take the fewest boxes straight away.</summary>
        public static List<int> SmallestGiveaways(CpuView view)
        {
            var best = new List<int>();
            int fewest = int.MaxValue;
            foreach (int line in All(view))
            {
                int given = FreeBoxes(view.Shape, view.Drawn | 1UL << line);
                if (given < fewest)
                {
                    fewest = given;
                    best.Clear();
                }

                if (given == fewest)
                {
                    best.Add(line);
                }
            }

            return best;
        }

        public static int Pick(List<int> lines, IRandomSource random) => lines[random.Next(lines.Count)];

        /// <summary>How many boxes can be claimed in one turn by always taking the next free box.</summary>
        private static int FreeBoxes(BoardShape shape, ulong drawn)
        {
            int total = 0;
            bool found = true;
            while (found)
            {
                found = false;
                for (int box = 0; box < shape.BoxCount; box++)
                {
                    if (shape.MissingSides(drawn, box) != 1)
                    {
                        continue;
                    }

                    for (int side = 0; side < 4; side++)
                    {
                        int line = shape.LineOf(box, side);
                        if ((drawn >> line & 1) == 0)
                        {
                            total += shape.BoxesCompletedBy(drawn, line);
                            drawn |= 1UL << line;
                        }
                    }

                    found = true;
                }
            }

            return total;
        }
    }
}
