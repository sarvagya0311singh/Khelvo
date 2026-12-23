using System;
using UnityEngine;

namespace Khelvo.Core
{
    /// <summary>
    /// The contract every game follows. The app calls the public methods; a game fills in the
    /// protected "On..." methods and calls <see cref="SetScore"/> and <see cref="Finish"/>.
    /// </summary>
    public abstract class MiniGame : MonoBehaviour
    {
        public event Action<int> ScoreChanged;
        public event Action StatusChanged;
        public event Action<GameResult> Finished;

        public GameState State { get; private set; } = GameState.NotStarted;
        public int Score { get; private set; }

        /// <summary>Time spent playing, not counting pauses. A game sets it when it loads a save.</summary>
        public float PlaySeconds { get; protected set; }

        /// <summary>If not null, the pause menu asks this question before restarting.</summary>
        public virtual string RestartWarning => null;

        /// <summary>The words in the middle of the top bar, or null to show the app's own.</summary>
        public string Status { get; private set; }
        public string SmallStatus { get; private set; }

        protected GameContext Context { get; private set; }

        public void StartGame(GameContext context)
        {
            if (State != GameState.NotStarted)
            {
                throw new InvalidOperationException("This game has already started.");
            }

            Context = context ?? throw new ArgumentNullException(nameof(context));
            State = GameState.Running;
            OnStartGame();
        }

        public void PauseGame()
        {
            if (State != GameState.Running)
            {
                return;
            }

            State = GameState.Paused;
            OnPauseGame();
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused)
            {
                return;
            }

            State = GameState.Running;
            OnResumeGame();
        }

        /// <summary>Throws away the current match and starts a new one.</summary>
        public void RestartGame()
        {
            if (State == GameState.NotStarted)
            {
                return;
            }

            PlaySeconds = 0f;
            State = GameState.Running;
            SetScore(0);
            OnRestartGame();
        }

        /// <summary>Called before going Home. An unfinished match should be saved here.</summary>
        public void QuitGame()
        {
            if (State == GameState.NotStarted)
            {
                return;
            }

            OnQuitGame();
            State = GameState.NotStarted;
        }

        /// <summary>
        /// The back button was pressed while playing. Return true if the game used it, for example
        /// to close its own message. Return false to let the app pause the game.
        /// </summary>
        public virtual bool HandleBack() => false;

        protected abstract void OnStartGame();
        protected abstract void OnRestartGame();

        protected virtual void OnPauseGame()
        {
        }

        protected virtual void OnResumeGame()
        {
        }

        protected virtual void OnQuitGame()
        {
        }

        /// <summary>Runs every frame while playing. Use this instead of Unity's Update.</summary>
        protected virtual void OnTick()
        {
        }

        protected void SetScore(int score)
        {
            Score = score;
            ScoreChanged?.Invoke(score);
        }

        /// <summary>
        /// Puts the game's own words in the top bar, such as "5 - 3" over "You vs CPU". Without this, or
        /// with null, the bar shows score and best for a solo game, and the name for a CPU game.
        /// </summary>
        protected void SetStatus(string status, string smallStatus)
        {
            Status = status;
            SmallStatus = smallStatus;
            StatusChanged?.Invoke();
        }

        /// <param name="details">Optional lines for the result screen, shown instead of score and best.</param>
        protected void Finish(GameOutcome outcome, string details = null) =>
            Finish(new GameResult(Score, outcome, PlaySeconds, details));

        /// <summary>Finishes with the game's own words on the whole result screen.</summary>
        protected void Finish(GameOutcome outcome, ResultWords words) =>
            Finish(new GameResult(Score, outcome, PlaySeconds, null, words));

        private void Finish(GameResult result)
        {
            if (State != GameState.Running)
            {
                return;
            }

            State = GameState.Finished;
            Finished?.Invoke(result);
        }

        private void Update()
        {
            if (State != GameState.Running)
            {
                return;
            }

            PlaySeconds += Time.unscaledDeltaTime;
            OnTick();
        }
    }
}
