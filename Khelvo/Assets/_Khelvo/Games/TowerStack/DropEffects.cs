using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// The falling pieces and the square rings of light. A fixed number of each is made with the scene
    /// and used again and again. They are only for show and never decide a result.
    /// </summary>
    public sealed class DropEffects : MonoBehaviour
    {
        private static readonly int OpacityId = Shader.PropertyToID("_Opacity");

        [SerializeField] private TowerStackSettings settings;
        [SerializeField] private TowerView tower;
        [SerializeField] private SlabView[] pieceViews;
        [SerializeField] private MeshRenderer[] ringViews;

        private Piece[] pieces;
        private Ring[] rings;
        private Mesh ringMesh;
        private int nextPiece;
        private int nextRing;

        private TowerStackSettings.EffectNumbers Numbers => settings.Effects;

        public void Clear()
        {
            foreach (Piece piece in pieces)
            {
                piece.View.Hide();
            }

            foreach (Ring ring in rings)
            {
                ring.View.enabled = false;
            }
        }

        /// <summary>Drops the cut part of a slab, or the whole slab after a miss.</summary>
        public void DropPiece(DropResult result, int level)
        {
            bool isMiss = result.Kind == DropKind.Miss;
            float outwards = isMiss ? (float)result.Speed * Numbers.missSpeedShare : Numbers.cutSpeed;
            float spin = (isMiss ? Numbers.missSpin : Numbers.cutSpin) * result.Side;
            bool isOnX = result.Axis == SlideAxis.X;

            // Unity's Z points the other way from the spec's, which also turns round the spin around X.
            Piece piece = pieces[nextPiece];
            nextPiece = (nextPiece + 1) % pieces.Length;
            piece.Seconds = 0f;
            piece.Start = tower.PlaceOf(result.Fallen, level);
            piece.Velocity = new Vector3(isOnX ? result.Side * outwards : 0f,
                isMiss ? Numbers.missLift : Numbers.cutLift, isOnX ? 0f : -result.Side * outwards);
            piece.Spin = new Vector3(isOnX ? 0f : -spin, 0f, isOnX ? -spin : 0f);
            piece.View.Show(piece.Start, tower.SizeOf(result.Fallen), tower.ColorOf(level));
            piece.View.SetEdgeOpacity(1f);
        }

        public void ShowRing(Slab slab, int level)
        {
            Ring ring = rings[nextRing];
            nextRing = (nextRing + 1) % rings.Length;
            ring.Seconds = 0f;
            ring.Size = tower.SizeOf(slab);
            ring.View.transform.localPosition = tower.PlaceOf(slab, level)
                + Vector3.up * (settings.Slabs.height / 2f + Numbers.ringAbove);
            ring.View.enabled = true;
            Place(ring);
        }

        public void Tick(float seconds)
        {
            foreach (Piece piece in pieces)
            {
                if (piece.View.IsShown)
                {
                    piece.Seconds += seconds;
                    Place(piece);
                }
            }

            foreach (Ring ring in rings)
            {
                if (ring.View.enabled)
                {
                    ring.Seconds += seconds;
                    Place(ring);
                }
            }
        }

        private void Place(Piece piece)
        {
            float time = piece.Seconds;
            if (time >= Numbers.pieceSeconds)
            {
                piece.View.Hide();
                return;
            }

            Vector3 fall = Vector3.down * (Numbers.gravity * time * time / 2f);
            piece.View.transform.SetPositionAndRotation(piece.Start + piece.Velocity * time + fall,
                Quaternion.Euler(piece.Spin * (time * Mathf.Rad2Deg)));
            piece.View.SetEdgeOpacity(1f - Mathf.InverseLerp(Numbers.edgeFadeStart, Numbers.edgeFadeEnd, time));
        }

        private void Place(Ring ring)
        {
            float part = ring.Seconds / Numbers.ringSeconds;
            if (part >= 1f)
            {
                ring.View.enabled = false;
                return;
            }

            float ease = 1f - Mathf.Pow(1f - part, 3f);
            float grow = 1f + ease * Numbers.ringGrowth;
            float extra = ease * Numbers.ringExtra;
            ring.View.transform.localScale = new Vector3(ring.Size.x * grow + extra, 1f, ring.Size.z * grow + extra);
            ring.Material.SetFloat(OpacityId, 1f - part);
        }

        private void Awake()
        {
            ringMesh = MakeRing(Numbers.ringBorder);
            pieces = System.Array.ConvertAll(pieceViews, view => new Piece { View = view });
            rings = System.Array.ConvertAll(ringViews, view => new Ring { View = view, Material = view.material });
            foreach (Ring ring in rings)
            {
                ring.View.GetComponent<MeshFilter>().sharedMesh = ringMesh;
            }
        }

        // The falling pieces need their cube before this can hide them.
        private void Start()
        {
            foreach (Piece piece in pieces)
            {
                piece.View.Prepare(tower.Cube);
            }

            Clear();
        }

        private void OnDestroy()
        {
            Destroy(ringMesh);
            foreach (Ring ring in rings)
            {
                Destroy(ring.Material);
            }
        }

        // A flat square with a square hole of size 1.
        private static Mesh MakeRing(float border)
        {
            var corners = new Vector3[8];
            var triangles = new int[24];
            for (int i = 0; i < 4; i++)
            {
                var corner = new Vector3(i == 0 || i == 3 ? -0.5f : 0.5f, 0f, i < 2 ? -0.5f : 0.5f);
                corners[i] = corner;
                corners[i + 4] = corner * (1f + border * 2f);
                int next = (i + 1) % 4;
                new[] { i, i + 4, next, next, i + 4, next + 4 }.CopyTo(triangles, i * 6);
            }

            return new Mesh { name = "Ring", vertices = corners, triangles = triangles };
        }

        private sealed class Piece
        {
            public SlabView View;
            public Vector3 Start;
            public Vector3 Velocity;
            public Vector3 Spin;
            public float Seconds;
        }

        private sealed class Ring
        {
            public MeshRenderer View;
            public Material Material;
            public Vector3 Size;
            public float Seconds;
        }
    }
}
