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
            graphic.color = theme.GetColor(color);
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
            text.fontSize = theme.GetFontSize(textSize);
            TextLook look = theme.GetTextLook(textSize, GetComponentInParent<Button>(true) != null);
            if (look.font == null)
            {
                return;
            }

            text.font = look.font;
            text.fontSharedMaterial = look.material != null ? look.material : look.font.material;
            text.characterSpacing = look.letterSpacing;
            text.fontStyle = look.upperCase ? FontStyles.UpperCase : FontStyles.Normal;
            text.verticalMapping = TextureMappingOptions.Line;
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
            // Shapes that never had a picture, such as thin bars, stay plain.
            bool canChange = color == ThemeColor.Overlay || image.sprite != null;
            Sprite sprite = theme.GetSprite(color);
            if (canChange && sprite != null)
            {
                image.sprite = sprite;
                image.color = Color.white;
            }
        }
    }
}
