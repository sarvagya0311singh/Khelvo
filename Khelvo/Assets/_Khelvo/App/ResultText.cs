using Khelvo.Core;

namespace Khelvo.App
{
    /// <summary>The words shown on the result screen.</summary>
    public static class ResultText
    {
        public static string Title(GameOutcome outcome, GameType type)
        {
            switch (outcome)
            {
                case GameOutcome.Win: return "You won!";
                case GameOutcome.Draw: return "It's a draw";
                default: return type == GameType.VsCpu ? "You lost" : "Game over";
            }
        }

        public static string Time(float seconds)
        {
            int whole = (int)seconds;
            int hours = whole / 3600;
            int minutes = whole / 60 % 60;
            return hours > 0
                ? $"{hours}:{minutes:00}:{whole % 60:00}"
                : $"{minutes}:{whole % 60:00}";
        }
    }
}
