using System;
using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>The screen shown when any game ends.</summary>
    public sealed class ResultScreen : MonoBehaviour
    {
        [SerializeField, Tooltip("Shown only for a game with its own words.")] private TMP_Text smallLineText;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text bestText;
        [SerializeField] private TMP_Text detailsText;
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private Button playAgainButton;
        [SerializeField] private TMP_Text playAgainText;
        [SerializeField] private Button homeButton;

        public event Action PlayAgain;
        public event Action GoHome;

        public void Show(GameResult result, GameType type, int bestScore)
        {
            ResultWords words = result.Words;
            string details = words != null ? words.Body : result.Details;
            smallLineText.gameObject.SetActive(words != null);
            timeText.gameObject.SetActive(words == null);
            if (words != null)
            {
                smallLineText.text = words.SmallLine;
                playAgainText.text = words.PlayAgain;
            }

            titleText.text = words != null ? words.Title : ResultText.Title(result.Outcome, type);
            scoreText.text = $"Score {result.Score}";
            bestText.text = $"Best {bestScore}";

            bool hasDetails = !string.IsNullOrEmpty(details);
            detailsText.text = details;
            detailsText.gameObject.SetActive(hasDetails);
            scoreText.gameObject.SetActive(!hasDetails);
            bestText.gameObject.SetActive(!hasDetails);

            timeText.text = $"Time {ResultText.Time(result.PlaySeconds)}";
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Awake()
        {
            playAgainButton.onClick.AddListener(() => PlayAgain?.Invoke());
            homeButton.onClick.AddListener(() => GoHome?.Invoke());
        }
    }
}
