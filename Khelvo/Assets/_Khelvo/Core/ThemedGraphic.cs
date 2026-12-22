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

        private void Awake() => Apply();

        [ContextMenu("Apply theme")]
        public void Apply()
        {
            Graphic graphic = GetComponent<Graphic>();
            graphic.color = theme.GetColor(color);
            if (graphic is TMP_Text text)
            {
                text.fontSize = theme.GetFontSize(textSize);
            }
        }
    }
}
