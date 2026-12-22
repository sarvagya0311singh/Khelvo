using System;
using Khelvo.Core;

namespace Khelvo.Games.TowerStack
{
    /// <summary>Everything Sky Stack saves: the all-time records and the unfinished game.</summary>
    [Serializable]
    public sealed class TowerSave
    {
        /// <summary>Version 1 was the old 2D Tower Stack. Its rules were different.</summary>
        public const int Version = 2;

        public int bestScore;
        public int bestHeight;
        public int bestStreak;
        public bool hasGame;
        public TowerState game;

        private bool IsValid => bestScore >= 0 && bestHeight >= 0 && bestStreak >= 0;

        /// <summary>Loads the save, or starts a fresh one. If only the game is damaged, the records are kept.</summary>
        public static TowerSave Load(GameSaveSlot slot, TowerSettings settings, out TowerRules rules)
        {
            rules = null;
            if (!slot.TryLoad(Version, out TowerSave save, loaded => loaded.IsValid, Upgrade))
            {
                return new TowerSave();
            }

            if (save.hasGame && !TowerRules.TryRestore(settings, save.game, out rules))
            {
                save.hasGame = false;
                save.game = null;
            }

            return save;
        }

        /// <summary>Updates the records and the saved game. A game that has ended is never kept.</summary>
        public void Record(TowerRules rules, int bestScoreBefore, float playSeconds)
        {
            bestScore = Math.Max(bestScore, rules.Score);
            bestHeight = Math.Max(bestHeight, rules.Height);
            bestStreak = Math.Max(bestStreak, rules.BestStreak);
            hasGame = !rules.IsOver && rules.Height > 0;
            game = hasGame ? rules.ToState(bestScoreBefore, playSeconds) : null;
        }

        // Old records and games cannot be compared with the new rules, so everything starts again.
        private static string Upgrade(int oldVersion, string oldJson) => "{}";
    }
}
