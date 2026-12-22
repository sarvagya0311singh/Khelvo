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

        private void OnFingerDown(Finger finger) =>
            detector.Press(finger.index, finger.screenPosition.x, finger.screenPosition.y);

        private void OnFingerMove(Finger finger) => Track(finger.index, finger.screenPosition);

        private void OnFingerUp(Finger finger)
        {
            Track(finger.index, finger.screenPosition);
            detector.Release(finger.index);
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
                    detector.Press(MouseId, position.x, position.y);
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
