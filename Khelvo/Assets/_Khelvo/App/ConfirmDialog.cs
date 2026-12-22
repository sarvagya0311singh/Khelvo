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

        private Action confirmed;

        public bool IsOpen => gameObject.activeSelf;

        public void Ask(string message, Action onConfirmed)
        {
            messageText.text = message;
            confirmed = onConfirmed;
            gameObject.SetActive(true);
        }

        public void Close() => gameObject.SetActive(false);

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
