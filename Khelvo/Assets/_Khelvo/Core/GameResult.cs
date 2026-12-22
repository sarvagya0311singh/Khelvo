namespace Khelvo.Core
{
    /// <summary>What a game reports when it ends.</summary>
    public readonly struct GameResult
    {
        public GameResult(int score, GameOutcome outcome, float playSeconds)
        {
            Score = score;
            Outcome = outcome;
            PlaySeconds = playSeconds;
        }

        public int Score { get; }
        public GameOutcome Outcome { get; }
        public float PlaySeconds { get; }
    }
}
