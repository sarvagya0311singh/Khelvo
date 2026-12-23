using UnityEngine;

namespace Khelvo.Core
{
    /// <summary>
    /// Reads one game's save for the lobby, without opening the game. Each game makes its own kind and
    /// puts it in its definition. It must only read, never change the save.
    /// </summary>
    public abstract class GameCardReader : ScriptableObject
    {
        /// <param name="bestScore">The best score kept by the app.</param>
        public abstract GameCardInfo Read(GameSaveSlot save, int bestScore);
    }
}
