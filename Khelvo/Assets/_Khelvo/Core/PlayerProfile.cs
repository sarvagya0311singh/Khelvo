using System;
using System.Collections.Generic;

namespace Khelvo.Core
{
    /// <summary>The player's settings, best scores and seen hints. Every change is saved at once.</summary>
    public sealed class PlayerProfile
    {
        public const string SaveKey = "profile";
        public const int SaveVersion = 1;

        private readonly SaveStore store;
        private readonly ProfileData data;

        public PlayerProfile(SaveStore store)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            if (!store.TryLoad(SaveKey, SaveVersion, out data, IsValid))
            {
                data = new ProfileData();
            }
        }

        public event Action SettingsChanged;

        public bool SoundOn
        {
            get => data.soundOn;
            set => SetSetting(ref data.soundOn, value);
        }

        public bool VibrationOn
        {
            get => data.vibrationOn;
            set => SetSetting(ref data.vibrationOn, value);
        }

        /// <param name="recordsVersion">A best score made under older rules does not count.</param>
        public int GetBestScore(string gameId, int recordsVersion = 1)
        {
            BestScore best = FindBest(gameId);
            return best != null && best.recordsVersion == recordsVersion ? best.score : 0;
        }

        /// <summary>Saves the score if it beats the best one. Returns true if it did.</summary>
        public bool SubmitScore(string gameId, int score, int recordsVersion = 1)
        {
            if (score <= GetBestScore(gameId, recordsVersion))
            {
                return false;
            }

            BestScore best = FindBest(gameId);
            if (best == null)
            {
                best = new BestScore { gameId = gameId };
                data.bestScores.Add(best);
            }

            best.score = score;
            best.recordsVersion = recordsVersion;
            Save();
            return true;
        }

        /// <summary>The games the player has opened, the latest first.</summary>
        public IReadOnlyList<string> RecentGames => data.recentGames;

        public void MarkOpened(string gameId)
        {
            if (data.recentGames.Count > 0 && data.recentGames[0] == gameId)
            {
                return;
            }

            data.recentGames.Remove(gameId);
            data.recentGames.Insert(0, gameId);
            Save();
        }

        public bool HasSeenHint(string gameId) => data.seenHints.Contains(gameId);

        public void MarkHintSeen(string gameId)
        {
            if (!HasSeenHint(gameId))
            {
                data.seenHints.Add(gameId);
                Save();
            }
        }

        private static bool IsValid(ProfileData loaded) =>
            loaded.bestScores != null && loaded.seenHints != null && loaded.recentGames != null
            && loaded.bestScores.TrueForAll(best => best != null && best.score >= 0);

        private BestScore FindBest(string gameId) => data.bestScores.Find(best => best.gameId == gameId);

        private void SetSetting(ref bool setting, bool value)
        {
            if (setting == value)
            {
                return;
            }

            setting = value;
            Save();
            SettingsChanged?.Invoke();
        }

        private void Save() => store.Write(SaveKey, SaveVersion, data);

        [Serializable]
        private sealed class ProfileData
        {
            public bool soundOn = true;
            public bool vibrationOn = true;
            public List<BestScore> bestScores = new List<BestScore>();
            public List<string> seenHints = new List<string>();
            public List<string> recentGames = new List<string>();
        }

        [Serializable]
        private sealed class BestScore
        {
            public string gameId;
            public int score;

            // Profiles saved before this field existed keep the value 1.
            public int recordsVersion = 1;
        }
    }
}
