using System;

namespace Khelvo.Core
{
    /// <summary>The save file for one game's unfinished match.</summary>
    public sealed class GameSaveSlot
    {
        private readonly SaveStore store;
        private readonly string key;

        public GameSaveSlot(SaveStore store, string gameId)
        {
            this.store = store ?? throw new ArgumentNullException(nameof(store));
            key = $"game-{gameId}";
        }

        /// <param name="version">The game's current save version. Raise it when the saved fields change.</param>
        /// <param name="isValid">Checks the loaded data. Data that fails is treated as damaged.</param>
        /// <param name="upgrade">Turns old JSON of the given version into the next version's JSON.</param>
        public bool TryLoad<T>(int version, out T data, Func<T, bool> isValid = null,
            Func<int, string, string> upgrade = null) where T : class =>
            store.TryLoad(key, version, out data, isValid, upgrade);

        public bool Write<T>(int version, T data) where T : class => store.Write(key, version, data);

        public void Clear() => store.Delete(key);
    }
}
