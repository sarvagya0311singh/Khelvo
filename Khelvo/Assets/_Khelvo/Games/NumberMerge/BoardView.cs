using System;
using System.Collections;
using System.Collections.Generic;
using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>Draws the board and plays the slide, merge and appear animations.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private RectTransform cellPrefab;
        [SerializeField] private TileView tilePrefab;
        [SerializeField, Range(0.1f, 0.15f)] private float slideSeconds = 0.1f;
        [SerializeField, Range(0.1f, 0.15f)] private float popSeconds = 0.12f;
        [SerializeField, Range(1f, 1.3f)] private float mergeScale = 1.12f;

        private readonly TileView[] tiles = new TileView[NumberMergeRules.CellCount];
        private readonly Stack<TileView> spareTiles = new Stack<TileView>();

        /// <summary>Draws the board at once. Stop any running <see cref="Animate"/> first.</summary>
        public void ShowNow(NumberMergeRules rules)
        {
            foreach (TileView tile in GetComponentsInChildren<TileView>())
            {
                Remove(tile);
            }

            for (int cell = 0; cell < tiles.Length; cell++)
            {
                int value = rules.GetValue(cell);
                tiles[cell] = value > 0 ? Add(cell, value) : null;
            }
        }

        /// <param name="shouldHurry">When this returns true, the merge and appear effects are cut short.</param>
        public IEnumerator Animate(MoveResult move, NumberMergeRules rules, Func<bool> shouldHurry)
        {
            var before = (TileView[])tiles.Clone();
            Array.Clear(tiles, 0, tiles.Length);

            for (float time = 0f; time < slideSeconds; time += Time.unscaledDeltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, time / slideSeconds);
                foreach (TileMove tileMove in move.TileMoves)
                {
                    Vector2 from = BoardLayout.GridPosition(tileMove.From);
                    Vector2 to = BoardLayout.GridPosition(tileMove.To);
                    before[tileMove.From].SetPosition(Vector2.Lerp(from, to, progress));
                }

                yield return null;
            }

            var merged = new List<TileView>();
            foreach (TileMove tileMove in move.TileMoves)
            {
                TileView tile = before[tileMove.From];
                if (tileMove.MergesIntoOther)
                {
                    Remove(tile);
                    TileView target = tiles[tileMove.To];
                    target.SetValue(rules.GetValue(tileMove.To), theme);
                    merged.Add(target);
                }
                else
                {
                    tile.SetPosition(BoardLayout.GridPosition(tileMove.To));
                    tiles[tileMove.To] = tile;
                }
            }

            TileView added = Add(move.NewTileCell, rules.GetValue(move.NewTileCell));
            tiles[move.NewTileCell] = added;

            for (float time = 0f; time < popSeconds && !shouldHurry(); time += Time.unscaledDeltaTime)
            {
                float progress = time / popSeconds;
                added.SetScale(Mathf.SmoothStep(0f, 1f, progress));
                float pop = Mathf.Lerp(1f, mergeScale, Mathf.Sin(progress * Mathf.PI));
                foreach (TileView tile in merged)
                {
                    tile.SetScale(pop);
                }

                yield return null;
            }

            added.SetScale(1f);
            foreach (TileView tile in merged)
            {
                tile.SetScale(1f);
            }
        }

        private void Awake()
        {
            for (int cell = 0; cell < NumberMergeRules.CellCount; cell++)
            {
                BoardLayout.Place(Instantiate(cellPrefab, transform), BoardLayout.GridPosition(cell));
            }
        }

        private TileView Add(int cell, int value)
        {
            TileView tile = spareTiles.Count > 0 ? spareTiles.Pop() : Instantiate(tilePrefab, transform);
            tile.gameObject.SetActive(true);
            tile.SetValue(value, theme);
            tile.SetPosition(BoardLayout.GridPosition(cell));
            tile.SetScale(1f);
            return tile;
        }

        private void Remove(TileView tile)
        {
            tile.gameObject.SetActive(false);
            spareTiles.Push(tile);
        }
    }
}
