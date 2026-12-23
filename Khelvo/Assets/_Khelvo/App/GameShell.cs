using System;
using System.Collections;
using Khelvo.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>
    /// Loads the chosen game's scene next to this one and gives it the shared top bar, pause menu
    /// and result screen. It knows only the MiniGame contract, never a particular game.
    /// </summary>
    public sealed class GameShell : MonoBehaviour
    {
        [SerializeField] private GameTopBar topBar;
        [SerializeField] private ScreenFade fade;
        [SerializeField] private GameObject pauseMenu;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button homeButton;
        [SerializeField] private ConfirmDialog confirmDialog;
        [SerializeField] private ResultScreen resultScreen;

        private GameDefinition definition;
        private MiniGame game;
        private bool isLeaving;

        private int BestScore => AppSession.Profile.GetBestScore(definition.Id, definition.RecordsVersion);

        private IEnumerator Start()
        {
            pauseMenu.SetActive(false);
            confirmDialog.Close();
            resultScreen.Hide();
            topBar.PausePressed += Pause;
            topBar.HomePressed += GoHome;
            resumeButton.onClick.AddListener(Resume);
            restartButton.onClick.AddListener(() => AskFirst(game.RestartWarning, Restart));
            homeButton.onClick.AddListener(GoHome);
            resultScreen.PlayAgain += Restart;
            resultScreen.GoHome += GoHome;

            definition = AppSession.SelectedGame;
            if (definition == null)
            {
                // This scene was opened on its own in the Editor, so there is no game to show.
                SceneManager.LoadScene(SceneNames.Home);
                yield break;
            }

            ApplyLook();
            ShowStatus();
            yield return SceneManager.LoadSceneAsync(definition.SceneName, LoadSceneMode.Additive);

            Scene gameScene = SceneManager.GetSceneByName(definition.SceneName);
            SceneManager.SetActiveScene(gameScene);
            game = FindGame(gameScene);
            game.ScoreChanged += _ => ShowStatus();
            game.StatusChanged += ShowStatus;
            game.Finished += OnFinished;
            game.StartGame(AppSession.CreateContext(definition));
            fade.Open();
        }

        private void Update()
        {
            if (game == null || isLeaving || !BackInput.WasPressed)
            {
                return;
            }

            if (confirmDialog.IsOpen)
            {
                confirmDialog.Close();
                return;
            }

            switch (game.State)
            {
                case GameState.Running:
                    if (!game.HandleBack())
                    {
                        Pause();
                    }

                    break;
                case GameState.Paused:
                    Resume();
                    break;
                case GameState.Finished:
                    GoHome();
                    break;
            }
        }

        // Android calls this when the player leaves the app or locks the phone.
        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused && game != null)
            {
                SaveBestScore();
                Pause();
            }
        }

        // Only this game's visit changes: the scene is loaded fresh for the next game.
        private void ApplyLook()
        {
            if (definition.Theme != null)
            {
                foreach (ThemedGraphic graphic in GetComponentsInChildren<ThemedGraphic>(true))
                {
                    graphic.Use(definition.Theme);
                }
            }

            topBar.SetAccent(definition.AccentColor);
        }

        private static MiniGame FindGame(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                MiniGame found = root.GetComponentInChildren<MiniGame>();
                if (found != null)
                {
                    return found;
                }
            }

            throw new MissingComponentException($"Scene '{scene.name}' has no MiniGame.");
        }

        private void Pause()
        {
            if (game == null || game.State != GameState.Running)
            {
                return;
            }

            game.PauseGame();
            pauseMenu.SetActive(true);
        }

        private void AskFirst(string warning, Action action)
        {
            if (string.IsNullOrEmpty(warning))
            {
                action();
            }
            else
            {
                confirmDialog.Ask(warning, action);
            }
        }

        private void Resume()
        {
            pauseMenu.SetActive(false);
            game.ResumeGame();
        }

        private void Restart()
        {
            SaveBestScore();
            pauseMenu.SetActive(false);
            resultScreen.Hide();
            game.RestartGame();
        }

        private void GoHome()
        {
            if (isLeaving || game == null)
            {
                return;
            }

            isLeaving = true;
            SaveBestScore();
            game.QuitGame();
            fade.Close(() => SceneManager.LoadScene(SceneNames.Home));
        }

        private void OnFinished(GameResult result)
        {
            SaveBestScore();
            resultScreen.Show(result, definition.Type, BestScore);
        }

        private void SaveBestScore() => 
            AppSession.Profile.SubmitScore(definition.Id, game.Score, definition.RecordsVersion);

        private void ShowStatus()
        {
            if (game != null && game.Status != null)
            {
                topBar.Show(game.Status, game.SmallStatus);
            }
            else if (definition.Type == GameType.VsCpu)
            {
                topBar.Show(definition.DisplayName, "vs CPU");
            }
            else
            {
                int score = game != null ? game.Score : 0;
                topBar.Show(GameCardInfo.Number(score), $"Best {GameCardInfo.Number(Mathf.Max(score, BestScore))}");
            }
        }
    }
}
