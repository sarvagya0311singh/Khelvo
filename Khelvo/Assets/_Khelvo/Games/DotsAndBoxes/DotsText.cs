using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>All the sentences that depend on the match.</summary>
    public static class DotsText
    {
        public static string Starts(Side side) => side == Side.Player ? "You start!" : "CPU starts!";

        public static string Turn(Side side) => side == Side.Player ? "Your turn" : "CPU's turn";

        public static string Record(DotsRecord record, CpuDifficulty difficulty, BoardSize size) =>
            $"{difficulty}, {size}: {record.Wins(difficulty, size)} won, {record.Losses(difficulty, size)} lost, "
            + $"{record.Draws(difficulty, size)} drawn\n"
            + $"Winning streak {record.currentStreak}, best {record.bestStreak}";

        public static string Result(DotsMatch match) =>
            $"You {match.ScoreOf(Side.Player)}\nCPU {match.ScoreOf(Side.Cpu)}";
    }
}
