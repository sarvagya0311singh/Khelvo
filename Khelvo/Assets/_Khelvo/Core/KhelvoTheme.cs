using System;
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
        [SerializeField] private Color surfaceColor = new Color32(0x2C, 0x32, 0x5C, 0xFF);
        [SerializeField] private Color accentColor = new Color32(0x5C, 0xE1, 0xC6, 0xFF);
        [SerializeField] private Color textOnAccentColor = new Color32(0x10, 0x14, 0x2B, 0xFF);
        [SerializeField] private Color overlayColor = new Color32(0x0C, 0x0E, 0x1E, 0xD9);
        [SerializeField] private Color boardColor = new Color32(0x26, 0x2B, 0x50, 0xFF);
        [SerializeField] private Color emptyCellColor = new Color32(0x33, 0x3A, 0x68, 0xFF);

        [Header("Number tiles, from smallest to largest. The last colour repeats.")]
        [SerializeField] private Color[] tileColors =
        {
            new Color32(0x2F, 0x6F, 0x9F, 0xFF), // 2
            new Color32(0x1F, 0x7F, 0x80, 0xFF), // 4
            new Color32(0x4F, 0xC3, 0x8A, 0xFF), // 8
            new Color32(0xA6, 0xDC, 0x5A, 0xFF), // 16
            new Color32(0x7F, 0xD6, 0xFF, 0xFF), // 32
            new Color32(0x8F, 0xA8, 0xFF, 0xFF), // 64
            new Color32(0x6A, 0x4F, 0xD8, 0xFF), // 128
            new Color32(0x9A, 0x3F, 0xC4, 0xFF), // 256
            new Color32(0xC2, 0x2F, 0x8A, 0xFF), // 512
            new Color32(0xFF, 0x9F, 0xC8, 0xFF), // 1024
            new Color32(0xF4, 0xF7, 0xFF, 0xFF), // 2048
            new Color32(0xFF, 0xC2, 0xB0, 0xFF)  // 4096 and above
        };

        [Header("Font sizes (at 1080 x 1920)")]
        [SerializeField, Min(1f)] private float titleFontSize = 160f;
        [SerializeField, Min(1f)] private float headingFontSize = 88f;
        [SerializeField, Min(1f)] private float bodyFontSize = 54f;
        [SerializeField, Min(1f)] private float captionFontSize = 40f;

        [Header("Fonts and pictures. Empty means no change.")]
        [SerializeField, Tooltip("Titles and headings.")] private TextLook headingLook = new TextLook();
        [SerializeField] private TextLook bodyLook = new TextLook();
        [SerializeField] private TextLook captionLook = new TextLook();
        [SerializeField, Tooltip("Small names and values.")] private TextLook labelLook = new TextLook();
        [SerializeField, Tooltip("Names of games.")] private TextLook nameLook = new TextLook();
        [SerializeField, Tooltip("Big scores and short messages.")] private TextLook numberLook = new TextLook();
        [SerializeField] private TextLook buttonLook = new TextLook();
        [SerializeField, Tooltip("Drawn over the whole screen, behind a message.")] private Sprite overlaySprite;
        [SerializeField, Tooltip("Buttons in the accent colour.")] private Sprite mainButtonSprite;
        [SerializeField, Tooltip("All other buttons.")] private Sprite quietButtonSprite;
        [SerializeField, Tooltip("Message boxes.")] private Sprite panelSprite;

        public Color BackgroundColor => backgroundColor;
        public Color TitleColor => titleColor;
        public Color SecondaryTextColor => secondaryTextColor;
        public float TitleFontSize => titleFontSize;
        public float CaptionFontSize => captionFontSize;

        public Color GetColor(ThemeColor color)
        {
            switch (color)
            {
                case ThemeColor.Background: return backgroundColor;
                case ThemeColor.Surface: return surfaceColor;
                case ThemeColor.Text: return titleColor;
                case ThemeColor.SecondaryText: return secondaryTextColor;
                case ThemeColor.Accent: return accentColor;
                case ThemeColor.TextOnAccent: return textOnAccentColor;
                case ThemeColor.Overlay: return overlayColor;
                case ThemeColor.Board: return boardColor;
                case ThemeColor.EmptyCell: return emptyCellColor;
                default: throw new ArgumentOutOfRangeException(nameof(color));
            }
        }

        public float GetFontSize(ThemeTextSize size)
        {
            switch (size)
            {
                case ThemeTextSize.Title: return titleFontSize;
                case ThemeTextSize.Heading:
                case ThemeTextSize.Number: return headingFontSize;
                case ThemeTextSize.Body:
                case ThemeTextSize.Name:
                case ThemeTextSize.Detail: return bodyFontSize;
                case ThemeTextSize.Caption:
                case ThemeTextSize.Label: return captionFontSize;
                default: throw new ArgumentOutOfRangeException(nameof(size));
            }
        }

        public TextLook GetTextLook(ThemeTextSize size, bool isOnButton)
        {
            // The words on a button use the body size. A card is a button too, and uses the detail size.
            if (isOnButton && size == ThemeTextSize.Body)
            {
                return buttonLook;
            }

            switch (size)
            {
                case ThemeTextSize.Body:
                case ThemeTextSize.Detail: return bodyLook;
                case ThemeTextSize.Caption: return captionLook;
                case ThemeTextSize.Label: return labelLook;
                case ThemeTextSize.Name: return nameLook;
                case ThemeTextSize.Number: return numberLook;
                default: return headingLook;
            }
        }

        /// <summary>The picture that replaces a plain coloured shape, or null to keep the plain one.</summary>
        public Sprite GetSprite(ThemeColor color)
        {
            switch (color)
            {
                case ThemeColor.Overlay: return overlaySprite;
                case ThemeColor.Accent: return mainButtonSprite;
                case ThemeColor.EmptyCell: return quietButtonSprite;
                case ThemeColor.Surface: return panelSprite;
                default: return null;
            }
        }

        /// <summary>Level 0 is the smallest tile. High levels share the last colour.</summary>
        public Color GetTileColor(int level) => tileColors[Mathf.Clamp(level, 0, tileColors.Length - 1)];

        /// <summary>Picks light or dark text, whichever is easier to read on the given colour.</summary>
        public Color GetReadableTextColor(Color background) =>
            Contrast(background, titleColor) >= Contrast(background, textOnAccentColor)
                ? titleColor
                : textOnAccentColor;

        /// <summary>Contrast from 1 (same) to 21 (black on white). 4.5 or more is easy to read.</summary>
        public static float Contrast(Color a, Color b)
        {
            float lightA = Luminance(a) + 0.05f;
            float lightB = Luminance(b) + 0.05f;
            return Mathf.Max(lightA, lightB) / Mathf.Min(lightA, lightB);
        }

        private static float Luminance(Color color)
        {
            Color linear = color.linear;
            return 0.2126f * linear.r + 0.7152f * linear.g + 0.0722f * linear.b;
        }
    }
}
