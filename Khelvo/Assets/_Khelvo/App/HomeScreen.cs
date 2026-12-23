using System.Collections.Generic;
using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>The lobby: a card for each game in the catalogue, the game to continue, settings and the exit question.</summary>
    public sealed class HomeScreen : MonoBehaviour
    {
        [SerializeField] private GameCatalogue catalogue;
        [SerializeField] private LobbyCard cardPrefab;
        [SerializeField] private RectTransform cardList;
        [SerializeField] private ContinueCard continueCard;
        [SerializeField] private TMP_Text versionText;
        [SerializeField] private Button settingsButton;
        [SerializeField] private SettingsPanel settingsPanel;
        [SerializeField] private GameObject exitDialog;
        [SerializeField] private Button exitButton;
        [SerializeField] private Button stayButton;
        [SerializeField] private ScreenFade fade;

        private bool isOpeningGame;

        // Not Awake, so that the theme has already coloured everything and the cards can add their own colour.
        private void Start()
        {
            versionText.text = $"v{Application.version}";
            settingsPanel.Close();
            exitDialog.SetActive(false);

            settingsButton.onClick.AddListener(settingsPanel.Open);
            exitButton.onClick.AddListener(Application.Quit);
            stayButton.onClick.AddListener(() => exitDialog.SetActive(false));

            var entries = new List<LobbyEntry>();
            foreach (GameDefinition game in catalogue.Games)
            {
                var entry = new LobbyEntry(game, AppSession.ReadCard(game));
                entries.Add(entry);
                Instantiate(cardPrefab, cardList).Show(entry, entries.Count, () => OpenGame(entry.Game));
            }

            LobbyEntry unfinished = LobbyEntry.FindToContinue(entries, AppSession.Profile.RecentGames);
            continueCard.Show(unfinished, () => OpenGame(unfinished.Game));
            fade.Open();
        }

        private void Update()
        {
            if (!BackInput.WasPressed || isOpeningGame)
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
            AppSession.Profile.MarkOpened(game.Id);
            fade.Close(() => SceneManager.LoadScene(SceneNames.GameShell));
        }
    }
}
