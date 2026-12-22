namespace Khelvo.Games.HandCricket
{
    public struct InningsScore
    {
        public int Runs { get; private set; }
        public int Wickets { get; private set; }
        public int Balls { get; private set; }

        public void Add(CompletedBall ball)
        {
            Balls++;
            Runs += ball.Runs;
            Wickets += ball.IsWicket ? 1 : 0;
        }
    }
}
