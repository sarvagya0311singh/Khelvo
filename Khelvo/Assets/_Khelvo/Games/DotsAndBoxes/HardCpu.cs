using System;
using System.Collections.Generic;
using System.Diagnostics;
using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>
    /// Understands chains and loops. Late in a match it searches for the best line. Earlier, it plays many
    /// quick practice games from each safe line to see which one makes the opponent open the first long chain.
    /// It always has a sensible line ready when its time runs out.
    /// </summary>
    public sealed class HardCpu : ICpuBrain
    {
        // Searching the whole rest of the match is only worth trying from here on.
        private const int LinesToSearch = 30;
        private const double SearchTimePart = 0.6;
        private const double Curiosity = 3;
        private const int GamesBetweenTimeChecks = 16;

        private readonly ThinkingLimit limit;
        private BoardShape shape;
        private BoardReader reader;
        private EndgameSolver solver;
        private int[] order;
        private uint fastRandom;

        public HardCpu() : this(ThinkingLimit.Normal)
        {
        }

        public HardCpu(ThinkingLimit limit) => this.limit = limit;

        public int Choose(CpuView view, IRandomSource random)
        {
            long start = Stopwatch.GetTimestamp();
            Prepare(view.Shape);
            int certain = reader.CertainCapture(view.Drawn);
            if (certain >= 0)
            {
                return certain;
            }

            fastRandom = (uint)random.Next(int.MaxValue) | 1;
            List<int> safe = LineLists.Safe(view);
            List<int> choices = MainChoices(view, safe);
            Shuffle(choices, random);
            int undrawn = LineLists.All(view).Count;
            if (undrawn <= LinesToSearch && TrySearch(view, choices, safe.Count > 0, start, random, out int best))
            {
                return best;
            }

            return choices.Count == 1 ? choices[0] : Practise(view.Drawn, choices, start);
        }

        private void Prepare(BoardShape newShape)
        {
            if (shape == newShape)
            {
                return;
            }

            shape = newShape;
            reader = new BoardReader(shape);
            solver = new EndgameSolver(shape, reader);
            order = new int[shape.LineCount];
        }

        // The last boxes of a run, or the safe lines, or one opening for each chain.
        private List<int> MainChoices(CpuView view, List<int> safe)
        {
            ulong drawn = view.Drawn;
            int taken = 0;
            if (reader.TakeCertain(ref drawn, ref taken, out BoardReader.LastBoxes last))
            {
                return new List<int> { last.TakeLine, last.LeaveLine };
            }

            return safe.Count > 0 ? new List<int>(safe) : Openings(view.Drawn);
        }

        private List<int> Openings(ulong drawn)
        {
            reader.FindChains(drawn);
            var openings = new List<int>();
            for (int i = 0; i < reader.OpeningCount; i++)
            {
                openings.Add(reader.Opening(i));
            }

            return openings;
        }

        private bool TrySearch(CpuView view, List<int> choices, bool hasSafe, long start, IRandomSource random,
            out int line)
        {
            line = -1;
            var candidates = new List<int>(choices);
            if (hasSafe && LineLists.Completing(view).Count == 0)
            {
                // Giving away a small chain early is sometimes the best plan.
                candidates.AddRange(Openings(view.Drawn));
            }

            solver.Begin(start, limit.Seconds * SearchTimePart, limit.SearchSteps);
            var best = new List<int>();
            int bestValue = -shape.BoxCount;
            foreach (int candidate in candidates)
            {
                if (!solver.TryValue(view.Drawn, candidate, bestValue, out int value))
                {
                    return false;
                }

                if (value > bestValue)
                {
                    bestValue = value;
                    best.Clear();
                }

                if (value == bestValue)
                {
                    best.Add(candidate);
                }
            }

            line = LineLists.Pick(best, random);
            return true;
        }

        // Gives more practice games to the lines that look better so far.
        private int Practise(ulong drawn, List<int> choices, long start)
        {
            var totals = new double[choices.Count];
            var games = new int[choices.Count];
            for (int game = 0; game < limit.PracticeGames; game++)
            {
                if (game % GamesBetweenTimeChecks == 0 && ThinkingLimit.SecondsSince(start) > limit.Seconds)
                {
                    break;
                }

                int choice = game < choices.Count ? game : MostPromising(totals, games, game);
                int line = choices[choice];
                int claimed = shape.BoxesCompletedBy(drawn, line);
                int rest = PracticeGame(drawn | 1UL << line);
                totals[choice] += claimed > 0 ? claimed + rest : -rest;
                games[choice]++;
            }

            int best = 0;
            for (int i = 1; i < choices.Count; i++)
            {
                if (games[i] > games[best])
                {
                    best = i;
                }
            }

            return choices[best];
        }

        private static int MostPromising(double[] totals, int[] games, int total)
        {
            double log = Math.Log(total);
            int best = 0;
            double bestHope = double.MinValue;
            for (int i = 0; i < totals.Length; i++)
            {
                double hope = totals[i] / games[i] + Curiosity * Math.Sqrt(log / games[i]);
                if (hope > bestHope)
                {
                    bestHope = hope;
                    best = i;
                }
            }

            return best;
        }

        // Returns how many more boxes than the opponent the side to move gets.
        private int PracticeGame(ulong drawn)
        {
            int taken = 0;
            if (reader.TakeCertain(ref drawn, ref taken, out BoardReader.LastBoxes last))
            {
                int rest = PlaySafely(drawn | last.TakeLines);
                return taken + Math.Max(last.Boxes + rest, -last.Boxes - rest);
            }

            return taken + PlaySafely(drawn);
        }

        // Draws safe lines in a random order until none is left, then works out the chains.
        private int PlaySafely(ulong drawn)
        {
            int count = 0;
            for (int line = 0; line < shape.LineCount; line++)
            {
                if ((drawn >> line & 1) == 0)
                {
                    order[count++] = line;
                }
            }

            bool isOurTurn = true;
            while (count > 0)
            {
                int pick = (int)(NextFast() % (uint)count);
                int line = order[pick];
                order[pick] = order[--count];

                // A line that is not safe now can never become safe later.
                if (shape.IsSafe(drawn, line))
                {
                    drawn |= 1UL << line;
                    isOurTurn = !isOurTurn;
                }
            }

            if (!reader.FindChains(drawn))
            {
                reader.JoinChainsAtCorners(drawn);
            }

            int value = reader.ChainValue();
            return isOurTurn ? value : -value;
        }

        private uint NextFast()
        {
            fastRandom ^= fastRandom << 13;
            fastRandom ^= fastRandom >> 17;
            fastRandom ^= fastRandom << 5;
            return fastRandom;
        }

        private static void Shuffle(List<int> lines, IRandomSource random)
        {
            for (int i = lines.Count - 1; i > 0; i--)
            {
                int other = random.Next(i + 1);
                (lines[i], lines[other]) = (lines[other], lines[i]);
            }
        }
    }
}
