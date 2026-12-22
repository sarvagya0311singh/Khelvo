using System;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>
    /// Finds the shapes that matter in Dots and Boxes.
    /// A chain is a row of boxes that each miss two sides, so opening one gives them all away.
    /// A loop is a chain that joins up with itself.
    /// It reuses its lists, so read a result before asking for the next one.
    /// </summary>
    internal sealed class BoardReader
    {
        private readonly BoardShape shape;
        private readonly bool[] visited;

        // Runs of boxes that can be claimed right now.
        private readonly int[] runBoxes;
        private readonly bool[] runIsClosed;
        private readonly int[][] runLines;
        private int runCount;

        private readonly int[] chainLengths;
        private readonly int[] chainFirstEnds;
        private readonly int[] chainSecondEnds;
        private readonly int[] loopLengths;
        private readonly int[] openings;
        private readonly int[] openingLengths;
        private readonly int[,] values;
        private int chainCount;
        private int loopCount;
        private int openingCount;

        public BoardReader(BoardShape shape)
        {
            this.shape = shape;
            int boxes = shape.BoxCount;
            visited = new bool[boxes];
            runBoxes = new int[boxes];
            runIsClosed = new bool[boxes];
            runLines = new int[boxes][];
            for (int i = 0; i < boxes; i++)
            {
                runLines[i] = new int[boxes + 1];
            }

            chainLengths = new int[boxes];
            chainFirstEnds = new int[boxes];
            chainSecondEnds = new int[boxes];
            loopLengths = new int[boxes];
            openings = new int[boxes];
            openingLengths = new int[boxes];
            values = new int[boxes + 2, boxes + 2];
        }

        /// <summary>
        /// The choice at the end of a run: claim the last boxes, or leave them (2 in a chain, 4 in a loop)
        /// so that the opponent must take them and then move first somewhere else.
        /// </summary>
        public struct LastBoxes
        {
            public int Boxes;
            public ulong TakeLines;
            public int TakeLine;
            public int LeaveLine;
        }

        /// <summary>A free box that is always right to take now, or -1.</summary>
        public int CertainCapture(ulong drawn)
        {
            FindRuns(drawn);
            int kept = KeptRun();
            for (int run = 0; run < runCount; run++)
            {
                if (run != kept || runBoxes[run] > BoxesToLeave(run))
                {
                    return runLines[run][0];
                }
            }

            return -1;
        }

        /// <summary>
        /// Takes every box that is certainly right to take. Returns true if a choice about the last
        /// boxes is left, and false if nothing more can be claimed.
        /// </summary>
        public bool TakeCertain(ref ulong drawn, ref int taken, out LastBoxes choice)
        {
            choice = default;
            while (true)
            {
                FindRuns(drawn);
                if (runCount == 0)
                {
                    return false;
                }

                int kept = KeptRun();
                if (runCount == 1 && kept == 0)
                {
                    int extra = runBoxes[0] - BoxesToLeave(0);
                    if (extra == 0)
                    {
                        choice = Choice();
                        return true;
                    }

                    for (int i = 0; i < extra; i++)
                    {
                        drawn |= 1UL << runLines[0][i];
                    }

                    taken += extra;
                    continue;
                }

                for (int run = 0; run < runCount; run++)
                {
                    if (run == kept)
                    {
                        continue;
                    }

                    for (int i = 0; i < LineCountOf(run); i++)
                    {
                        drawn |= 1UL << runLines[run][i];
                    }

                    taken += runBoxes[run];
                }
            }
        }

        /// <summary>
        /// Lists one opening line for each chain and loop, smallest first. Returns true if the board is
        /// only simple chains and loops, so <see cref="ChainValue"/> is exact.
        /// </summary>
        public bool FindChains(ulong drawn)
        {
            chainCount = loopCount = openingCount = 0;
            Array.Clear(visited, 0, visited.Length);
            bool isSimple = true;
            for (int box = 0; box < shape.BoxCount; box++)
            {
                int missing = shape.MissingSides(drawn, box);
                isSimple &= missing < 3;
                if (missing == 2 && !visited[box])
                {
                    AddChain(drawn, box);
                }
            }

            return isSimple;
        }

        public int OpeningCount => openingCount;

        public int Opening(int index) => openings[index];

        /// <summary>
        /// How many more boxes than the opponent the side to move will get, if both play the chains well
        /// and that side must open one. Usually negative. Call <see cref="FindChains"/> first.
        /// </summary>
        public int ChainValue()
        {
            Array.Sort(chainLengths, 0, chainCount);
            Array.Sort(loopLengths, 0, loopCount);
            for (int chain = chainCount; chain >= 0; chain--)
            {
                for (int loop = loopCount; loop >= 0; loop--)
                {
                    int best = chain == chainCount && loop == loopCount ? 0 : int.MinValue;
                    if (chain < chainCount)
                    {
                        int length = chainLengths[chain];
                        best = Math.Max(best, -Reply(length, length < 3 ? 0 : 2, values[chain + 1, loop]));
                    }

                    if (loop < loopCount)
                    {
                        best = Math.Max(best, -Reply(loopLengths[loop], 4, values[chain, loop + 1]));
                    }

                    values[chain, loop] = best;
                }
            }

            return values[0, 0];
        }

        /// <summary>
        /// Joins chains that meet in a box with three or four missing sides, because taking the shortest
        /// one joins the others. This is a good guess, not exact. Call <see cref="FindChains"/> first.
        /// </summary>
        public void JoinChainsAtCorners(ulong drawn)
        {
            for (int box = 0; box < shape.BoxCount; box++)
            {
                if (shape.MissingSides(drawn, box) < 3)
                {
                    continue;
                }

                int longest = -1;
                int second = -1;
                for (int chain = 0; chain < chainCount; chain++)
                {
                    if (chainFirstEnds[chain] != box && chainSecondEnds[chain] != box)
                    {
                        continue;
                    }

                    if (longest < 0 || chainLengths[chain] > chainLengths[longest])
                    {
                        second = longest;
                        longest = chain;
                    }
                    else if (second < 0 || chainLengths[chain] > chainLengths[second])
                    {
                        second = chain;
                    }
                }

                if (longest < 0)
                {
                    continue;
                }

                if (chainFirstEnds[longest] == chainSecondEnds[longest])
                {
                    loopLengths[loopCount++] = chainLengths[longest] + 1;
                    RemoveChain(longest);
                }
                else if (second < 0)
                {
                    chainLengths[longest]++;
                }
                else
                {
                    chainLengths[longest] += chainLengths[second] + 1;
                    chainFirstEnds[longest] = FarEnd(longest, box);
                    chainSecondEnds[longest] = FarEnd(second, box);
                    RemoveChain(second);
                }
            }
        }

        // The reply to an opened chain: take it all and then move, or leave some and make the opponent move.
        private static int Reply(int length, int leave, int rest)
        {
            int takeAll = length + rest;
            return leave == 0 ? takeAll : Math.Max(takeAll, length - 2 * leave - rest);
        }

        private int FarEnd(int chain, int box) =>
            chainFirstEnds[chain] == box ? chainSecondEnds[chain] : chainFirstEnds[chain];

        private void RemoveChain(int chain)
        {
            chainCount--;
            chainLengths[chain] = chainLengths[chainCount];
            chainFirstEnds[chain] = chainFirstEnds[chainCount];
            chainSecondEnds[chain] = chainSecondEnds[chainCount];
        }

        private void AddChain(ulong drawn, int start)
        {
            visited[start] = true;
            int firstLine = MissingLine(drawn, start, -1);
            int secondLine = MissingLine(drawn, start, firstLine);
            int length = 1;
            int inside = -1;
            int firstEnd = Walk(drawn, start, firstLine, ref length, ref inside);
            bool isLoop = firstEnd == start;
            int secondEnd = isLoop ? start : Walk(drawn, start, secondLine, ref length, ref inside);

            // Opening a pair in its middle leaves the opponent no choice but to take both.
            int opening = length == 2 ? inside : firstLine;
            int place = openingCount++;
            while (place > 0 && openingLengths[place - 1] > length)
            {
                openingLengths[place] = openingLengths[place - 1];
                openings[place] = openings[place - 1];
                place--;
            }

            openingLengths[place] = length;
            openings[place] = opening;

            if (isLoop)
            {
                loopLengths[loopCount++] = length;
                return;
            }

            chainLengths[chainCount] = length;

            // Different edges of the board must not look like the same end.
            chainFirstEnds[chainCount] = firstEnd == BoardShape.Outside ? -1 : firstEnd;
            chainSecondEnds[chainCount] = secondEnd == BoardShape.Outside ? -2 : secondEnd;
            chainCount++;
        }

        // Follows the chain and returns the box where it stops: outside, a corner box, or the start.
        private int Walk(ulong drawn, int start, int line, ref int length, ref int inside)
        {
            int box = start;
            while (true)
            {
                int next = shape.Across(line, box);
                if (next == BoardShape.Outside || next == start || shape.MissingSides(drawn, next) != 2)
                {
                    return next;
                }

                visited[next] = true;
                length++;
                inside = line;
                line = MissingLine(drawn, next, line);
                box = next;
            }
        }

        private int MissingLine(ulong drawn, int box, int except)
        {
            for (int side = 0; side < 4; side++)
            {
                int line = shape.LineOf(box, side);
                if (line != except && (drawn >> line & 1) == 0)
                {
                    return line;
                }
            }

            return -1;
        }

        private void FindRuns(ulong drawn)
        {
            runCount = 0;
            Array.Clear(visited, 0, visited.Length);
            for (int box = 0; box < shape.BoxCount; box++)
            {
                if (!visited[box] && shape.MissingSides(drawn, box) == 1)
                {
                    AddRun(drawn, box);
                }
            }
        }

        private void AddRun(ulong drawn, int box)
        {
            int[] lines = runLines[runCount];
            int count = 0;
            int line = -1;
            bool isClosed = false;
            while (true)
            {
                visited[box] = true;
                line = MissingLine(drawn, box, line);
                if (line < 0)
                {
                    // Reached another box that misses only one side, so the run is open at both ends.
                    isClosed = true;
                    count++;
                    break;
                }

                lines[count++] = line;
                int next = shape.Across(line, box);
                if (next == BoardShape.Outside || shape.MissingSides(drawn, next) > 2)
                {
                    break;
                }

                box = next;
            }

            runBoxes[runCount] = count;
            runIsClosed[runCount] = isClosed;
            runCount++;
        }

        private int LineCountOf(int run) => runIsClosed[run] ? runBoxes[run] - 1 : runBoxes[run];

        private int BoxesToLeave(int run) => runIsClosed[run] ? 4 : 2;

        // The run to keep for last. Leaving 2 boxes is cheaper than leaving 4.
        private int KeptRun()
        {
            int kept = -1;
            for (int run = 0; run < runCount; run++)
            {
                bool canLeave = runBoxes[run] >= BoxesToLeave(run);
                if (canLeave && (kept < 0 || runIsClosed[kept] && !runIsClosed[run]))
                {
                    kept = run;
                }
            }

            return kept;
        }

        private LastBoxes Choice()
        {
            var choice = new LastBoxes
            {
                Boxes = runBoxes[0],
                TakeLine = runLines[0][0],

                // In a chain, the far line. In a loop, the middle line, which leaves two pairs.
                LeaveLine = runLines[0][1]
            };
            for (int i = 0; i < LineCountOf(0); i++)
            {
                choice.TakeLines |= 1UL << runLines[0][i];
            }

            return choice;
        }
    }
}
