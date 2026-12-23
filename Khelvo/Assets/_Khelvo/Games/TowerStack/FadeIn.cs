using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>Fades a panel in each time it is shown.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class FadeIn : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float seconds = 0.26f;

        private CanvasGroup group;

        private void Awake() => group = GetComponent<CanvasGroup>();

        private void OnEnable() => group.alpha = 0f;

        private void Update()
        {
            if (group.alpha < 1f)
            {
                group.alpha += Time.unscaledDeltaTime / seconds;
            }
        }
    }
}
