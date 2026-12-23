namespace Khelvo.Core
{
    /// <summary>What a game reports when it ends.</summary>
    public readonly struct GameResult
    {
        public GameResult(int score, GameOutcome outcome, float playSeconds, string details = null,
            ResultWords words = null)
        {
            Score = score;
            Outcome = outcome;
            PlaySeconds = playSeconds;
            Details = details;
            Words = words;
        }

        public int Score { get; }
        public GameOutcome Outcome { get; }
        public float PlaySeconds { get; }

        /// <summary>The game's own lines for the result screen, shown instead of score and best. May be null.</summary>
        public string Details { get; }

        /// <summary>The game's own words for the whole result screen. May be null.</summary>
        public ResultWords Words { get; }
    }
}
