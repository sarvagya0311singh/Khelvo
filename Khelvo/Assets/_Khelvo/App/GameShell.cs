using System;
using System.Collections;
using Khelvo.Core;
using TMPro;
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
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text bestText;
        [SerializeField] private Button pauseButton;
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
            pauseButton.onClick.AddListener(Pause);
            resumeButton.onClick.AddListener(Resume);
            restartButton.onClick.AddListener(() => AskFirst(game.RestartWarning, Restart));
            homeButton.onClick.AddListener(() => AskFirst(game.HomeWarning, GoHome));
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
            ShowScore(0);
            yield return SceneManager.LoadSceneAsync(definition.SceneName, LoadSceneMode.Additive);

            Scene gameScene = SceneManager.GetSceneByName(definition.SceneName);
            SceneManager.SetActiveScene(gameScene);
            game = FindGame(gameScene);
            game.ScoreChanged += ShowScore;
            game.Finished += OnFinished;
            game.StartGame(AppSession.CreateContext(definition));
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
            scoreText.gameObject.SetActive(!definition.ShowsOwnScore);
            bestText.gameObject.SetActive(!definition.ShowsOwnScore);
            if (definition.Theme == null)
            {
                return;
            }

            foreach (ThemedGraphic graphic in GetComponentsInChildren<ThemedGraphic>(true))
            {
                graphic.Use(definition.Theme);
            }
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
            if (isLeaving)
            {
                return;
            }

            isLeaving = true;
            SaveBestScore();
            game.QuitGame();
            SceneManager.LoadScene(SceneNames.Home);
        }

        private void OnFinished(GameResult result)
        {
            SaveBestScore();
            resultScreen.Show(result, definition.Type, BestScore);
        }

        private void SaveBestScore() => 
            AppSession.Profile.SubmitScore(definition.Id, game.Score, definition.RecordsVersion);

        private void ShowScore(int score)
        {
            scoreText.text = score.ToString();
            bestText.text = $"Best {Mathf.Max(score, BestScore)}";
        }
    }
}
