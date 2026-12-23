using System.Collections.Generic;
using Khelvo.Core;

namespace Khelvo.App
{
    /// <summary>One game in the lobby, with the player's progress in it.</summary>
    public sealed class LobbyEntry
    {
        public LobbyEntry(GameDefinition game, GameCardInfo info)
        {
            Game = game;
            Info = info;
        }

        public GameDefinition Game { get; }
        public GameCardInfo Info { get; }

        /// <summary>
        /// The unfinished game that was played last, or null. Games played before the app remembered this
        /// come after the others, in the lobby's order.
        /// </summary>
        public static LobbyEntry FindToContinue(IReadOnlyList<LobbyEntry> entries, IReadOnlyList<string> recentIds)
        {
            LobbyEntry best = null;
            int bestPlace = int.MaxValue;
            foreach (LobbyEntry entry in entries)
            {
                if (!entry.Info.CanContinue)
                {
                    continue;
                }

                int place = PlaceOf(entry.Game.Id, recentIds);
                if (best == null || place < bestPlace)
                {
                    best = entry;
                    bestPlace = place;
                }
            }

            return best;
        }

        private static int PlaceOf(string id, IReadOnlyList<string> recentIds)
        {
            for (int i = 0; i < recentIds.Count; i++)
            {
                if (recentIds[i] == id)
                {
                    return i;
                }
            }

            return int.MaxValue;
        }
    }
}
