using System;
using System.IO;
using System.Text.RegularExpressions;
using Khelvo.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Khelvo.Tests
{
    public sealed class PlayerProfileTests
    {
        private string folder;
        private SaveStore store;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "KhelvoTests-" + Guid.NewGuid().ToString("N"));
            store = new SaveStore(folder);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, true);
            }
        }

        [Test]
        public void FirstRun_HasSoundAndVibrationOn()
        {
            var profile = new PlayerProfile(store);
            Assert.That(profile.SoundOn, Is.True);
            Assert.That(profile.VibrationOn, Is.True);
            Assert.That(profile.GetBestScore("x"), Is.Zero);
            Assert.That(profile.HasSeenHint("x"), Is.False);
        }

        [Test]
        public void Changes_AreStillThereAfterReopening()
        {
            var profile = new PlayerProfile(store) { SoundOn = false, VibrationOn = false };
            profile.MarkHintSeen("x");
            Assert.That(profile.SubmitScore("x", 50), Is.True);

            var reopened = new PlayerProfile(store);
            Assert.That(reopened.SoundOn, Is.False);
            Assert.That(reopened.VibrationOn, Is.False);
            Assert.That(reopened.HasSeenHint("x"), Is.True);
            Assert.That(reopened.GetBestScore("x"), Is.EqualTo(50));
        }

        [Test]
        public void BestScore_OnlyGoesUp_AndIsSeparateForEachGame()
        {
            var profile = new PlayerProfile(store);
            profile.SubmitScore("x", 50);
            Assert.That(profile.SubmitScore("x", 50), Is.False);
            Assert.That(profile.SubmitScore("x", 20), Is.False);
            Assert.That(profile.GetBestScore("x"), Is.EqualTo(50));
            Assert.That(profile.GetBestScore("y"), Is.Zero);
        }

        [Test]
        public void NewRules_HideOldBestScoreButKeepOtherGames()
        {
            // A profile saved before records had a version number.
            Directory.CreateDirectory(folder);
            store.Write(PlayerProfile.SaveKey, PlayerProfile.SaveVersion, new OldProfile
            {
                bestScores = new[] { new OldBest { gameId = "x", score = 90 }, new OldBest { gameId = "y", score = 7 } },
                seenHints = new string[0]
            });

            var profile = new PlayerProfile(store);
            Assert.That(profile.GetBestScore("y"), Is.EqualTo(7));
            Assert.That(profile.GetBestScore("x", 2), Is.Zero);
            Assert.That(profile.SubmitScore("x", 5, 2), Is.True);

            var reopened = new PlayerProfile(store);
            Assert.That(reopened.GetBestScore("x", 2), Is.EqualTo(5));
            Assert.That(reopened.GetBestScore("y"), Is.EqualTo(7));
        }

        [Test]
        public void DamagedProfile_StartsFresh()
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(store.PathFor(PlayerProfile.SaveKey), "?????");
            LogAssert.Expect(LogType.Warning, new Regex("Ignored damaged save"));
            Assert.That(new PlayerProfile(store).SoundOn, Is.True);
        }

        [Serializable]
        private sealed class OldProfile
        {
            public OldBest[] bestScores;
            public string[] seenHints;
        }

        [Serializable]
        private sealed class OldBest
        {
            public string gameId;
            public int score;
        }
    }
}
