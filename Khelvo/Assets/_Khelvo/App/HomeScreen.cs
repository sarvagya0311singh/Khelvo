using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>Applies the shared theme to Home and shows the app version.</summary>
    public sealed class HomeScreen : MonoBehaviour
    {
        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text versionText;

        private void Awake()
        {
            background.color = theme.BackgroundColor;

            titleText.color = theme.TitleColor;
            titleText.fontSize = theme.TitleFontSize;

            versionText.color = theme.SecondaryTextColor;
            versionText.fontSize = theme.CaptionFontSize;
            versionText.text = $"v{Application.version}";
        }
    }
}
