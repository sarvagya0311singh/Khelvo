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
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text bestText;
        [SerializeField] private TMP_Text timeText;
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button homeButton;

        public event Action PlayAgain;
        public event Action GoHome;

        public void Show(GameResult result, GameType type, int bestScore)
        {
            titleText.text = ResultText.Title(result.Outcome, type);
            scoreText.text = $"Score {result.Score}";
            bestText.text = $"Best {bestScore}";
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
