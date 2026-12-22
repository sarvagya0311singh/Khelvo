using System.Collections.Generic;
using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Draws the newest blocks and the moving block. It makes a fixed number of block objects once
    /// and reuses the lowest one for each new block, so a tall tower costs no more than a short one.
    /// </summary>
    public sealed class TowerView : MonoBehaviour
    {
        private const int ColorCount = 11;
        // Tall enough to reach below the bottom of the screen.
        private const float BaseHeight = 6f;

        // The moving block floats this many block heights above its landing place.
        private const float HoverGap = 1f;

        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private TowerStackSettings settings;
        [SerializeField] private BlockView blockPrefab;
        [SerializeField] private FallingPieces fallingPieces;

        private readonly BlockView[] placed = new BlockView[TowerRules.RememberedBlocks];
        private BlockView moving;

        private float BlockHeight => settings.BlockHeight;

        /// <summary>The height of the tower's top edge in the scene. The top of the base is 0.</summary>
        public float TopY(int height) => height * BlockHeight;

        public void ShowTower(TowerRules rules)
        {
            fallingPieces.Clear();
            moving.Hide();
            foreach (BlockView view in placed)
            {
                view.Hide();
            }

            IReadOnlyList<TowerBlock> blocks = rules.RecentBlocks;
            for (int i = 0; i < blocks.Count; i++)
            {
                ShowPlaced(blocks[i], rules.Height - (blocks.Count - 1 - i));
            }
        }

        /// <param name="fall">0 is hovering above the tower, and 1 is landed.</param>
        public void ShowMoving(TowerBlock block, int number, float fall)
        {
            float y = CenterY(number) + (1f - fall) * HoverGap * BlockHeight;
            moving.Show(block, y, BlockHeight, ColorOf(number));
        }

        public void Land(DropResult result, int number)
        {
            moving.Hide();
            ShowPlaced(result.Placed, number);
            if (result.Kind == DropKind.Cut)
            {
                float side = result.Fallen.Center > result.Placed.Center ? 1f : -1f;
                fallingPieces.Drop(result.Fallen, CenterY(number), BlockHeight, ColorOf(number), side);
            }
        }

        public void DropMissed(TowerBlock block, int number)
        {
            moving.Hide();
            fallingPieces.Drop(block, CenterY(number), BlockHeight, ColorOf(number), 0f);
        }

        public void Tick(float seconds) => fallingPieces.Tick(seconds);

        /// <summary>Removes falling pieces, so none hang in the air behind the result screen.</summary>
        public void ClearFalling() => fallingPieces.Clear();

        private void Awake()
        {
            for (int i = 0; i < placed.Length; i++)
            {
                placed[i] = Instantiate(blockPrefab, transform);
                placed[i].Hide();
            }

            moving = Instantiate(blockPrefab, transform);
            moving.Hide();
        }

        private void ShowPlaced(TowerBlock block, int number)
        {
            BlockView view = placed[number % placed.Length];
            if (number == 0)
            {
                view.Show(block, -BaseHeight / 2f, BaseHeight, theme.GetColor(ThemeColor.EmptyCell));
            }
            else
            {
                view.Show(block, CenterY(number), BlockHeight, ColorOf(number));
            }
        }

        // Block 1 sits directly on the base.
        private float CenterY(int number) => (number - 0.5f) * BlockHeight;

        private Color ColorOf(int number) => theme.GetTileColor((number - 1) % ColorCount);
    }
}
