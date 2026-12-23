using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>Shows who made the fonts and their licence. The words are in Settings/Credits.txt.</summary>
    public sealed class CreditsPanel : MonoBehaviour
    {
        [SerializeField] private TextAsset credits;
        [SerializeField] private TMP_Text creditsText;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private Button closeButton;

        public bool IsOpen => gameObject.activeSelf;

        public void Open()
        {
            creditsText.text = credits.text;
            gameObject.SetActive(true);
            scroll.verticalNormalizedPosition = 1f;
        }

        public void Close() => gameObject.SetActive(false);

        private void Awake() => closeButton.onClick.AddListener(Close);
    }
}
