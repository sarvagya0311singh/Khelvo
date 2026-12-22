using System;
using Khelvo.Core;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>
    /// Everything Dots and Boxes saves. The match and the record share one file, so a finished match is
    /// removed and counted in the same step.
    /// </summary>
    [Serializable]
    public sealed class DotsSave
    {
        public const int Version = 1;

        public int lastDifficulty = (int)CpuDifficulty.Easy;
        public int lastSize = (int)BoardSize.Normal;

        /// <summary>Who starts the next match.</summary>
        public int nextFirstTurn = (int)Side.Player;
        public DotsRecord record = new DotsRecord();
        public bool hasMatch;
        public DotsState match;

        /// <summary>Loads the save, or starts a fresh one. If only the match is damaged, the record is kept.</summary>
        public static DotsSave Load(GameSaveSlot slot, IRandomSource random, out DotsSession session)
        {
            session = null;
            if (!slot.TryLoad(Version, out DotsSave save, loaded => loaded.IsValid))
            {
                return new DotsSave();
            }

            if (save.hasMatch && !DotsSession.TryRestore(save.match, random, out session))
            {
                save.SetMatch(null, 0f);
            }

            return save;
        }

        /// <summary>Keeps an unfinished match. A finished one, or null, is never kept.</summary>
        public void SetMatch(DotsSession session, float playSeconds)
        {
            hasMatch = session != null && !session.Match.IsOver;
            match = hasMatch ? session.ToState(playSeconds) : null;
        }

        /// <summary>Counts a match and gives the other side the first turn next time.</summary>
        public void Count(DotsSession session, GameOutcome outcome)
        {
            record.Add(session.Difficulty, session.Match.Size, outcome);
            nextFirstTurn = (int)session.Match.FirstTurn.Other();
        }

        private bool IsValid => record != null && record.IsValid
            && Enum.IsDefined(typeof(CpuDifficulty), lastDifficulty)
            && Enum.IsDefined(typeof(BoardSize), lastSize)
            && Enum.IsDefined(typeof(Side), nextFirstTurn);
    }
}
