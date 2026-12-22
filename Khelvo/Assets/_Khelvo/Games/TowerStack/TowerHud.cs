using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.TowerStack
{
    /// <summary>The words over the game: height, streak, "Perfect!", countdown and the first-time hint.</summary>
    public sealed class TowerHud : MonoBehaviour
    {
        private const int SmallestStreakShown = 2;

        [SerializeField] private TMP_Text heightText;
        [SerializeField] private TMP_Text streakText;
        [SerializeField] private TMP_Text perfectText;
        [SerializeField] private TMP_Text countdownText;
        [SerializeField] private GameObject hintPanel;
        [SerializeField] private Button hintButton;

        private float perfectSecondsLeft;
        private int shownCountdown;

        public event Action HintClosed;

        public bool IsHintOpen => hintPanel.activeSelf;

        public void ShowProgress(int height, int perfectStreak)
        {
            heightText.text = height.ToString();
            bool isShown = perfectStreak >= SmallestStreakShown;
            streakText.gameObject.SetActive(isShown);
            if (isShown)
            {
                streakText.text = $"{perfectStreak} perfect in a row";
            }
        }

        public void ShowPerfect(float seconds)
        {
            perfectSecondsLeft = seconds;
            perfectText.gameObject.SetActive(true);
        }

        /// <summary>Shows the number, or nothing for 0.</summary>
        public void ShowCountdown(int number)
        {
            if (number == shownCountdown)
            {
                return;
            }

            shownCountdown = number;
            countdownText.gameObject.SetActive(number > 0);
            countdownText.text = number.ToString();
        }

        public void ClearMessages()
        {
            perfectText.gameObject.SetActive(false);
            ShowCountdown(0);
        }

        public void OpenHint() => hintPanel.SetActive(true);

        public void CloseHint()
        {
            hintPanel.SetActive(false);
            HintClosed?.Invoke();
        }

        public void Tick(float seconds)
        {
            if (!perfectText.gameObject.activeSelf)
            {
                return;
            }

            perfectSecondsLeft -= seconds;
            if (perfectSecondsLeft <= 0f)
            {
                perfectText.gameObject.SetActive(false);
            }
        }

        private void Awake()
        {
            hintPanel.SetActive(false);
            countdownText.gameObject.SetActive(false);
            perfectText.gameObject.SetActive(false);
            hintButton.onClick.AddListener(CloseHint);
        }
    }
}
