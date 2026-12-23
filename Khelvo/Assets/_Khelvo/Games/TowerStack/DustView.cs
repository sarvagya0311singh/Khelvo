using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Tiny lights that float up slowly around the tower. The shader works out where each one is, so
    /// moving them costs the phone's processor nothing.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class DustView : MonoBehaviour
    {
        private const float VeryFar = 100000f;
        private static readonly int SecondsId = Shader.PropertyToID("_Seconds");
        private static readonly int FocusId = Shader.PropertyToID("_FocusY");
        private static readonly int BoxHeightId = Shader.PropertyToID("_BoxHeight");

        [SerializeField] private TowerStackSettings settings;

        private Mesh mesh;
        private Material material;
        private float seconds;

        public void Tick(float deltaSeconds, float focusY)
        {
            seconds += deltaSeconds;
            material.SetFloat(SecondsId, seconds);
            material.SetFloat(FocusId, focusY);
        }

        private void Awake()
        {
            mesh = MakeMesh(settings.Dust);
            GetComponent<MeshFilter>().sharedMesh = mesh;
            material = GetComponent<MeshRenderer>().material;
            material.SetFloat(BoxHeightId, settings.Dust.box.y);
        }

        private void OnDestroy()
        {
            Destroy(mesh);
            Destroy(material);
        }

        private static Mesh MakeMesh(TowerStackSettings.DustLook look)
        {
            var places = new Vector3[look.count * 4];
            var colors = new Color[places.Length];
            var corners = new Vector4[places.Length];
            var triangles = new int[look.count * 6];
            for (int i = 0; i < look.count; i++)
            {
                Vector3 place = Vector3.Scale(look.box,
                    new Vector3(Random.value - 0.5f, Random.value - 0.5f, Random.value - 0.5f));
                float speed = Random.Range(look.slowest, look.fastest);
                float swayStart = Random.value * Mathf.PI * 2f;
                for (int corner = 0; corner < 4; corner++)
                {
                    int at = i * 4 + corner;
                    places[at] = place;
                    colors[at] = look.colors[i % look.colors.Length];
                    corners[at] = new Vector4(corner == 1 || corner == 2 ? 1f : -1f, corner >= 2 ? 1f : -1f,
                        speed, swayStart);
                }

                new[] { i * 4, i * 4 + 1, i * 4 + 2, i * 4, i * 4 + 2, i * 4 + 3 }.CopyTo(triangles, i * 6);
            }

            var made = new Mesh { name = "Dust", vertices = places, colors = colors };
            made.SetUVs(0, corners);
            made.triangles = triangles;
            made.bounds = new Bounds(Vector3.zero, Vector3.one * VeryFar);
            return made;
        }
    }
}
