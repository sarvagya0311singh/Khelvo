using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Khelvo.Core;
using Khelvo.Games.DotsAndBoxes;
using NUnit.Framework;
using UnityEngine;

namespace Khelvo.Tests
{
    /// <summary>Plays CPU against CPU and writes Logs/dots-and-boxes-results.md.</summary>
    public sealed class DotsSimulationTests
    {
        private const int Matches = 500;
        private const int MatchesAtOnce = 6;

        // Hard thinks much less here than in the app, so that thousands of matches finish quickly.
        // It does not use the clock, so the results are the same every time.
        private static readonly ThinkingLimit ShortThinking = new ThinkingLimit(60, 6000, 500);

        [Test]
        public void HarderCpus_WinMoreOften()
        {
            var table = new StringBuilder("| Board | Pair | First named wins | Draws | Second named wins |\n|---|---|---|---|---|\n");
            double mediumOverEasy = 0;
            double hardOverMedium = 0;
            foreach (BoardSize size in Enum.GetValues(typeof(BoardSize)))
            {
                double first = Compare(table, size, CpuDifficulty.Medium, CpuDifficulty.Easy);
                double second = Compare(table, size, CpuDifficulty.Hard, CpuDifficulty.Medium);
                Compare(table, size, CpuDifficulty.Hard, CpuDifficulty.Easy);
                if (size == BoardSize.Normal)
                {
                    mediumOverEasy = first;
                    hardOverMedium = second;
                }
            }

            string path = Path.Combine(Application.dataPath, "..", "Logs", "dots-and-boxes-results.md");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, table.ToString());
            Assert.That(mediumOverEasy, Is.GreaterThanOrEqualTo(80), table.ToString());
            Assert.That(hardOverMedium, Is.GreaterThanOrEqualTo(65), table.ToString());
        }

        private static double Compare(StringBuilder table, BoardSize size, CpuDifficulty strong, CpuDifficulty weak)
        {
            var differences = new int[Matches];
            var options = new ParallelOptions { MaxDegreeOfParallelism = MatchesAtOnce };
            Parallel.For(0, Matches, options, () => (Create(strong), Create(weak)), (index, _, brains) =>
            {
                differences[index] = Play(size, brains.Item1, brains.Item2, index);
                return brains;
            }, _ => { });

            double wins = 100.0 * Array.FindAll(differences, d => d > 0).Length / Matches;
            double losses = 100.0 * Array.FindAll(differences, d => d < 0).Length / Matches;
            table.AppendLine($"| {size} | {strong} vs {weak} | {wins:0.0}% | {100 - wins - losses:0.0}% | {losses:0.0}% |");
            return wins;
        }

        // The strong CPU sits in the player's seat and starts every second match.
        private static int Play(BoardSize size, ICpuBrain strong, ICpuBrain weak, int index)
        {
            var random = new SeededRandom(1000 + index);
            var match = new DotsMatch(size, index % 2 == 0 ? Side.Player : Side.Cpu);
            while (!match.IsOver)
            {
                ICpuBrain brain = match.Turn == Side.Player ? strong : weak;
                match.Draw(brain.Choose(new CpuView(match.Shape, match.Drawn), random));
            }

            return match.ScoreOf(Side.Player) - match.ScoreOf(Side.Cpu);
        }

        private static ICpuBrain Create(CpuDifficulty difficulty) => difficulty switch
        {
            CpuDifficulty.Easy => new EasyCpu(),
            CpuDifficulty.Medium => new MediumCpu(),
            _ => new HardCpu(ShortThinking)
        };
    }
}
