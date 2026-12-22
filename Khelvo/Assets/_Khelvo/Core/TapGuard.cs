using UnityEngine;

namespace Khelvo.Core
{
    /// <summary>
    /// Ignores touches for a moment after a message appears, so a player who is still swiping
    /// quickly does not press one of its buttons by accident.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class TapGuard : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float seconds = 0.5f;

        private CanvasGroup group;
        private float readyTime;

        private void Awake() => group = GetComponent<CanvasGroup>();

        private void OnEnable()
        {
            readyTime = Time.unscaledTime + seconds;
            group.blocksRaycasts = false;
        }

        private void Update()
        {
            if (!group.blocksRaycasts && Time.unscaledTime >= readyTime)
            {
                group.blocksRaycasts = true;
            }
        }
    }
}
