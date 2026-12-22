using System.Diagnostics;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>How long the Hard CPU may think. Whichever limit is reached first stops it.</summary>
    public sealed class ThinkingLimit
    {
        public ThinkingLimit(double seconds, int searchSteps, int practiceGames)
        {
            Seconds = seconds;
            SearchSteps = searchSteps;
            PracticeGames = practiceGames;
        }

        /// <summary>Used in the app. The time is below the promised 0.5 seconds, to leave some room.</summary>
        public static ThinkingLimit Normal => new ThinkingLimit(0.4, 400000, 12000);

        public double Seconds { get; }
        public int SearchSteps { get; }
        public int PracticeGames { get; }

        public static double SecondsSince(long start) =>
            (Stopwatch.GetTimestamp() - start) / (double)Stopwatch.Frequency;
    }
}
