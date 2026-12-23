using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>What the lobby says about Sky Stack.</summary>
    [CreateAssetMenu(fileName = "TowerCard", menuName = "Khelvo/Cards/Sky Stack")]
    public sealed class TowerCard : GameCardReader
    {
        [SerializeField] private TowerStackSettings settings;

        public override GameCardInfo Read(GameSaveSlot save, int bestScore)
        {
            TowerSave.Load(save, settings.Rules, out TowerRules rules);
            return GameCardInfo.ForScore(bestScore,
                rules == null ? null : $"Height {rules.Height}, score {GameCardInfo.Number(rules.Score)}");
        }
    }
}
