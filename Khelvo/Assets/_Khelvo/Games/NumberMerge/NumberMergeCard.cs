using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>What the lobby says about Number Merge.</summary>
    [CreateAssetMenu(fileName = "NumberMergeCard", menuName = "Khelvo/Cards/Number Merge")]
    public sealed class NumberMergeCard : GameCardReader
    {
        public override GameCardInfo Read(GameSaveSlot save, int bestScore)
        {
            bool hasGame = save.TryLoad(NumberMergeGame.SaveVersion, out NumberMergeState state, NumberMergeRules.IsValid);

            // A board that was only opened, or that has no moves left, is not worth continuing.
            bool canContinue = hasGame && state.score > 0
                && !new NumberMergeRules(new SystemRandomSource(), state).IsGameOver;
            return GameCardInfo.ForScore(bestScore,
                canContinue ? $"Score {GameCardInfo.Number(state.score)}" : null);
        }
    }
}
