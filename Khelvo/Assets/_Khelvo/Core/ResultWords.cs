namespace Khelvo.Core
{
    /// <summary>A game's own words for the result screen, for games that do not want the shared ones.</summary>
    public sealed class ResultWords
    {
        public ResultWords(string smallLine, string title, string body, string playAgain)
        {
            SmallLine = smallLine;
            Title = title;
            Body = body;
            PlayAgain = playAgain;
        }

        public string SmallLine { get; }
        public string Title { get; }
        public string Body { get; }

        /// <summary>The words on the button that starts a new game.</summary>
        public string PlayAgain { get; }
    }
}
