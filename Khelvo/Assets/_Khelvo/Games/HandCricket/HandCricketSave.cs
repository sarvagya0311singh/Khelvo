using System;
using Khelvo.Core;

namespace Khelvo.Games.HandCricket
{
    /// <summary>
    /// Everything Hand Cricket saves. The match and the record share one file, so a finished match is
    /// removed and counted in the same step.
    /// </summary>
    [Serializable]
    public sealed class HandCricketSave
    {
        public const int Version = 1;

        public int lastDifficulty = (int)CpuDifficulty.Medium;
        public int lastFormat = (int)MatchFormat.Quick;
        public HandCricketRecord record = new HandCricketRecord();
        public bool hasMatch;
        public MatchState match;

        /// <summary>
        /// Loads the save, or starts a fresh one. If only the match is damaged, the record is kept.
        /// </summary>
        public static HandCricketSave Load(GameSaveSlot slot, IRandomSource random, out HandCricketSession session)
        {
            session = null;
            if (!slot.TryLoad(Version, out HandCricketSave save, loaded => loaded.IsValid))
            {
                return new HandCricketSave();
            }

            if (save.hasMatch && !HandCricketSession.TryRestore(save.match, random, out session))
            {
                save.SetMatch(null, 0f);
            }

            return save;
        }

        public void SetMatch(HandCricketSession session, float playSeconds)
        {
            hasMatch = session != null;
            match = session?.ToState(playSeconds);
        }

        private bool IsValid => record != null && record.IsValid
            && Enum.IsDefined(typeof(CpuDifficulty), lastDifficulty)
            && Enum.IsDefined(typeof(MatchFormat), lastFormat);
    }
}
