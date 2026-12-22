using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Draws the tower, the sliding slab, the pedestal and the floor. This is the only place that turns
    /// the spec's right-handed Z round for Unity (z = -z).
    /// </summary>
    public sealed class TowerView : MonoBehaviour
    {
        private const int StartCapacity = 64;
        private static readonly int PixelsPerDpId = Shader.PropertyToID("_PixelsPerDp");

        [SerializeField] private TowerStackSettings settings;
        [SerializeField] private MeshFilter tower;
        [SerializeField] private MeshFilter pedestal;
        [SerializeField] private Transform floor;
        [SerializeField] private SlabView moving;

        private SlabMesh towerMesh;
        private SlabMesh cube;
        private int slabCount;

        private float SlabHeight => settings.Slabs.height;

        /// <summary>The height of the middle of the slab with this level. The first slab is level 0.</summary>
        public float CenterY(int level) => level * SlabHeight;

        public Color ColorOf(int level) =>
            SlabColors.ForLevel(settings.Slabs.colors, settings.Slabs.levelsPerColor, level);

        public void ShowTower(TowerRules rules)
        {
            moving.Hide();
            slabCount = 0;
            while (slabCount < rules.Slabs.Count)
            {
                Add(rules.Slabs[slabCount]);
            }

            ShowBetween(float.MinValue, float.MaxValue);
        }

        /// <summary>Puts a dropped slab on top of the tower.</summary>
        public void Add(Slab slab)
        {
            towerMesh.Set(slabCount, PlaceOf(slab, slabCount), SizeOf(slab), ColorOf(slabCount));
            slabCount++;
        }

        public void ShowMoving(Slab slab, int level) => moving.Show(PlaceOf(slab, level), SizeOf(slab), ColorOf(level));

        public void HideMoving() => moving.Hide();

        /// <summary>Hides slabs that are completely below or above these heights.</summary>
        public void ShowBetween(float lowest, float highest)
        {
            int first = Mathf.Clamp(Mathf.FloorToInt(Mathf.Max(0f, lowest) / SlabHeight), 0, slabCount);
            int last = highest >= CenterY(slabCount) ? slabCount : Mathf.Clamp(Mathf.CeilToInt(highest / SlabHeight) + 1, first, slabCount);
            towerMesh.ShowRange(first, last - first);
        }

        public static void SetPixelsPerDp(float pixels) => Shader.SetGlobalFloat(PixelsPerDpId, pixels);

        private Vector3 PlaceOf(Slab slab, int level) => new Vector3((float)slab.X, CenterY(level), -(float)slab.Z);

        private Vector3 SizeOf(Slab slab) => new Vector3((float)slab.Width, SlabHeight, (float)slab.Depth);

        private void Awake()
        {
            towerMesh = new SlabMesh(StartCapacity);
            towerMesh.ShowRange(0, 0);
            tower.sharedMesh = towerMesh.Mesh;
            cube = SlabMesh.UnitCube();
            moving.Prepare(cube.Mesh);
            moving.Hide();

            TowerStackSettings.SlabLook look = settings.Slabs;
            float top = -SlabHeight / 2f;
            float size = (float)settings.Rules.startSize;
            pedestal.sharedMesh = cube.Mesh;
            pedestal.transform.localPosition = new Vector3(0f, top - look.pedestalHeight / 2f, 0f);
            pedestal.transform.localScale = new Vector3(size, look.pedestalHeight, size);
            floor.localPosition = new Vector3(0f, top - look.floorBelowPedestalTop, 0f);
        }

        private void OnDestroy()
        {
            towerMesh.Dispose();
            cube.Dispose();
        }
    }
}
