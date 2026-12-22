using System;
using Khelvo.Core;

namespace Khelvo.Games.TowerStack
{
    /// <summary>Everything Tower Stack saves: the all-time records and the unfinished game.</summary>
    [Serializable]
    public sealed class TowerSave
    {
        public const int Version = 1;

        public int bestHeight;
        public int bestPerfectStreak;
        public bool hasGame;
        public TowerState game;

        /// <summary>Loads the save, or starts a fresh one. If only the game is damaged, the records are kept.</summary>
        public static TowerSave Load(GameSaveSlot slot, TowerSettings settings, out TowerRules rules)
        {
            rules = null;
            if (!slot.TryLoad(Version, out TowerSave save, loaded => loaded.IsValid))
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
        public void Record(TowerRules rules, int bestHeightBefore, float playSeconds)
        {
            bestHeight = Math.Max(bestHeight, rules.Height);
            bestPerfectStreak = Math.Max(bestPerfectStreak, rules.BestPerfectStreak);
            hasGame = !rules.IsOver && rules.Height > 0;
            game = hasGame ? rules.ToState(bestHeightBefore, playSeconds) : null;
        }

        private bool IsValid => bestHeight >= 0 && bestPerfectStreak >= 0;
    }
}
