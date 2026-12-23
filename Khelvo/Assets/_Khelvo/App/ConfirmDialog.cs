using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>Asks "Are you sure?" before doing something.</summary>
    public sealed class ConfirmDialog : MonoBehaviour
    {
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button cancelButton;
        [SerializeField, Tooltip("The message below this one, so that its edges do not show.")] private GameObject hiddenBehind;

        private Action confirmed;

        public bool IsOpen => gameObject.activeSelf;

        public void Ask(string message, Action onConfirmed)
        {
            messageText.text = message;
            confirmed = onConfirmed;
            SetShown(true);
        }

        public void Close() => SetShown(false);

        private void SetShown(bool isShown)
        {
            gameObject.SetActive(isShown);
            hiddenBehind.SetActive(!isShown);
        }

        private void Awake()
        {
            cancelButton.onClick.AddListener(Close);
            yesButton.onClick.AddListener(() =>
            {
                Close();
                confirmed();
            });
        }
    }
}
