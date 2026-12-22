using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Khelvo.Core;
using Khelvo.Games.DotsAndBoxes;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class DotsCpuTests
    {
        private static readonly ThinkingLimit Quick = new ThinkingLimit(5, 60000, 400);

        [Test]
        public void EveryCpu_AlwaysChoosesALegalLine()
        {
            foreach (ICpuBrain brain in new ICpuBrain[] { new EasyCpu(), new MediumCpu(), new HardCpu(Quick) })
            {
                foreach (BoardSize size in Enum.GetValues(typeof(BoardSize)))
                {
                    var random = new SeededRandom(11);
                    for (int game = 0; game < 4; game++)
                    {
                        var match = new DotsMatch(size, Side.Player);
                        while (!match.IsOver)
                        {
                            // Half the lines are random, so strange positions are covered too.
                            int line = random.Next(2) == 0
                                ? brain.Choose(ViewOf(match), random)
                                : new EasyCpu().Choose(ViewOf(match), random);
                            Assert.That(match.CanDraw(line), Is.True, $"{brain.GetType().Name} {size} line {line}");
                            match.Draw(line);
                        }
                    }
                }
            }
        }

        [Test]
        public void Medium_TakesFreeBoxesAndPlaysSafe()
        {
            var random = new SeededRandom(5);
            int free = 0;
            int safe = 0;
            for (int game = 0; game < 200; game++)
            {
                var match = new DotsMatch(BoardSize.Normal, Side.Player);
                while (!match.IsOver)
                {
                    int line = new MediumCpu().Choose(ViewOf(match), random);
                    int[] open = Undrawn(match.Shape, match.Drawn);
                    if (open.Any(l => match.Shape.BoxesCompletedBy(match.Drawn, l) > 0))
                    {
                        free++;
                        Assert.That(match.Shape.BoxesCompletedBy(match.Drawn, line), Is.GreaterThan(0));
                    }
                    else if (open.Any(l => match.Shape.IsSafe(match.Drawn, l)))
                    {
                        safe++;
                        Assert.That(match.Shape.IsSafe(match.Drawn, line), Is.True);
                    }

                    match.Draw(game % 2 == 0 ? line : new EasyCpu().Choose(ViewOf(match), random));
                }
            }

            Assert.That(free, Is.GreaterThan(100));
            Assert.That(safe, Is.GreaterThan(100));
        }

        [Test]
        public void Medium_GivesAwayTheSmallestGroup()
        {
            // Row 0 is a chain of 3 boxes. The other two rows make one chain of 6.
            var shape = new BoardShape(3);
            ulong drawn = Rows(shape, 1) | Bit(shape.VerticalLine(1, 3)) | Bit(shape.VerticalLine(2, 3))
                | Bit(shape.HorizontalLine(3, 0)) | Bit(shape.HorizontalLine(3, 1)) | Bit(shape.HorizontalLine(3, 2))
                | Bit(shape.HorizontalLine(2, 1)) | Bit(shape.HorizontalLine(2, 0));
            for (int seed = 0; seed < 20; seed++)
            {
                int line = new MediumCpu().Choose(new CpuView(shape, drawn), new SeededRandom(seed));
                Assert.That(Enumerable.Range(0, 4).Select(c => shape.VerticalLine(0, c)), Does.Contain(line));
            }
        }

        [Test]
        public void Easy_SometimesMissesABoxAndSometimesGivesOneAway()
        {
            var shape = new BoardShape(3);
            ulong threeSides = Bit(shape.LineOf(0, 0)) | Bit(shape.LineOf(0, 1)) | Bit(shape.LineOf(0, 2));
            int[] counts = new int[2];
            for (int seed = 0; seed < 500; seed++)
            {
                int line = new EasyCpu().Choose(new CpuView(shape, threeSides), new SeededRandom(seed));
                counts[line == shape.LineOf(0, 3) ? 1 : 0]++;
            }

            Assert.That(counts[0], Is.GreaterThan(50));
            Assert.That(counts[1], Is.GreaterThan(250));
        }

        [Test]
        public void Hard_LeavesTheLastTwoBoxesOfAChainToKeepControl()
        {
            // Four rows, each a chain of 4. The first has just been opened at its left end.
            var shape = new BoardShape(4);
            ulong drawn = Rows(shape, 4) | Bit(shape.VerticalLine(0, 0));
            Assert.That(TurnOf(shape, drawn), Is.EqualTo(new[]
            {
                shape.VerticalLine(0, 1), shape.VerticalLine(0, 2), shape.VerticalLine(0, 4)
            }));
        }

        [Test]
        public void Hard_TakesTheWholeLastChain()
        {
            var shape = new BoardShape(4);
            ulong drawn = shape.AllLines;
            for (int column = 1; column <= 4; column++)
            {
                drawn &= ~Bit(shape.VerticalLine(3, column));
            }

            Assert.That(TurnOf(shape, drawn).Count, Is.EqualTo(4));
        }

        [Test]
        public void Hard_LeavesTheLastFourBoxesOfALoopToKeepControl()
        {
            // A loop of 8 boxes around a finished middle box, and a chain of 7 along the right and bottom.
            var shape = new BoardShape(4);
            int[] loop = { 0, 1, 2, 6, 10, 9, 8, 4 };
            int[] chain = { 3, 7, 11, 15, 14, 13, 12 };
            ulong open = Links(shape, loop) | Between(shape, 4, 0) | Links(shape, chain)
                | Bit(shape.HorizontalLine(0, 3)) | Bit(shape.VerticalLine(3, 0));
            ulong drawn = shape.AllLines & ~open | Between(shape, 0, 1);

            ulong after = drawn;
            int claimed = 0;
            List<int> turn = TurnOf(shape, drawn);
            foreach (int line in turn)
            {
                claimed += shape.BoxesCompletedBy(after, line);
                after |= Bit(line);
            }

            Assert.That(claimed, Is.EqualTo(4));
            Assert.That(loop.Count(box => shape.MissingSides(after, box) == 1), Is.EqualTo(4));
            Assert.That(chain.All(box => shape.MissingSides(after, box) == 2), Is.True);
        }

        [Test]
        public void Hard_OpensAPairInTheMiddleSoItCannotBeLeft()
        {
            // The pair in the top left corner, open at the top, and a chain of 4 in row 1 are all that is left.
            var shape = new BoardShape(4);
            ulong open = 0;
            for (int column = 0; column <= 4; column++)
            {
                open |= Bit(shape.VerticalLine(1, column));
            }

            open |= Bit(shape.HorizontalLine(0, 0)) | Bit(shape.VerticalLine(0, 1)) | Bit(shape.HorizontalLine(0, 1));
            int line = new HardCpu(Quick).Choose(new CpuView(shape, shape.AllLines & ~open), new SeededRandom(1));
            Assert.That(line, Is.EqualTo(shape.VerticalLine(0, 1)));
        }

        // Compares Hard with a slow, simple search that tries every possible line. This covers chains,
        // loops, sacrifices and who must open the first long chain.
        [TestCase(2, 12)]
        [TestCase(3, 13)]
        [TestCase(4, 13)]
        public void Hard_FindsTheBestLineNearTheEnd(int boxesPerSide, int linesLeft)
        {
            var shape = new BoardShape(boxesPerSide);
            var random = new SeededRandom(99);
            var memory = new Dictionary<ulong, int>();
            var hard = new HardCpu(new ThinkingLimit(5, 1000000, 400));
            for (int position = 0; position < 60; position++)
            {
                ulong drawn = 0;
                int[] left = Undrawn(shape, drawn);
                while (left.Length > linesLeft)
                {
                    // Mostly safe lines, as in a real match.
                    int[] safe = left.Where(line => shape.IsSafe(drawn, line)).ToArray();
                    int[] from = safe.Length > 0 && random.Next(8) > 0 ? safe : left;
                    drawn |= Bit(from[random.Next(from.Length)]);
                    left = Undrawn(shape, drawn);
                }

                while (drawn != shape.AllLines)
                {
                    int line = hard.Choose(new CpuView(shape, drawn), random);
                    Assert.That(SlowValueOf(shape, drawn, line, memory), Is.EqualTo(SlowValue(shape, drawn, memory)),
                        $"position {position}, drawn {drawn}, line {line}");
                    drawn |= Bit(line);
                }
            }
        }

        [Test]
        public void EqualMoves_AreChosenRandomly()
        {
            var shape = new BoardShape(4);
            foreach (ICpuBrain brain in new ICpuBrain[] { new EasyCpu(), new MediumCpu(), new HardCpu(Quick) })
            {
                int different = Enumerable.Range(0, 20)
                    .Select(seed => brain.Choose(new CpuView(shape, 0), new SeededRandom(seed))).Distinct().Count();
                Assert.That(different, Is.GreaterThan(5), brain.GetType().Name);
            }
        }

        [TestCase(BoardSize.Normal)]
        [TestCase(BoardSize.Large)]
        public void Hard_StaysWithinItsThinkingTime(BoardSize size)
        {
            var random = new SeededRandom(21);
            var hard = new HardCpu();
            double slowest = 0;
            for (int game = 0; game < 3; game++)
            {
                var match = new DotsMatch(size, Side.Player);
                while (!match.IsOver)
                {
                    if (match.Turn == Side.Player)
                    {
                        match.Draw(new MediumCpu().Choose(ViewOf(match), random));
                        continue;
                    }

                    var watch = Stopwatch.StartNew();
                    int line = hard.Choose(ViewOf(match), random);
                    slowest = Math.Max(slowest, watch.Elapsed.TotalSeconds);
                    match.Draw(line);
                }
            }

            TestContext.WriteLine($"{size}: slowest move {slowest * 1000:0} ms");
            Assert.That(slowest, Is.LessThan(0.5));
        }

        [Test]
        public void Hard_StillAnswersWhenItHasNoTime()
        {
            var match = new DotsMatch(BoardSize.Large, Side.Player);
            var hard = new HardCpu(new ThinkingLimit(0, 1, 0));
            var random = new SeededRandom(4);
            while (!match.IsOver)
            {
                int line = hard.Choose(ViewOf(match), random);
                Assert.That(match.CanDraw(line), Is.True);
                match.Draw(line);
            }
        }

        private static CpuView ViewOf(DotsMatch match) => new CpuView(match.Shape, match.Drawn);

        private static ulong Bit(int line) => 1UL << line;

        private static int[] Undrawn(BoardShape shape, ulong drawn) =>
            Enumerable.Range(0, shape.LineCount).Where(line => (drawn >> line & 1) == 0).ToArray();

        // All horizontal lines above and below the first rows.
        private static ulong Rows(BoardShape shape, int rows)
        {
            ulong lines = 0;
            for (int row = 0; row <= rows; row++)
            {
                for (int column = 0; column < shape.BoxesPerSide; column++)
                {
                    lines |= Bit(shape.HorizontalLine(row, column));
                }
            }

            return lines;
        }

        private static ulong Between(BoardShape shape, int first, int second)
        {
            int line = Enumerable.Range(0, 4).Select(side => shape.LineOf(first, side))
                .Single(l => shape.Across(l, first) == second);
            return Bit(line);
        }

        private static ulong Links(BoardShape shape, int[] boxes)
        {
            ulong lines = 0;
            for (int i = 1; i < boxes.Length; i++)
            {
                lines |= Between(shape, boxes[i - 1], boxes[i]);
            }

            return lines;
        }

        // The lines Hard draws until it is the other side's turn.
        private static List<int> TurnOf(BoardShape shape, ulong drawn)
        {
            var hard = new HardCpu(Quick);
            var lines = new List<int>();
            bool goesAgain = true;
            while (goesAgain && drawn != shape.AllLines)
            {
                int line = hard.Choose(new CpuView(shape, drawn), new SeededRandom(1));
                goesAgain = shape.BoxesCompletedBy(drawn, line) > 0;
                drawn |= Bit(line);
                lines.Add(line);
            }

            return lines;
        }

        private static int SlowValue(BoardShape shape, ulong drawn, Dictionary<ulong, int> memory)
        {
            if (drawn == shape.AllLines)
            {
                return 0;
            }

            if (!memory.TryGetValue(drawn, out int best))
            {
                best = Undrawn(shape, drawn).Max(line => SlowValueOf(shape, drawn, line, memory));
                memory[drawn] = best;
            }

            return best;
        }

        private static int SlowValueOf(BoardShape shape, ulong drawn, int line, Dictionary<ulong, int> memory)
        {
            int claimed = shape.BoxesCompletedBy(drawn, line);
            int rest = SlowValue(shape, drawn | Bit(line), memory);
            return claimed > 0 ? claimed + rest : -rest;
        }
    }
}
