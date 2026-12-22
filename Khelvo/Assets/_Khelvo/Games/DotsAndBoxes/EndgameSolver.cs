using System;
using System.Diagnostics;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>
    /// Searches the rest of the match for the exact result. It remembers positions it has already solved,
    /// and gives up when it reaches its limit.
    /// </summary>
    internal sealed class EndgameSolver
    {
        private const int MemorySize = 1 << 17;
        private const int StepsBetweenTimeChecks = 128;
        private const int Infinity = 1000;

        private const byte Exact = 1;
        private const byte AtLeast = 2;
        private const byte AtMost = 3;

        private readonly BoardShape shape;
        private readonly BoardReader reader;
        private readonly int[][] moves;

        private readonly ulong[] keys = new ulong[MemorySize];
        private readonly sbyte[] results = new sbyte[MemorySize];
        private readonly byte[] kinds = new byte[MemorySize];

        private long startTime;
        private double secondsAllowed;
        private int stepsLeft;
        private bool gaveUp;

        public EndgameSolver(BoardShape shape, BoardReader reader)
        {
            this.shape = shape;
            this.reader = reader;
            moves = new int[shape.LineCount + 1][];
            for (int i = 0; i < moves.Length; i++)
            {
                moves[i] = new int[shape.LineCount];
            }
        }

        public void Begin(long start, double seconds, int steps)
        {
            startTime = start;
            secondsAllowed = seconds;
            stepsLeft = steps;
            gaveUp = false;
        }

        /// <summary>
        /// Finds how many more boxes than the opponent the side to move will get by drawing this line.
        /// If the answer is below <paramref name="atLeast"/>, only that fact is certain.
        /// Returns false if it ran out of time.
        /// </summary>
        public bool TryValue(ulong drawn, int line, int atLeast, out int value)
        {
            int claimed = shape.BoxesCompletedBy(drawn, line);
            ulong next = drawn | 1UL << line;
            int alpha = atLeast - 1;
            value = claimed > 0
                ? claimed + Search(next, alpha - claimed, Infinity, 0)
                : -Search(next, -Infinity, -alpha, 0);
            return !gaveUp;
        }

        private int Search(ulong drawn, int alpha, int beta, int depth)
        {
            if (gaveUp || IsOutOfTime())
            {
                return 0;
            }

            int taken = 0;
            bool hasChoice = reader.TakeCertain(ref drawn, ref taken, out BoardReader.LastBoxes choice);
            if (hasChoice)
            {
                int gain = taken + choice.Boxes;
                int best = gain + Search(drawn | choice.TakeLines, alpha - gain, beta - gain, depth + 1);
                if (best < beta)
                {
                    int limit = Math.Max(alpha, best);
                    best = Math.Max(best,
                        taken - Search(drawn | 1UL << choice.LeaveLine, taken - beta, taken - limit, depth + 1));
                }

                return best;
            }

            return drawn == shape.AllLines
                ? taken
                : taken + SearchQuiet(drawn, alpha - taken, beta - taken, depth);
        }

        // No box can be claimed here.
        private int SearchQuiet(ulong drawn, int alpha, int beta, int depth)
        {
            int slot = (int)((drawn * 0x9E3779B97F4A7C15UL) >> 47);
            ulong key = ~drawn;
            if (keys[slot] == key)
            {
                int known = results[slot];
                byte kind = kinds[slot];
                if (kind == Exact || kind == AtLeast && known >= beta || kind == AtMost && known <= alpha)
                {
                    return known;
                }
            }

            int[] list = moves[depth];
            int count = 0;
            for (int line = 0; line < shape.LineCount; line++)
            {
                if ((drawn >> line & 1) == 0 && shape.IsSafe(drawn, line))
                {
                    list[count++] = line;
                }
            }

            bool isSimple = reader.FindChains(drawn);
            if (isSimple)
            {
                return reader.ChainValue();
            }

            for (int i = 0; i < reader.OpeningCount; i++)
            {
                list[count++] = reader.Opening(i);
            }

            int best = -Infinity;
            int floor = alpha;
            for (int i = 0; i < count && best < beta; i++)
            {
                best = Math.Max(best, -Search(drawn | 1UL << list[i], -beta, -floor, depth + 1));
                floor = Math.Max(floor, best);
            }

            if (!gaveUp)
            {
                keys[slot] = key;
                results[slot] = (sbyte)best;
                kinds[slot] = best >= beta ? AtLeast : best <= alpha ? AtMost : Exact;
            }

            return best;
        }

        private bool IsOutOfTime()
        {
            stepsLeft--;
            gaveUp = stepsLeft <= 0 || stepsLeft % StepsBetweenTimeChecks == 0
                && ThinkingLimit.SecondsSince(startTime) > secondsAllowed;
            return gaveUp;
        }
    }
}
