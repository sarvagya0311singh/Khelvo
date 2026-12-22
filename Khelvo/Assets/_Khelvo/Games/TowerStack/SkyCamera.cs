using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// The camera from section 7 of the spec: it circles on the start screen, follows the tower while
    /// playing, and shows the whole tower after a miss. All easing gives the same result at any frame rate.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class SkyCamera : MonoBehaviour
    {
        private const float HomeAngle = Mathf.PI / 4f;
        private const float FullTurn = Mathf.PI * 2f;
        private const float CloseEnough = 0.001f;
        private const float AndroidPixelsPerInch = 160f;
        private const float PhoneWidthInDp = 400f;

        private enum Mode
        {
            Circle,
            Follow,
            Reveal
        }

        [SerializeField] private TowerStackSettings settings;
        [SerializeField] private TowerView tower;

        private Camera view;
        private Mode mode = Mode.Circle;
        private float topY;
        private float focusY;
        private float zoom = 1f;
        private float angle = HomeAngle;
        private float angleTarget = HomeAngle;
        private float shake;
        private float halfHeight;

        /// <summary>The height the camera looks at. The sky and dust follow it.</summary>
        public float FocusY => focusY;

        private TowerStackSettings.CameraNumbers Numbers => settings.Camera;

        public void Circle()
        {
            mode = Mode.Circle;
            topY = 0f;
            zoom = 1f;
            shake = 0f;
            Measure();
            focusY = FocusTarget();
        }

        /// <summary>Swings forward to the playing angle and follows the tower from its foot.</summary>
        public void StartRun()
        {
            mode = Mode.Follow;
            topY = 0f;
            zoom = 1f;
            shake = 0f;
            focusY = Numbers.startFocus;
            angleTarget = HomeAngle + Mathf.Ceil((angle - HomeAngle) / FullTurn) * FullTurn;
        }

        /// <summary>Goes straight to the top of a saved tower.</summary>
        public void ContinueRun(float newTopY)
        {
            StartRun();
            angle = angleTarget = HomeAngle;
            topY = newTopY;
            Measure();
            focusY = FocusTarget();
        }

        public void Follow(float newTopY) => topY = newTopY;

        public void Reveal() => mode = Mode.Reveal;

        public void Shake(float strength) => shake = strength;

        public void Tick(float seconds)
        {
            Measure();
            float ease = Ease(seconds, mode == Mode.Reveal ? Numbers.revealEase : Numbers.followEase);
            focusY = Mathf.Lerp(focusY, FocusTarget(), ease);
            zoom = Mathf.Lerp(zoom, ZoomTarget(), ease);
            Turn(seconds);
            Place(seconds);
            HideWhatIsOffScreen();
        }

        private static float Ease(float seconds, float strength) => 1f - Mathf.Exp(-seconds * strength);

        private void Awake() => view = GetComponent<Camera>();

        private void Measure()
        {
            float aspect = view.pixelWidth / (float)view.pixelHeight;
            halfHeight = Mathf.Max(Numbers.halfHeight * aspect, Numbers.leastHalfWidth) / aspect;
#if UNITY_EDITOR
            TowerView.SetPixelsPerDp(view.pixelWidth / PhoneWidthInDp);
#else
            TowerView.SetPixelsPerDp(Screen.dpi > 0f ? Screen.dpi / AndroidPixelsPerInch : view.pixelWidth / PhoneWidthInDp);
#endif
        }

        private float FocusTarget() => mode == Mode.Reveal
            ? (Numbers.revealBottom + topY + settings.Slabs.height) / 2f
            : topY - Numbers.focusBelowTop
                - Mathf.Max(0f, halfHeight - Numbers.halfHeight) * Numbers.tallScreenShift;

        private float ZoomTarget()
        {
            if (mode != Mode.Reveal)
            {
                return 1f;
            }

            float halfTower = (topY + settings.Slabs.height - Numbers.revealBottom) / 2f;
            float needed = halfTower * Mathf.Cos(Numbers.elevation) + Numbers.revealMargin;
            return Mathf.Min(1f, halfHeight / needed);
        }

        private void Turn(float seconds)
        {
            if (mode == Mode.Circle)
            {
                angle += seconds * Numbers.orbitSpeed;
                return;
            }

            angle = Mathf.Lerp(angle, angleTarget, Ease(seconds, Numbers.turnEase));
            if (Mathf.Abs(angle - angleTarget) < CloseEnough)
            {
                angle = angleTarget = HomeAngle;
            }
        }

        private void Place(float seconds)
        {
            float shiftX = 0f;
            float shiftY = 0f;
            if (shake > 0f)
            {
                shiftX = (Random.value - 0.5f) * shake;
                shiftY = (Random.value - 0.5f) * shake;
                shake = Mathf.Max(0f, shake - seconds * Numbers.shakeFade);
            }

            // Unity's Z points the other way from the spec's, so every Z is turned round here.
            var target = new Vector3(shiftX, focusY + shiftY, -shiftX);
            float flat = Mathf.Cos(Numbers.elevation);
            var direction = new Vector3(Mathf.Cos(angle) * flat, Mathf.Sin(Numbers.elevation), -Mathf.Sin(angle) * flat);
            transform.position = target + direction * Numbers.distance;
            transform.LookAt(target);
            view.orthographicSize = halfHeight / zoom;
        }

        private void HideWhatIsOffScreen()
        {
            // A slab's far corner reaches this much higher or lower on screen than its middle.
            float corner = (float)settings.Rules.startSize;
            float reach = view.orthographicSize / Mathf.Cos(Numbers.elevation) + corner * 2f;
            tower.ShowBetween(focusY - reach, focusY + reach);
        }
    }
}
