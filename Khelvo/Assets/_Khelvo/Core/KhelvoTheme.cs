using UnityEngine;

namespace Khelvo.Core
{
    /// <summary>The one place for shared colours and font sizes.</summary>
    [CreateAssetMenu(fileName = "KhelvoTheme", menuName = "Khelvo/Theme")]
    public sealed class KhelvoTheme : ScriptableObject
    {
        [Header("Colours")]
        [SerializeField] private Color backgroundColor = new Color32(0x1B, 0x1F, 0x3B, 0xFF);
        [SerializeField] private Color titleColor = Color.white;
        [SerializeField] private Color secondaryTextColor = new Color32(0xB8, 0xBE, 0xDD, 0xFF);

        [Header("Font sizes (at 1080 x 1920)")]
        [SerializeField, Min(1f)] private float titleFontSize = 160f;
        [SerializeField, Min(1f)] private float captionFontSize = 40f;

        public Color BackgroundColor => backgroundColor;
        public Color TitleColor => titleColor;
        public Color SecondaryTextColor => secondaryTextColor;
        public float TitleFontSize => titleFontSize;
        public float CaptionFontSize => captionFontSize;
    }
}
