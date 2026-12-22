using System.Collections.Generic;
using Khelvo.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>
    /// Draws the board as large as fits. It keeps its dots, lines and boxes and reuses them for every
    /// match, so playing many matches does not use more memory.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const int NoLine = LinePicker.None;
        private const float Margin = 36f;
        private const float DotSize = 40f;
        private const float EmptyThickness = 8f;
        private const float DrawnThickness = 18f;
        private const float BrightThickness = 26f;
        private const float BoxPart = 0.86f;

        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private RectTransform boxParent;
        [SerializeField] private RectTransform lineParent;
        [SerializeField] private RectTransform dotParent;
        [SerializeField] private BoxView boxTemplate;
        [SerializeField] private Image lineTemplate;
        [SerializeField] private Image dotTemplate;

        private readonly List<BoxView> boxes = new List<BoxView>();
        private readonly List<Image> lines = new List<Image>();
        private readonly List<Image> dots = new List<Image>();
        private DotsMatch match;
        private SideStyle style;
        private int preview = NoLine;

        private RectTransform Area => (RectTransform)transform;

        /// <summary>The distance between two dots.</summary>
        private float Gap
        {
            get
            {
                Rect rect = Area.rect;
                return (Mathf.Min(rect.width, rect.height) - 2f * Margin) / match.Shape.BoxesPerSide;
            }
        }

        public void Show(DotsMatch newMatch, SideStyle newStyle)
        {
            match = newMatch;
            style = newStyle;
            preview = NoLine;
            Refresh();
        }

        public void ShowPreview(int line)
        {
            if (line != preview)
            {
                preview = line;
                Refresh();
            }
        }

        /// <summary>The undrawn line under a finger, or none.</summary>
        public int LineAt(Vector2 screenPosition)
        {
            if (match == null || !RectTransformUtility.ScreenPointToLocalPointInRectangle(
                Area, screenPosition, null, out Vector2 point))
            {
                return NoLine;
            }

            float half = match.Shape.BoxesPerSide / 2f;
            Vector2 fromCenter = (point - Area.rect.center) / Gap;
            return LinePicker.Nearest(match.Shape, match.Drawn, fromCenter.x + half, half - fromCenter.y);
        }

        private void OnRectTransformDimensionsChange()
        {
            if (match != null)
            {
                Refresh();
            }
        }

        private void Refresh()
        {
            BoardShape shape = match.Shape;
            float gap = Gap;
            int perSide = shape.BoxesPerSide;

            Prepare(boxes, boxTemplate, boxParent, shape.BoxCount);
            for (int box = 0; box < shape.BoxCount; box++)
            {
                boxes[box].Show(style, match.OwnerOf(box));
                Place(boxes[box].transform, box % perSide + 0.5f, box / perSide + 0.5f, gap,
                    Vector2.one * (gap * BoxPart));
            }

            Prepare(lines, lineTemplate, lineParent, shape.LineCount);
            int last = match.Lines.Count > 0 ? match.Lines[match.Lines.Count - 1] : NoLine;
            for (int line = 0; line < shape.LineCount; line++)
            {
                ShowLine(line, line == last, gap);
            }

            int dotCount = (perSide + 1) * (perSide + 1);
            Prepare(dots, dotTemplate, dotParent, dotCount);
            for (int dot = 0; dot < dotCount; dot++)
            {
                Place(dots[dot].transform, dot % (perSide + 1), dot / (perSide + 1), gap, Vector2.one * DotSize);
            }
        }

        private void ShowLine(int line, bool isLast, float gap)
        {
            float thickness = EmptyThickness;
            ThemeColor color = ThemeColor.EmptyCell;
            if (line == preview)
            {
                thickness = BrightThickness;
                color = ThemeColor.Accent;
            }
            else if (isLast)
            {
                thickness = BrightThickness;
                color = ThemeColor.Text;
            }
            else if (!match.CanDraw(line))
            {
                thickness = DrawnThickness;
                color = ThemeColor.SecondaryText;
            }

            lines[line].color = theme.GetColor(color);
            (int row, int column) = match.Shape.StartDot(line);
            bool isHorizontal = match.Shape.IsHorizontal(line);
            Place(lines[line].transform, column + (isHorizontal ? 0.5f : 0f), row + (isHorizontal ? 0f : 0.5f), gap,
                isHorizontal ? new Vector2(gap, thickness) : new Vector2(thickness, gap));
        }

        private void Place(Transform item, float x, float y, float gap, Vector2 size)
        {
            float half = match.Shape.BoxesPerSide / 2f;
            var rect = (RectTransform)item;
            rect.anchoredPosition = new Vector2(x - half, half - y) * gap;
            rect.sizeDelta = size;
        }

        private static void Prepare<T>(List<T> items, T template, Transform parent, int count) where T : Component
        {
            while (items.Count < count)
            {
                items.Add(Instantiate(template, parent));
            }

            for (int i = 0; i < items.Count; i++)
            {
                items[i].gameObject.SetActive(i < count);
            }
        }
    }
}
