using System.Linq;
using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.HandCricket
{
    /// <summary>What the lobby says about Hand Cricket.</summary>
    [CreateAssetMenu(fileName = "HandCricketCard", menuName = "Khelvo/Cards/Hand Cricket")]
    public sealed class HandCricketCard : GameCardReader
    {
        public override GameCardInfo Read(GameSaveSlot save, int bestScore)
        {
            HandCricketRecord record = HandCricketSave.Load(save, new SystemRandomSource(),
                out HandCricketSession session).record;
            int wins = record.wins.Sum();
            bool canContinue = session != null && !session.Match.IsOver;
            return GameCardInfo.ForWins(wins, wins + record.losses.Sum() + record.draws.Sum(),
                canContinue ? HandCricketText.Unfinished(session.Match) : null);
        }
    }
}
