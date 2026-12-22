using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>Animates cut-off pieces falling away. It is only for show and never affects the rules.</summary>
    public sealed class FallingPieces : MonoBehaviour
    {
        private const int PieceCount = 6;
        private const float Gravity = 28f;
        private const float SidewaysSpeed = 1.5f;
        private const float SpinDegrees = 140f;
        private const float LifeSeconds = 1.6f;

        [SerializeField] private BlockView blockPrefab;

        private readonly BlockView[] views = new BlockView[PieceCount];
        private readonly float[] ages = new float[PieceCount];
        private readonly float[] fallSpeeds = new float[PieceCount];
        private readonly float[] sides = new float[PieceCount];
        private int next;

        /// <param name="side">-1 falls to the left, 1 to the right, 0 straight down.</param>
        public void Drop(TowerBlock piece, float y, float height, Color color, float side)
        {
            views[next].Show(piece, y, height, color);
            ages[next] = 0f;
            fallSpeeds[next] = 0f;
            sides[next] = side;
            next = (next + 1) % PieceCount;
        }

        public void Clear()
        {
            foreach (BlockView view in views)
            {
                view.Hide();
            }
        }

        /// <summary>Moves the pieces. Called by the game, so they stop during a pause.</summary>
        public void Tick(float seconds)
        {
            for (int i = 0; i < PieceCount; i++)
            {
                if (!views[i].gameObject.activeSelf)
                {
                    continue;
                }

                ages[i] += seconds;
                fallSpeeds[i] += Gravity * seconds;
                Transform piece = views[i].transform;
                piece.position += new Vector3(sides[i] * SidewaysSpeed, -fallSpeeds[i], 0f) * seconds;
                piece.Rotate(0f, 0f, -sides[i] * SpinDegrees * seconds);
                if (ages[i] > LifeSeconds)
                {
                    views[i].Hide();
                }
            }
        }

        private void Awake()
        {
            for (int i = 0; i < PieceCount; i++)
            {
                views[i] = Instantiate(blockPrefab, transform);
                views[i].Hide();
            }
        }
    }
}
