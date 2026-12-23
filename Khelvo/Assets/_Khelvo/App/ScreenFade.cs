using System;
using UnityEngine;

namespace Khelvo.App
{
    /// <summary>A short fade between the lobby and a game. The scene starts covered until Open is called.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ScreenFade : MonoBehaviour
    {
        private const float OpenSeconds = 0.15f;
        private const float CloseSeconds = 0.12f;

        // The first frame after loading can be long. It must not swallow the whole fade.
        private const float LongestStep = 1f / 30f;

        private CanvasGroup cover;
        private float target = 1f;
        private Action afterClosing;

        public void Open()
        {
            target = 0f;
            cover.blocksRaycasts = false;
        }

        /// <summary>Covers the screen, then does the next thing.</summary>
        public void Close(Action next)
        {
            target = 1f;
            cover.blocksRaycasts = true;
            afterClosing = next;
        }

        private void Awake()
        {
            cover = GetComponent<CanvasGroup>();
            cover.alpha = 1f;
        }

        private void Update()
        {
            float step = Mathf.Min(Time.unscaledDeltaTime, LongestStep);
            cover.alpha = Mathf.MoveTowards(cover.alpha, target, step / (target > 0f ? CloseSeconds : OpenSeconds));
            if (afterClosing != null && cover.alpha >= 1f)
            {
                Action next = afterClosing;
                afterClosing = null;
                next();
            }
        }
    }
}
