namespace Khelvo.Games.HandCricket
{
    /// <summary>How many wickets and balls each side gets.</summary>
    public readonly struct FormatRules
    {
        public const int BallsPerOver = 6;

        private FormatRules(int wickets, int overs)
        {
            Wickets = wickets;
            Overs = overs;
        }

        public int Wickets { get; }
        public int Overs { get; }
        public int Balls => Overs * BallsPerOver;

        public static FormatRules For(MatchFormat format) =>
            format == MatchFormat.Classic ? new FormatRules(3, 5) : new FormatRules(1, 2);
    }
}
