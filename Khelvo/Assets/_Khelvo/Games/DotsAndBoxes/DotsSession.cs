using System;
using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>Joins the rules with a CPU. The CPU's choice is kept and saved, so reopening cannot change it.</summary>
    public sealed class DotsSession
    {
        private const int NoLine = -1;

        private readonly ICpuBrain brain;
        private readonly IRandomSource random;
        private int cpuLine = NoLine;

        /// <param name="random">Only for this session, because the CPU may think in the background.</param>
        public DotsSession(BoardSize size, CpuDifficulty difficulty, Side firstTurn, IRandomSource random)
        {
            this.random = random ?? throw new ArgumentNullException(nameof(random));
            Difficulty = difficulty;
            Match = new DotsMatch(size, firstTurn);
            brain = CreateBrain(difficulty);
        }

        public DotsMatch Match { get; }
        public CpuDifficulty Difficulty { get; }
        public bool IsCpuTurn => !Match.IsOver && Match.Turn == Side.Cpu;
        public bool HasCpuChoice => cpuLine != NoLine;

        /// <summary>What the CPU may see. Take it on the main thread, then think anywhere.</summary>
        public CpuView ViewForCpu() => new CpuView(Match.Shape, Match.Drawn);

        /// <summary>Works out the CPU's next line. It changes nothing in the match.</summary>
        public int Think(CpuView view) => brain.Choose(view, random);

        public void KeepCpuChoice(int line)
        {
            if (!IsCpuTurn || !Match.CanDraw(line))
            {
                throw new InvalidOperationException("The CPU cannot draw this line now.");
            }

            cpuLine = line;
        }

        /// <summary>Draws the CPU's kept line and returns how many boxes it completed.</summary>
        public int PlayCpu()
        {
            if (!HasCpuChoice)
            {
                throw new InvalidOperationException("The CPU has not chosen yet.");
            }

            int line = cpuLine;
            cpuLine = NoLine;
            return Match.Draw(line);
        }

        public int PlayPlayer(int line)
        {
            if (Match.IsOver || Match.Turn != Side.Player)
            {
                throw new InvalidOperationException("It is not the player's turn.");
            }

            return Match.Draw(line);
        }

        public DotsState ToState(float playSeconds)
        {
            var state = new DotsState
            {
                size = (int)Match.Size,
                difficulty = (int)Difficulty,
                firstTurn = (int)Match.FirstTurn,
                lines = new int[Match.Lines.Count],
                cpuLine = cpuLine,
                playSeconds = playSeconds
            };
            for (int i = 0; i < state.lines.Length; i++)
            {
                state.lines[i] = Match.Lines[i];
            }

            return state;
        }

        /// <summary>Plays the saved lines again. Returns false if the save makes no sense or the match has ended.</summary>
        public static bool TryRestore(DotsState state, IRandomSource random, out DotsSession session)
        {
            session = null;
            if (state?.lines == null || !Enum.IsDefined(typeof(BoardSize), state.size)
                || !Enum.IsDefined(typeof(CpuDifficulty), state.difficulty)
                || !Enum.IsDefined(typeof(Side), state.firstTurn)
                || !(state.playSeconds >= 0f) || float.IsInfinity(state.playSeconds))
            {
                return false;
            }

            var restored = new DotsSession((BoardSize)state.size, (CpuDifficulty)state.difficulty,
                (Side)state.firstTurn, random);
            foreach (int line in state.lines)
            {
                if (!restored.Match.CanDraw(line))
                {
                    return false;
                }

                restored.Match.Draw(line);
            }

            if (restored.Match.IsOver)
            {
                return false;
            }

            if (state.cpuLine != NoLine)
            {
                if (!restored.IsCpuTurn || !restored.Match.CanDraw(state.cpuLine))
                {
                    return false;
                }

                restored.cpuLine = state.cpuLine;
            }

            session = restored;
            return true;
        }

        private static ICpuBrain CreateBrain(CpuDifficulty difficulty)
        {
            switch (difficulty)
            {
                case CpuDifficulty.Easy:
                    return new EasyCpu();
                case CpuDifficulty.Medium:
                    return new MediumCpu();
                case CpuDifficulty.Hard:
                    return new HardCpu();
                default:
                    throw new ArgumentOutOfRangeException(nameof(difficulty));
            }
        }
    }
}
