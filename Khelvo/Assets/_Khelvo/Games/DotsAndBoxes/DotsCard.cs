using System.Linq;
using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>What the lobby says about Dots and Boxes.</summary>
    [CreateAssetMenu(fileName = "DotsCard", menuName = "Khelvo/Cards/Dots and Boxes")]
    public sealed class DotsCard : GameCardReader
    {
        public override GameCardInfo Read(GameSaveSlot save, int bestScore)
        {
            DotsRecord record = DotsSave.Load(save, new SystemRandomSource(), out DotsSession session).record;
            int wins = record.wins.Sum();
            string unfinished = session == null ? null
                : $"You {session.Match.ScoreOf(Side.Player)}, CPU {session.Match.ScoreOf(Side.Cpu)}";
            return GameCardInfo.ForWins(wins, wins + record.losses.Sum() + record.draws.Sum(), unfinished);
        }
    }
}
