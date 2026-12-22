using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Reports when a finger first touches the play area, with the exact time of the touch. It ignores
    /// buttons, messages, the top bar, and any extra finger while another is still down.
    /// In the Editor, a mouse click or the space bar also works.
    /// </summary>
    public sealed class TapInput : MonoBehaviour
    {
        private readonly HashSet<int> fingersDown = new HashSet<int>();
        private readonly List<RaycastResult> hits = new List<RaycastResult>();

        /// <summary>Gives the time on the same clock as <see cref="Time.realtimeSinceStartupAsDouble"/>.</summary>
        public event Action<double> Tapped;

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
            Touch.onFingerDown += OnFingerDown;
            Touch.onFingerUp += OnFingerUp;
        }

        private void OnDisable()
        {
            Touch.onFingerDown -= OnFingerDown;
            Touch.onFingerUp -= OnFingerUp;
            EnhancedTouchSupport.Disable();
            fingersDown.Clear();
        }

        // Android can hide a finger's "up" while the app is in the background.
        private void OnApplicationFocus(bool hasFocus) => fingersDown.Clear();

        private void OnFingerDown(Finger finger)
        {
            bool isFirstFinger = fingersDown.Count == 0;
            fingersDown.Add(finger.index);
            if (isFirstFinger && !IsOverUi(finger.screenPosition))
            {
                Tapped?.Invoke(finger.currentTouch.startTime);
            }
        }

        private void OnFingerUp(Finger finger) => fingersDown.Remove(finger.index);

        private bool IsOverUi(Vector2 position)
        {
            EventSystem events = EventSystem.current;
            if (events == null)
            {
                return false;
            }

            hits.Clear();
            events.RaycastAll(new PointerEventData(events) { position = position }, hits);
            return hits.Count > 0;
        }

#if UNITY_EDITOR
        private void Update()
        {
            Mouse mouse = Mouse.current;
            bool isClick = mouse != null && mouse.leftButton.wasPressedThisFrame
                && !IsOverUi(mouse.position.ReadValue());
            bool isSpace = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
            if (isClick || isSpace)
            {
                Tapped?.Invoke(Time.realtimeSinceStartupAsDouble);
            }
        }
#endif
    }
}
