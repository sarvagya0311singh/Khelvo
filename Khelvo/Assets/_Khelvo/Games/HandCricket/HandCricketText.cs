using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>The words and score formats used in Hand Cricket.</summary>
    public static class HandCricketText
    {
        public static string Score(InningsScore score) => $"{score.Runs}/{score.Wickets}";

        /// <summary>For example, 8 balls is "1.2": one over and two balls.</summary>
        public static string Overs(int balls) =>
            $"{balls / FormatRules.BallsPerOver}.{balls % FormatRules.BallsPerOver}";

        public static string Count(int number, string word) => number == 1 ? $"1 {word}" : $"{number} {word}s";

        public static string Situation(HandCricketMatch match)
        {
            if (match.IsOver)
            {
                return $"Target {match.Target}";
            }

            return match.IsSecondInnings
                ? $"Target {match.Target}  |  Need {match.RunsNeeded} from {Count(match.BallsLeft, "ball")}"
                : $"First innings  |  {Count(match.BallsLeft, "ball")} left";
        }

        /// <summary>A few words about an unfinished match, for the lobby.</summary>
        public static string Unfinished(HandCricketMatch match)
        {
            string ballsLeft = Count(match.BallsLeft, "ball");
            if (!match.IsSecondInnings)
            {
                return $"First innings, {ballsLeft} left";
            }

            string chaser = match.Batter == Side.Player ? "Need" : "CPU needs";
            return $"{chaser} {match.RunsNeeded} from {ballsLeft}";
        }

        public static string Ball(CompletedBall ball) => ball.IsWicket ? "OUT!" : Count(ball.Runs, "run");

        public static string Break(HandCricketMatch match)
        {
            string chaser = match.Batter == Side.Player ? "You need" : "CPU needs";
            return $"{chaser} {Count(match.Target, "run")} to win\n"
                + $"from {Count(match.Rules.Balls, "ball")}, with {Count(match.Rules.Wickets, "wicket")}.";
        }

        public static string Result(HandCricketMatch match)
        {
            string scores = $"You {FullScore(match, Side.Player)}\nCPU {FullScore(match, Side.Cpu)}";
            if (match.Outcome == GameOutcome.Draw)
            {
                return $"{scores}\n\nScores are level";
            }

            string winner = match.Outcome == GameOutcome.Win ? "You" : "CPU";
            return $"{scores}\n\n{winner} won by {Count(match.Margin, match.WonByWickets ? "wicket" : "run")}";
        }

        public static string Record(HandCricketRecord record, CpuDifficulty difficulty)
        {
            int index = (int)difficulty;
            return $"{difficulty}: {record.wins[index]} won, {record.losses[index]} lost, {record.draws[index]} drawn\n"
                + $"Winning streak {record.currentStreak}  |  Best {record.bestStreak}";
        }

        private static string FullScore(HandCricketMatch match, Side side)
        {
            InningsScore score = match.ScoreOf(side);
            return $"{Score(score)} ({Overs(score.Balls)} overs)";
        }
    }
}
