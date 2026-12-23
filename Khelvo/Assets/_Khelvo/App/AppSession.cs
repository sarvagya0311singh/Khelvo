using Khelvo.Core;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Khelvo.App
{
    /// <summary>Things that must survive when one scene closes and another opens.</summary>
    [AutoStaticsCleanup]
    public static partial class AppSession
    {
        private static SaveStore saves;
        private static PlayerProfile profile;
        private static IHaptics haptics;

        /// <summary>The game the player picked on Home.</summary>
        public static GameDefinition SelectedGame { get; set; }

        /// <summary>Used by games against the CPU. There is no screen to choose it yet.</summary>
        public static CpuDifficulty SelectedDifficulty { get; set; } = CpuDifficulty.Medium;

        public static PlayerProfile Profile
        {
            get
            {
                if (profile == null)
                {
                    profile = new PlayerProfile(Saves);
                    haptics = new AndroidHaptics(profile);
                    profile.SettingsChanged += ApplySound;
                    ApplySound();
                }

                return profile;
            }
        }

        private static SaveStore Saves =>
            saves ??= new SaveStore(System.IO.Path.Combine(Application.persistentDataPath, "saves"));

        public static GameContext CreateContext(GameDefinition game)
        {
            PlayerProfile player = Profile;
            return new GameContext(game.Id, Saves, player, haptics, SelectedDifficulty);
        }

        /// <summary>The player's progress in a game, for the lobby.</summary>
        public static GameCardInfo ReadCard(GameDefinition game) => game.CardReader.Read(
            new GameSaveSlot(Saves, game.Id), Profile.GetBestScore(game.Id, game.RecordsVersion));

        private static void ApplySound() => AudioListener.volume = profile.SoundOn ? 1f : 0f;
    }
}
