using System;

namespace Khelvo.Core
{
    /// <summary>Everything the app hands to a game when it starts.</summary>
    public sealed class GameContext
    {
        private readonly PlayerProfile profile;
        private readonly string gameId;

        public GameContext(string gameId, SaveStore saves, PlayerProfile profile, IHaptics haptics,
            CpuDifficulty difficulty = CpuDifficulty.Medium)
        {
            this.gameId = gameId;
            this.profile = profile ?? throw new ArgumentNullException(nameof(profile));
            Haptics = haptics ?? throw new ArgumentNullException(nameof(haptics));
            Save = new GameSaveSlot(saves, gameId);
            Difficulty = difficulty;
        }

        /// <summary>Where this game keeps its unfinished match.</summary>
        public GameSaveSlot Save { get; }

        /// <summary>Short vibrations. Already respects the player's vibration setting.</summary>
        public IHaptics Haptics { get; }

        public CpuDifficulty Difficulty { get; }

        public bool HasSeenHint => profile.HasSeenHint(gameId);

        public void MarkHintSeen() => profile.MarkHintSeen(gameId);
    }
}
