using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>
    /// Lays out the game cards: 2 columns on phones, and 3 or 4 on wider screens. All cards have the
    /// same size, however many there are.
    /// </summary>
    public sealed class CardGrid : LayoutGroup
    {
        private const int FewestColumns = 2;
        private const int MostColumns = 4;

        [SerializeField, Min(1f)] private float smallestCard = 330f;
        [SerializeField, Min(0f)] private float gap = 28f;
        [SerializeField, Tooltip("Height is the width times this, plus the extra height.")]
        private float heightPerWidth = 1.2f;
        [SerializeField, Min(0f)] private float extraHeight = 80f;

        private int columns = FewestColumns;
        private Vector2 cardSize;

        public static int ColumnsFor(float width, float smallestCard, float gap) =>
            Mathf.Clamp(Mathf.FloorToInt((width + gap) / (smallestCard + gap)), FewestColumns, MostColumns);

        public override void CalculateLayoutInputVertical()
        {
            float width = rectTransform.rect.width - padding.horizontal;
            columns = ColumnsFor(width, smallestCard, gap);
            float cardWidth = (width - gap * (columns - 1)) / columns;
            cardSize = new Vector2(cardWidth, cardWidth * heightPerWidth + extraHeight);

            int rows = (rectChildren.Count + columns - 1) / columns;
            float height = padding.vertical + rows * cardSize.y + Mathf.Max(0, rows - 1) * gap;
            SetLayoutInputForAxis(height, height, height, -1f, 1);
        }

        public override void SetLayoutHorizontal() => Place(0);

        // The number of columns is known only after the width is set, so both directions are placed here.
        public override void SetLayoutVertical()
        {
            Place(0);
            Place(1);
        }

        private void Place(int axis)
        {
            // One or two cards on a wide screen look better in the middle.
            int emptyColumns = Mathf.Max(0, columns - rectChildren.Count);
            float indent = axis == 0 ? emptyColumns * (cardSize.x + gap) / 2f : 0f;
            float start = axis == 0 ? padding.left + indent : padding.top;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                int cell = axis == 0 ? i % columns : i / columns;
                SetChildAlongAxis(rectChildren[i], axis, start + cell * (cardSize[axis] + gap), cardSize[axis]);
            }
        }
    }
}
