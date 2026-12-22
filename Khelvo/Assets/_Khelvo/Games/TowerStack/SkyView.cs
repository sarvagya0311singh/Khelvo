using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// The sky behind everything. It cools from magenta dusk to deep space as the tower grows.
    /// It fills the camera's view with one rectangle, far behind the tower.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer))]
    public sealed class SkyView : MonoBehaviour
    {
        private static readonly int TopId = Shader.PropertyToID("_Top");
        private static readonly int BottomId = Shader.PropertyToID("_Bottom");
        private static readonly int GlowAmountId = Shader.PropertyToID("_GlowAmount");
        private static readonly int StarsId = Shader.PropertyToID("_Stars");
        private static readonly int SecondsId = Shader.PropertyToID("_Seconds");
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");
        private static readonly int ScrollId = Shader.PropertyToID("_Scroll");

        [SerializeField] private TowerStackSettings settings;
        [SerializeField] private Camera view;
        [SerializeField, Min(1f)] private float distance = 1100f;

        private Material material;
        private float seconds;

        public void Tick(float deltaSeconds, float focusY)
        {
            seconds += deltaSeconds;
            float aspect = view.pixelWidth / (float)view.pixelHeight;
            float height = view.orthographicSize * 2f;
            transform.localPosition = new Vector3(0f, 0f, distance);
            transform.localScale = new Vector3(height * aspect, height, 1f);

            TowerStackSettings.SkyLook look = settings.Sky;
            float level = Mathf.Max(0f, focusY / settings.Slabs.height);
            (Color bottom, Color top) = ColorsAt(look.stops, level);

            // These are already linear, so they are sent as plain numbers.
            material.SetVector(BottomId, bottom);
            material.SetVector(TopId, top);
            material.SetFloat(GlowAmountId,
                Mathf.Lerp(look.glowAtGround, look.glowHighUp, level / look.glowFadeLevels));
            material.SetFloat(StarsId,
                Mathf.Clamp(look.starsAtGround + level / look.starLevels, look.starsAtGround, 1f));
            material.SetFloat(SecondsId, seconds);
            material.SetFloat(AspectId, aspect);
            material.SetFloat(ScrollId, focusY * look.scrollPerUnit);
        }

        private static (Color bottom, Color top) ColorsAt(TowerStackSettings.SkyStop[] stops, float level)
        {
            int next = 1;
            while (next < stops.Length - 1 && level > stops[next].level)
            {
                next++;
            }

            TowerStackSettings.SkyStop from = stops[next - 1];
            TowerStackSettings.SkyStop to = stops[next];
            float part = Mathf.InverseLerp(from.level, to.level, level);
            return (Color.Lerp(from.bottom.linear, to.bottom.linear, part),
                Color.Lerp(from.top.linear, to.top.linear, part));
        }

        private void Awake() => material = GetComponent<MeshRenderer>().material;

        private void OnDestroy() => Destroy(material);
    }
}
