using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>One number tile on the screen.</summary>
    public sealed class TileView : MonoBehaviour
    {
        [SerializeField] private Image image;
        [SerializeField] private TMP_Text numberText;

        private RectTransform rectTransform;

        public void SetValue(int value, KhelvoTheme theme)
        {
            int level = 0;
            for (int rest = value; rest > 2; rest /= 2)
            {
                level++;
            }

            Color color = theme.GetTileColor(level);
            image.color = color;
            numberText.color = theme.GetReadableTextColor(color);
            numberText.text = value.ToString();
        }

        public void SetPosition(Vector2 gridPosition)
        {
            BoardLayout.Place(rectTransform, gridPosition);
        }

        public void SetScale(float scale) => rectTransform.localScale = new Vector3(scale, scale, 1f);

        private void Awake() => rectTransform = (RectTransform)transform;
    }
}
