using System;
using System.IO;
using System.Text;
using Khelvo.Games.TowerStack;
using NUnit.Framework;
using UnityEngine;

namespace Khelvo.Tests
{
    /// <summary>Plays thousands of games with pretend players and writes Logs/tower-stack-simulation.md.</summary>
    public sealed class TowerSimulationTests
    {
        private const int Games = 5000;
        private const int HighestCounted = 5000;

        // The player needs a moment to see the new block before tapping, and each drop has a short animation.
        private const double ReadySeconds = 0.35;
        private const double SettleSeconds = 0.2;

        [Test]
        public void PretendPlayers_LastAFairTime()
        {
            var table = new StringBuilder("| Average error | Typical height | Middle half of heights | Typical length | Middle half of lengths |\n|---|---|---|---|---|\n");
            Simulate(table, 20);
            double typicalSeconds = Simulate(table, 40);
            Simulate(table, 70);

            string path = Path.Combine(Application.dataPath, "..", "Logs", "tower-stack-simulation.md");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, table.ToString());
            Assert.That(typicalSeconds, Is.InRange(60, 120), table.ToString());
        }

        private static double Simulate(StringBuilder table, double averageErrorMs)
        {
            TowerSettings settings = SettingsUsedByTheGame();
            var random = new System.Random(2026);
            var heights = new double[Games];
            var lengths = new double[Games];
            for (int i = 0; i < Games; i++)
            {
                (heights[i], lengths[i]) = Play(settings, random, averageErrorMs / 1000);
            }

            Array.Sort(heights);
            Array.Sort(lengths);
            string Height(double part) => heights[(int)(Games * part)].ToString("0");
            string Length(double part) => lengths[(int)(Games * part)].ToString("0") + " s";
            table.AppendLine($"| {averageErrorMs} ms | {Height(0.5)} | {Height(0.25)} to {Height(0.75)} | {Length(0.5)} | {Length(0.25)} to {Length(0.75)} |");
            return lengths[Games / 2];
        }

        private static TowerSettings SettingsUsedByTheGame() => 
            UnityEditor.AssetDatabase.LoadAssetAtPath<TowerStackSettings>(
                "Assets/_Khelvo/Games/TowerStack/TowerStackSettings.asset").Rules;

        private static (double height, double seconds) Play(TowerSettings settings, System.Random random, double averageError)
        {
            var rules = new TowerRules(settings);
            double total = 0;
            while (!rules.IsOver && rules.Height < HighestCounted)
            {
                // The block passes over the tower on the way out and again on the way back.
                double oneWay = (settings.areaWidth - rules.Top.Width) / rules.Speed;
                double firstPass = Math.Abs(rules.Top.Center - rules.MovingBlockAt(0).Center) / rules.Speed;
                double aim = firstPass;
                while (aim < ReadySeconds)
                {
                    aim = aim < oneWay ? 2 * oneWay - firstPass : 2 * oneWay + firstPass;
                }

                double tap = Math.Max(0, aim + Error(random, averageError));
                rules.Drop(tap);
                total += tap + SettleSeconds;
            }

            return (rules.Height, total);
        }

        // Small errors are common and big ones are rare. The factor makes the average size come out right.
        private static double Error(System.Random random, double average)
        {
            double bell = Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble());
            return bell * average * Math.Sqrt(Math.PI / 2);
        }
    }
}
