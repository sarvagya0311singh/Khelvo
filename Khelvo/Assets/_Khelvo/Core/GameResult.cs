namespace Khelvo.Core
{
    /// <summary>What a game reports when it ends.</summary>
    public readonly struct GameResult
    {
        public GameResult(int score, GameOutcome outcome, float playSeconds, string details = null)
        {
            Score = score;
            Outcome = outcome;
            PlaySeconds = playSeconds;
            Details = details;
        }

        public int Score { get; }
        public GameOutcome Outcome { get; }
        public float PlaySeconds { get; }

        /// <summary>The game's own lines for the result screen, shown instead of score and best. May be null.</summary>
        public string Details { get; }
    }
}
