using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>
    /// Makes a card fade in and rise when the lobby opens, and shrink and brighten while it is pressed.
    /// It moves only the picture inside the card, so the card can be tapped at once and the layout stays still.
    /// </summary>
    public sealed class CardMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        /// <summary>All cards are in place after this time.</summary>
        public const float LongestEntrance = RiseSeconds + StepSeconds * MostSteps;

        private const float RiseSeconds = 0.24f;
        private const float StepSeconds = 0.03f;
        private const int MostSteps = 4;
        private const float LongestFrame = 1f / 30f;

        [SerializeField] private RectTransform visual;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private Graphic edge;
        [SerializeField] private float riseDistance = 60f;
        [SerializeField, Range(0.8f, 1f)] private float pressedScale = 0.96f;
        [SerializeField, Range(0f, 1f), Tooltip("How far the border goes towards white.")] private float pressedLight = 0.6f;
        [SerializeField, Min(0.01f)] private float pressSeconds = 0.08f;

        private Color edgeColor;
        private int order;
        private float seconds;
        private bool isPressed;
        private float press;

        /// <summary>From 0 (hidden) to 1 (in place). Later cards start a little later.</summary>
        public static float Entrance(float seconds, int order)
        {
            float part = Mathf.Clamp01((seconds - Mathf.Min(order, MostSteps) * StepSeconds) / RiseSeconds);
            float left = 1f - part;
            return 1f - left * left * left;
        }

        public void Begin(int cardOrder, Color color)
        {
            order = cardOrder;
            edgeColor = color;
            seconds = 0f;
            Apply();
        }

        public void OnPointerDown(PointerEventData eventData) => isPressed = true;

        public void OnPointerUp(PointerEventData eventData) => isPressed = false;

        public void OnPointerExit(PointerEventData eventData) => isPressed = false;

        private void Update()
        {
            float pressTarget = isPressed ? 1f : 0f;
            if (seconds >= LongestEntrance && Mathf.Approximately(press, pressTarget))
            {
                return;
            }

            float step = Mathf.Min(Time.unscaledDeltaTime, LongestFrame);
            seconds += step;
            press = Mathf.MoveTowards(press, pressTarget, step / pressSeconds);
            Apply();
        }

        private void Apply()
        {
            float entrance = Entrance(seconds, order);
            group.alpha = entrance;
            visual.anchoredPosition = Vector2.down * (riseDistance * (1f - entrance));
            visual.localScale = Vector3.one * Mathf.Lerp(1f, pressedScale, press);
            edge.color = Color.Lerp(edgeColor, Color.white, press * pressedLight);
        }
    }
}
