using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>
    /// The bar at the top of every game: back to the lobby, the game's score or status, and pause.
    /// It also catches touches, so a tap on the bar never makes a move. New buttons go next to the old
    /// ones and line up by themselves.
    /// </summary>
    public sealed class GameTopBar : MonoBehaviour
    {
        [SerializeField] private Button homeButton;
        [SerializeField] private Button pauseButton;
        [SerializeField] private TMP_Text mainText;
        [SerializeField] private TMP_Text smallText;
        [SerializeField, Tooltip("Everything that takes the game's own colour.")] private Graphic[] accented;

        public event Action HomePressed;
        public event Action PausePressed;

        public void SetAccent(Color color)
        {
            foreach (Graphic graphic in accented)
            {
                graphic.color = color;
            }
        }

        public void Show(string main, string small)
        {
            mainText.text = main;
            smallText.text = small;
        }

        private void Awake()
        {
            homeButton.onClick.AddListener(() => HomePressed?.Invoke());
            pauseButton.onClick.AddListener(() => PausePressed?.Invoke());
        }
    }
}
