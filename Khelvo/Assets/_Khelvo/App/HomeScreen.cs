using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>Shows a card for each game in the catalogue, plus settings and the exit question.</summary>
    public sealed class HomeScreen : MonoBehaviour
    {
        [SerializeField] private GameCatalogue catalogue;
        [SerializeField] private GameCard cardPrefab;
        [SerializeField] private RectTransform cardList;
        [SerializeField] private TMP_Text versionText;
        [SerializeField] private Button settingsButton;
        [SerializeField] private SettingsPanel settingsPanel;
        [SerializeField] private GameObject exitDialog;
        [SerializeField] private Button exitButton;
        [SerializeField] private Button stayButton;

        private bool isOpeningGame;

        private void Awake()
        {
            versionText.text = $"v{Application.version}";
            settingsPanel.Close();
            exitDialog.SetActive(false);

            settingsButton.onClick.AddListener(settingsPanel.Open);
            exitButton.onClick.AddListener(Application.Quit);
            stayButton.onClick.AddListener(() => exitDialog.SetActive(false));

            foreach (GameDefinition game in catalogue.Games)
            {
                GameDefinition chosen = game;
                GameCard card = Instantiate(cardPrefab, cardList);
                card.Show(game, AppSession.Profile.GetBestScore(game.Id, game.RecordsVersion), () => OpenGame(chosen));
            }
        }

        private void Update()
        {
            if (!BackInput.WasPressed)
            {
                return;
            }

            if (settingsPanel.IsOpen)
            {
                settingsPanel.GoBack();
            }
            else
            {
                exitDialog.SetActive(!exitDialog.activeSelf);
            }
        }

        private void OpenGame(GameDefinition game)
        {
            if (isOpeningGame)
            {
                return;
            }

            isOpeningGame = true;
            AppSession.SelectedGame = game;
            SceneManager.LoadScene(SceneNames.GameShell);
        }
    }
}
