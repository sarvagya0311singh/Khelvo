using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>
    /// Reports swipes. Touches come from events, not once per frame, so a swipe that starts and
    /// ends within one frame still counts. In the Editor, a mouse or the arrow keys also work.
    /// </summary>
    public sealed class SwipeInput : MonoBehaviour
    {
        private const int MouseId = -1;

        [SerializeField, Range(0.01f, 0.2f), Tooltip("Swipe length needed, as a part of the screen width.")]
        private float minSwipe = 0.05f;

        [SerializeField, Tooltip("Swipes that start outside it, such as on the top bar, are ignored.")] private RectTransform area;

        private readonly SwipeDetector detector = new SwipeDetector();

        public event Action<MoveDirection> Swiped;

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
            Touch.onFingerDown += OnFingerDown;
            Touch.onFingerMove += OnFingerMove;
            Touch.onFingerUp += OnFingerUp;
        }

        private void OnDisable()
        {
            Touch.onFingerDown -= OnFingerDown;
            Touch.onFingerMove -= OnFingerMove;
            Touch.onFingerUp -= OnFingerUp;
            EnhancedTouchSupport.Disable();
            detector.Clear();
        }

        private void OnFingerDown(Finger finger) => Press(finger.index, finger.screenPosition);

        private void OnFingerMove(Finger finger) => Track(finger.index, finger.screenPosition);

        private void OnFingerUp(Finger finger)
        {
            Track(finger.index, finger.screenPosition);
            detector.Release(finger.index);
        }

        private void Press(int id, Vector2 position)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(area, position))
            {
                detector.Press(id, position.x, position.y);
            }
        }

        private void Track(int id, Vector2 position)
        {
            float minDistance = minSwipe * Mathf.Min(Screen.width, Screen.height);
            if (detector.TryMove(id, position.x, position.y, minDistance, out MoveDirection direction))
            {
                Swiped?.Invoke(direction);
            }
        }

#if UNITY_EDITOR
        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                Vector2 position = mouse.position.ReadValue();
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    Press(MouseId, position);
                }

                Track(MouseId, position);
                if (mouse.leftButton.wasReleasedThisFrame)
                {
                    detector.Release(MouseId);
                }
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return;
            }

            if (keyboard.upArrowKey.wasPressedThisFrame) Swiped?.Invoke(MoveDirection.Up);
            if (keyboard.downArrowKey.wasPressedThisFrame) Swiped?.Invoke(MoveDirection.Down);
            if (keyboard.leftArrowKey.wasPressedThisFrame) Swiped?.Invoke(MoveDirection.Left);
            if (keyboard.rightArrowKey.wasPressedThisFrame) Swiped?.Invoke(MoveDirection.Right);
        }
#endif
    }
}
