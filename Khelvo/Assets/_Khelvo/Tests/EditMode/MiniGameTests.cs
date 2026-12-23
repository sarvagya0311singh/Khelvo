using System.Collections.Generic;
using System.IO;
using Khelvo.Core;
using NUnit.Framework;
using UnityEngine;

namespace Khelvo.Tests
{
    public sealed class MiniGameTests
    {
        private FakeGame game;
        private GameContext context;

        [SetUp]
        public void SetUp()
        {
            game = new GameObject("FakeGame").AddComponent<FakeGame>();
            var store = new SaveStore(Path.Combine(Path.GetTempPath(), "KhelvoTests-unused"));
            context = new GameContext("fake", store, new PlayerProfile(store), new NoHaptics(), CpuDifficulty.Hard);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(game.gameObject);

        [Test]
        public void PauseAndResume_OnlyWorkWhenTheyMakeSense()
        {
            game.PauseGame();
            game.ResumeGame();
            Assert.That(game.State, Is.EqualTo(GameState.NotStarted));

            game.StartGame(context);
            game.ResumeGame();
            game.PauseGame();
            game.PauseGame();
            Assert.That(game.State, Is.EqualTo(GameState.Paused));
            game.ResumeGame();
            Assert.That(game.State, Is.EqualTo(GameState.Running));
            Assert.That(game.Calls, Is.EqualTo(new[] { "start", "pause", "resume" }));
        }

        [Test]
        public void Finish_ReportsTheResultOnce()
        {
            var results = new List<GameResult>();
            game.Finished += results.Add;
            game.StartGame(context);
            game.End(42, GameOutcome.Win);
            game.End(99, GameOutcome.Lose);

            Assert.That(results.Count, Is.EqualTo(1));
            Assert.That(results[0].Score, Is.EqualTo(42));
            Assert.That(results[0].Outcome, Is.EqualTo(GameOutcome.Win));
            Assert.That(game.State, Is.EqualTo(GameState.Finished));
        }

        [Test]
        public void Restart_ClearsTheScoreAndRunsAgain()
        {
            game.StartGame(context);
            game.End(42, GameOutcome.Draw);
            game.RestartGame();
            Assert.That(game.Score, Is.Zero);
            Assert.That(game.State, Is.EqualTo(GameState.Running));
        }

        [Test]
        public void Context_CarriesTheDifficulty() =>
            Assert.That(context.Difficulty, Is.EqualTo(CpuDifficulty.Hard));

        private sealed class NoHaptics : IHaptics
        {
            public void Tap()
            {
            }

            public void Strong()
            {
            }
        }

        private sealed class FakeGame : MiniGame
        {
            public List<string> Calls { get; } = new List<string>();

            public void End(int score, GameOutcome outcome)
            {
                if (State == GameState.Running)
                {
                    SetScore(score);
                }

                Finish(outcome);
            }

            protected override void OnStartGame() => Calls.Add("start");
            protected override void OnRestartGame() => Calls.Add("restart");
            protected override void OnPauseGame() => Calls.Add("pause");
            protected override void OnResumeGame() => Calls.Add("resume");
        }
    }
}
