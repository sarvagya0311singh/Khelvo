using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Core
{
    /// <summary>Gives an image or text its colour (and text its size) from the theme.</summary>
    [RequireComponent(typeof(Graphic))]
    public sealed class ThemedGraphic : MonoBehaviour
    {
        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private ThemeColor color;
        [SerializeField, Tooltip("Used only on text.")] private ThemeTextSize textSize = ThemeTextSize.Body;

        [SerializeField, Tooltip("On if a script or the scene sets the colour and size of this text.")] private bool fontOnly;

        /// <summary>Changes to another theme, for a game that has its own look.</summary>
        public void Use(KhelvoTheme newTheme)
        {
            theme = newTheme;
            Apply();
        }

        [ContextMenu("Apply theme")]
        public void Apply()
        {
            Graphic graphic = GetComponent<Graphic>();
            if (!fontOnly)
            {
                graphic.color = theme.GetColor(color);
            }

            if (graphic is TMP_Text text)
            {
                ApplyText(text);
            }
            else if (graphic is Image image)
            {
                ApplySprite(image);
            }
        }

        private void Awake() => Apply();

        private void ApplyText(TMP_Text text)
        {
            if (!fontOnly)
            {
                text.fontSize = theme.GetFontSize(textSize);
            }

            TextLook look = theme.GetTextLook(textSize, GetComponentInParent<Button>(true) != null);
            if (look.font == null)
            {
                return;
            }

            text.font = look.font;
            text.fontSharedMaterial = look.material != null ? look.material : look.font.material;
            text.verticalMapping = TextureMappingOptions.Line;
            if (fontOnly)
            {
                return;
            }

            text.characterSpacing = look.letterSpacing;
            text.fontStyle = look.upperCase ? FontStyles.UpperCase : FontStyles.Normal;
            if (look.size > 0f)
            {
                text.fontSize = look.size;
            }

            if (text.enableAutoSizing)
            {
                text.fontSizeMax = text.fontSize;
            }
        }

        private void ApplySprite(Image image)
        {
            // Only real buttons get button pictures. Shapes that never had a picture stay plain.
            bool isButtonColor = color == ThemeColor.Accent || color == ThemeColor.EmptyCell;
            bool canChange = color == ThemeColor.Overlay
                || (image.sprite != null && (!isButtonColor || GetComponent<Button>() != null));
            Sprite sprite = theme.GetSprite(color);
            if (canChange && sprite != null)
            {
                image.sprite = sprite;
                image.color = Color.white;
            }
        }
    }
}
