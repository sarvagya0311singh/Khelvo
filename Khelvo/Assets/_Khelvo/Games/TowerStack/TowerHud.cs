using System;
using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.TowerStack
{
    /// <summary>The words over the game: the four values, "PERFECT", the countdown and the start screen.</summary>
    public sealed class TowerHud : MonoBehaviour
    {
        // The spec's sizes are for a phone 375 wide. Our screens are 1080 wide.
        private const float UnitsPerSpecPixel = 1080f / 375f;

        [SerializeField] private TowerStackSettings settings;
        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private GameObject runChips;
        [SerializeField] private TMP_Text heightText;
        [SerializeField] private TMP_Text streakText;
        [SerializeField] private Image streakChip;
        [SerializeField] private Sprite normalChip;
        [SerializeField] private Sprite hotChip;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text bestText;
        [SerializeField] private TMP_Text perfectText;
        [SerializeField] private TMP_Text countdownText;
        [SerializeField] private GameObject startScreen;
        [SerializeField] private Button startButton;

        private Vector2 perfectPlace;
        private float perfectSeconds;
        private int shownCountdown;

        public event Action StartPressed;

        public void ShowProgress(TowerRules rules, int bestScore)
        {
            heightText.text = rules.Height.ToString();
            scoreText.text = rules.Score.ToString();
            bestText.text = bestScore.ToString();
            streakText.text = SkyWords.Streak(rules.Streak);
            bool isHot = rules.Streak >= settings.Rules.perfectsToGrow;
            streakChip.sprite = isHot ? hotChip : normalChip;
            streakText.color = isHot ? theme.GetColor(ThemeColor.Accent)
                : rules.Streak > 0 ? settings.GoodColor : theme.GetColor(ThemeColor.Text);
        }

        public void ShowPerfect(int streak)
        {
            perfectText.text = SkyWords.Perfect(streak);
            perfectSeconds = 0f;
            perfectText.gameObject.SetActive(true);
            PlacePerfect();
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

        /// <summary>The start screen hides height and streak, because no game is running yet.</summary>
        public void ShowStartScreen(bool isShown)
        {
            startScreen.SetActive(isShown);
            runChips.SetActive(!isShown);
        }

        /// <summary>Keeps the start screen's words from showing through the pause menu.</summary>
        public void HideForPause() => startScreen.SetActive(false);

        public void Tick(float seconds)
        {
            if (!perfectText.gameObject.activeSelf)
            {
                return;
            }

            perfectSeconds += seconds;
            if (perfectSeconds >= PerfectMotion.Seconds)
            {
                perfectText.gameObject.SetActive(false);
                return;
            }

            PlacePerfect();
        }

        private void Awake()
        {
            perfectPlace = perfectText.rectTransform.anchoredPosition;
            perfectText.gameObject.SetActive(false);
            countdownText.gameObject.SetActive(false);
            startScreen.SetActive(false);
            startButton.onClick.AddListener(() => StartPressed?.Invoke());
        }

        private void PlacePerfect()
        {
            (float opacity, float height, float size) = PerfectMotion.At(perfectSeconds);
            perfectText.alpha = opacity;
            perfectText.rectTransform.anchoredPosition = perfectPlace + Vector2.up * (height * UnitsPerSpecPixel);
            perfectText.rectTransform.localScale = Vector3.one * size;
        }
    }
}
