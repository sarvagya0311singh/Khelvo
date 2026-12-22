using System;
using Khelvo.Core;
using Khelvo.Games.DotsAndBoxes;
using NUnit.Framework;

namespace Khelvo.Tests
{
    public sealed class DotsMatchTests
    {
        [TestCase(BoardSize.Small, 9, 24)]
        [TestCase(BoardSize.Normal, 16, 40)]
        [TestCase(BoardSize.Large, 25, 60)]
        public void Board_HasTheRightLinesAroundEachBox(BoardSize size, int boxes, int lines)
        {
            var shape = new BoardShape(size.BoxesPerSide());
            Assert.That(shape.BoxCount, Is.EqualTo(boxes));
            Assert.That(shape.LineCount, Is.EqualTo(lines));
            int touching = 0;
            for (int line = 0; line < lines; line++)
            {
                Assert.That(shape.FirstBox(line), Is.InRange(0, boxes - 1));
                touching += shape.SecondBox(line) == BoardShape.Outside ? 1 : 2;
            }

            Assert.That(touching, Is.EqualTo(boxes * 4));
        }

        [Test]
        public void Turns_AlternateWithoutABox()
        {
            var match = new DotsMatch(BoardSize.Small, Side.Player);
            Assert.That(match.Draw(0), Is.Zero);
            Assert.That(match.Turn, Is.EqualTo(Side.Cpu));
            match.Draw(5);
            Assert.That(match.Turn, Is.EqualTo(Side.Player));
        }

        [Test]
        public void IllegalLines_AreRefusedAndChangeNothing()
        {
            var match = new DotsMatch(BoardSize.Small, Side.Player);
            match.Draw(3);
            foreach (int line in new[] { 3, -1, 24 })
            {
                Assert.That(match.CanDraw(line), Is.False);
                Assert.Throws<InvalidOperationException>(() => match.Draw(line));
            }

            Assert.That(match.Lines, Is.EqualTo(new[] { 3 }));
            Assert.That(match.Turn, Is.EqualTo(Side.Cpu));
        }

        [Test]
        public void FourthSide_ClaimsTheBoxAndGivesAnotherTurn()
        {
            var match = new DotsMatch(BoardSize.Small, Side.Player);
            BoardShape shape = match.Shape;
            for (int side = 0; side < 3; side++)
            {
                match.Draw(shape.LineOf(0, side));
            }

            Assert.That(match.Turn, Is.EqualTo(Side.Cpu));
            Assert.That(match.Draw(shape.LineOf(0, 3)), Is.EqualTo(1));
            Assert.That(match.OwnerOf(0), Is.EqualTo(Side.Cpu));
            Assert.That(match.ScoreOf(Side.Cpu), Is.EqualTo(1));
            Assert.That(match.ScoreOf(Side.Player), Is.Zero);
            Assert.That(match.Turn, Is.EqualTo(Side.Cpu));
        }

        [Test]
        public void OneLine_CanClaimTwoBoxesForOneExtraTurn()
        {
            var match = new DotsMatch(BoardSize.Small, Side.Player);
            BoardShape shape = match.Shape;
            int middle = shape.VerticalLine(0, 1);
            foreach (int box in new[] { 0, 1 })
            {
                for (int side = 0; side < 4; side++)
                {
                    if (shape.LineOf(box, side) != middle)
                    {
                        match.Draw(shape.LineOf(box, side));
                    }
                }
            }

            Assert.That(match.Turn, Is.EqualTo(Side.Player));
            Assert.That(match.Draw(middle), Is.EqualTo(2));
            Assert.That(match.ScoreOf(Side.Player), Is.EqualTo(2));
            Assert.That(match.Turn, Is.EqualTo(Side.Player));
            match.Draw(shape.HorizontalLine(3, 0));
            Assert.That(match.Turn, Is.EqualTo(Side.Cpu));
        }

        [TestCase(BoardSize.Small)]
        [TestCase(BoardSize.Normal)]
        [TestCase(BoardSize.Large)]
        public void Match_EndsWhenEveryLineIsDrawn(BoardSize size)
        {
            for (int seed = 0; seed < 30; seed++)
            {
                DotsMatch match = PlayRandomly(size, seed);
                int player = match.ScoreOf(Side.Player);
                int cpu = match.ScoreOf(Side.Cpu);
                Assert.That(match.Lines.Count, Is.EqualTo(match.Shape.LineCount));
                Assert.That(player + cpu, Is.EqualTo(match.Shape.BoxCount));
                Assert.That(match.Outcome, Is.EqualTo(player == cpu
                    ? GameOutcome.Draw
                    : player > cpu ? GameOutcome.Win : GameOutcome.Lose));
            }
        }

        [Test]
        public void EveryOutcome_IsPossible()
        {
            var seen = new System.Collections.Generic.HashSet<GameOutcome>();
            for (int seed = 0; seed < 200; seed++)
            {
                seen.Add(PlayRandomly(BoardSize.Normal, seed).Outcome);
            }

            Assert.That(seen.Count, Is.EqualTo(3));
        }

        [TestCase(0.5f, 0.1f, 0)]
        [TestCase(0.5f, -0.4f, 0)]
        [TestCase(1.1f, 0.5f, 13)]
        [TestCase(0.5f, -0.7f, LinePicker.None)]
        [TestCase(-0.7f, 1.5f, LinePicker.None)]
        [TestCase(9f, 9f, LinePicker.None)]
        public void Finger_PicksTheNearestLine(float x, float y, int expected) =>
            Assert.That(LinePicker.Nearest(new BoardShape(3), 0, x, y), Is.EqualTo(expected));

        [Test]
        public void Finger_NeverPicksADrawnLine()
        {
            var shape = new BoardShape(3);
            Assert.That(LinePicker.Nearest(shape, 1, 0.5f, 0.05f), Is.Not.Zero);
            Assert.That(LinePicker.Nearest(shape, shape.AllLines, 0.5f, 0.05f), Is.EqualTo(LinePicker.None));
        }

        private static DotsMatch PlayRandomly(BoardSize size, int seed)
        {
            var random = new System.Random(seed);
            var match = new DotsMatch(size, Side.Player);
            while (!match.IsOver)
            {
                int line = random.Next(match.Shape.LineCount);
                if (match.CanDraw(line))
                {
                    match.Draw(line);
                }
            }

            return match;
        }
    }
}
