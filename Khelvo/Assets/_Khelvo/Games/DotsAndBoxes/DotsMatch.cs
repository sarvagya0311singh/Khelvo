using System;
using System.Collections.Generic;
using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>The rules of one match. It does not know who or what chooses the lines.</summary>
    public sealed class DotsMatch
    {
        private readonly List<int> lines = new List<int>();
        private readonly Side?[] owners;
        private readonly int[] scores = new int[2];

        public DotsMatch(BoardSize size, Side firstTurn)
        {
            Size = size;
            Shape = new BoardShape(size.BoxesPerSide());
            FirstTurn = firstTurn;
            Turn = firstTurn;
            owners = new Side?[Shape.BoxCount];
        }

        public BoardSize Size { get; }
        public BoardShape Shape { get; }
        public Side FirstTurn { get; }

        /// <summary>Whose turn it is. When the match is over, this no longer matters.</summary>
        public Side Turn { get; private set; }

        /// <summary>One bit for each drawn line.</summary>
        public ulong Drawn { get; private set; }

        /// <summary>Every drawn line, oldest first.</summary>
        public IReadOnlyList<int> Lines => lines;
        public bool HasPlayerDrawn { get; private set; }
        public bool IsOver => Drawn == Shape.AllLines;

        public GameOutcome Outcome => ScoreOf(Side.Player) == ScoreOf(Side.Cpu)
            ? GameOutcome.Draw
            : ScoreOf(Side.Player) > ScoreOf(Side.Cpu) ? GameOutcome.Win : GameOutcome.Lose;

        public int ScoreOf(Side side) => scores[(int)side];

        /// <summary>Who claimed the box, or null.</summary>
        public Side? OwnerOf(int box) => owners[box];

        public bool CanDraw(int line) =>
            line >= 0 && line < Shape.LineCount && (Drawn >> line & 1) == 0;

        /// <summary>Draws a line for whoever's turn it is and returns how many boxes it completed.</summary>
        public int Draw(int line)
        {
            if (!CanDraw(line))
            {
                throw new InvalidOperationException($"Line {line} cannot be drawn.");
            }

            Side side = Turn;
            Drawn |= 1UL << line;
            lines.Add(line);
            HasPlayerDrawn |= side == Side.Player;

            int claimed = Claim(Shape.FirstBox(line), side) + Claim(Shape.SecondBox(line), side);
            if (claimed == 0)
            {
                Turn = side.Other();
            }

            return claimed;
        }

        private int Claim(int box, Side side)
        {
            if (box == BoardShape.Outside || Shape.MissingSides(Drawn, box) > 0)
            {
                return 0;
            }

            owners[box] = side;
            scores[(int)side]++;
            return 1;
        }
    }
}
