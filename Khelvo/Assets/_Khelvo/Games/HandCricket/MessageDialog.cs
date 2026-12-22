using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.HandCricket
{
    /// <summary>A message with one or two buttons. Used for the hint, the toss and the innings break.</summary>
    public sealed class MessageDialog : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private Button firstButton;
        [SerializeField] private TMP_Text firstLabel;
        [SerializeField] private Button secondButton;
        [SerializeField] private TMP_Text secondLabel;

        private Action firstAction;
        private Action secondAction;

        public bool HasOneButton => gameObject.activeSelf && secondAction == null;

        public void Show(string title, string body, string first, Action onFirst,
            string second = null, Action onSecond = null)
        {
            // Turning it off and on again restarts its TapGuard.
            gameObject.SetActive(false);
            titleText.text = title;
            bodyText.text = body;
            firstLabel.text = first;
            firstAction = onFirst;
            secondLabel.text = second;
            secondAction = onSecond;
            secondButton.gameObject.SetActive(onSecond != null);
            gameObject.SetActive(true);
        }

        public void Close() => gameObject.SetActive(false);

        public void PressFirst() => Press(firstAction);

        private void Awake()
        {
            firstButton.onClick.AddListener(PressFirst);
            secondButton.onClick.AddListener(() => Press(secondAction));
        }

        private void Press(Action action)
        {
            Close();
            action();
        }
    }
}
