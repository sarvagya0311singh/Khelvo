using System.IO;
using System.Text;
using Khelvo.Core;
using Khelvo.Games.HandCricket;
using NUnit.Framework;
using UnityEngine;

namespace Khelvo.Tests
{
    /// <summary>Plays thousands of matches and writes the CPU's win rates to Logs/hand-cricket-win-rates.md.</summary>
    public sealed class HandCricketSimulationTests
    {
        private const int MatchesPerRow = 5000;

        [Test]
        public void WinRates_HardClearlyBeatsEasyAgainstARepeatingPlayer()
        {
            var table = new StringBuilder("| Player | Format | Difficulty | CPU wins | Player wins | Draws |\n|---|---|---|---|---|---|\n");
            foreach (bool repeats in new[] { false, true })
            {
                foreach (MatchFormat format in new[] { MatchFormat.Quick, MatchFormat.Classic })
                {
                    float easy = Simulate(table, repeats, format, CpuDifficulty.Easy);
                    Simulate(table, repeats, format, CpuDifficulty.Medium);
                    float hard = Simulate(table, repeats, format, CpuDifficulty.Hard);
                    if (repeats)
                    {
                        Assert.That(hard, Is.GreaterThan(easy + 10f), $"{format}\n{table}");
                    }
                }
            }

            string path = Path.Combine(Application.dataPath, "..", "Logs", "hand-cricket-win-rates.md");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, table.ToString());
        }

        private static float Simulate(StringBuilder table, bool repeats, MatchFormat format, CpuDifficulty difficulty)
        {
            var random = new SeededRandom(12345);
            var hardBrain = difficulty == CpuDifficulty.Hard ? new HardCpu() : null;
            int cpuWins = 0;
            int playerWins = 0;
            for (int i = 0; i < MatchesPerRow; i++)
            {
                var toss = new Toss(random);
                Side first = random.Next(2) == 0 ? Side.Player : toss.ChooseFirstBatterForCpu();
                var session = new HandCricketSession(format, difficulty, first, random, hardBrain);
                int favourite = WeightedPick.Any(random);
                int second = WeightedPick.Any(random);
                while (!session.Match.IsOver)
                {
                    session.PlayBall(repeats ? RepeatingPick(favourite, second, random) : WeightedPick.Any(random));
                }

                cpuWins += session.Match.Outcome == GameOutcome.Lose ? 1 : 0;
                playerWins += session.Match.Outcome == GameOutcome.Win ? 1 : 0;
            }

            float Percent(int count) => 100f * count / MatchesPerRow;
            string player = repeats ? "Repeats a few numbers" : "Random";
            table.AppendLine($"| {player} | {format} | {difficulty} | {Percent(cpuWins):0.0}% | {Percent(playerWins):0.0}% | {Percent(MatchesPerRow - cpuWins - playerWins):0.0}% |");
            return Percent(cpuWins);
        }

        // Half the time one favourite, a quarter of the time another, and otherwise anything.
        private static int RepeatingPick(int favourite, int second, IRandomSource random)
        {
            int roll = random.Next(100);
            return roll < 50 ? favourite : roll < 75 ? second : WeightedPick.Any(random);
        }
    }
}
