using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Fits the play area to the width of the safe area on every phone, and follows the tower upwards.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class TowerCamera : MonoBehaviour
    {
        // On very wide screens, zoom out so at least this much height is visible.
        private const float LeastVisibleHeight = 15f;
        private const float BaseTopFromBottom = 4f;
        private const float TowerTopPart = 0.42f;
        private const float FollowSpeed = 6f;

        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private TowerStackSettings settings;

        private Camera view;
        private float towerTopY;
        private float visibleHeight;
        private bool jumpNext;

        /// <summary>Follows smoothly, or jumps there at once when a game opens.</summary>
        public void Follow(float newTowerTopY, bool atOnce)
        {
            towerTopY = newTowerTopY;
            jumpNext |= atOnce;
            Tick(0f);
        }

        /// <summary>Checks the screen size every frame, because it can be wrong while a scene loads
        /// and can change on a folding phone.</summary>
        public void Tick(float seconds)
        {
            float oldHeight = visibleHeight;
            Fit();
            if (!Mathf.Approximately(oldHeight, visibleHeight))
            {
                jumpNext = true;
            }

            float start = visibleHeight / 2f - BaseTopFromBottom;
            float follow = towerTopY + visibleHeight * (0.5f - TowerTopPart);
            float targetY = Mathf.Max(start, follow);
            SetY(jumpNext
                ? targetY
                : Mathf.Lerp(transform.position.y, targetY, 1f - Mathf.Exp(-FollowSpeed * seconds)));
            jumpNext = false;
        }

        private void Awake()
        {
            view = GetComponent<Camera>();
            view.backgroundColor = theme.GetColor(ThemeColor.Background);
        }

        private void Fit()
        {
            Rect safe = Screen.safeArea;
            float unitsPerPixel = (float)settings.Rules.areaWidth / safe.width;
            visibleHeight = Mathf.Max(LeastVisibleHeight, Screen.height * unitsPerPixel);
            view.orthographicSize = visibleHeight / 2f;

            // Keep the middle of the play area in the middle of the safe area.
            float shift = (Screen.width / 2f - safe.center.x) * visibleHeight / Screen.height;
            transform.position = new Vector3(shift, transform.position.y, transform.position.z);
        }

        private void SetY(float y) =>
            transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }
}
