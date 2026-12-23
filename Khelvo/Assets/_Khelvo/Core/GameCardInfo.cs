using System.Globalization;

namespace Khelvo.Core
{
    /// <summary>What the lobby shows about the player's progress in one game.</summary>
    public sealed class GameCardInfo
    {
        private GameCardInfo(string detail, string unfinished)
        {
            Detail = detail;
            Unfinished = unfinished;
        }

        /// <summary>The line on the game's card, such as "Best 12,480", "8 wins" or "New".</summary>
        public string Detail { get; }

        /// <summary>A few words about the unfinished game, or null if there is none.</summary>
        public string Unfinished { get; }

        public bool CanContinue => !string.IsNullOrEmpty(Unfinished);

        /// <summary>For games where the best score matters.</summary>
        public static GameCardInfo ForScore(int bestScore, string unfinished = null) =>
            new GameCardInfo(bestScore > 0 || unfinished != null ? $"Best {Number(bestScore)}" : "New", unfinished);

        /// <summary>For games against the CPU.</summary>
        public static GameCardInfo ForWins(int wins, int played, string unfinished = null) => new GameCardInfo(
            played == 0 && unfinished == null ? "New" : wins == 1 ? "1 win" : $"{Number(wins)} wins", unfinished);

        /// <summary>Writes 12480 as "12,480".</summary>
        public static string Number(int number) => number.ToString("N0", CultureInfo.InvariantCulture);
    }
}
