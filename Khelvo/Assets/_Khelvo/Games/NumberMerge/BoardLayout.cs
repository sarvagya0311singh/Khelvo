using UnityEngine;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>Works out where cells sit, as parts of the board, so any board size works.</summary>
    public static class BoardLayout
    {
        private const float Gap = 0.024f;
        private const float CellSize = (1f - Gap * (NumberMergeRules.Size + 1)) / NumberMergeRules.Size;

        public static Vector2 GridPosition(int cell) =>
            new Vector2(cell % NumberMergeRules.Size, cell / NumberMergeRules.Size);

        /// <summary>X counts columns from the left, Y counts rows from the top.</summary>
        public static void Place(RectTransform target, Vector2 gridPosition)
        {
            float left = Gap + gridPosition.x * (CellSize + Gap);
            float top = 1f - Gap - gridPosition.y * (CellSize + Gap);
            target.anchorMin = new Vector2(left, top - CellSize);
            target.anchorMax = new Vector2(left + CellSize, top);
            target.offsetMin = Vector2.zero;
            target.offsetMax = Vector2.zero;
        }
    }
}
