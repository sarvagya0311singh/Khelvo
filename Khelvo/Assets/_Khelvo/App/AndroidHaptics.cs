using Khelvo.Core;
using UnityEngine;

namespace Khelvo.App
{
    /// <summary>
    /// Uses Android's own touch vibrations. It needs no permission. It does nothing in the
    /// Editor, when the player turns vibration off, or when the phone's touch vibration is off.
    /// </summary>
    public sealed class AndroidHaptics : IHaptics
    {
        private readonly PlayerProfile profile;

        public AndroidHaptics(PlayerProfile profile) => this.profile = profile;

        public void Tap() => Play(3); // android.view.HapticFeedbackConstants.KEYBOARD_TAP

        public void Strong() => Play(0); // android.view.HapticFeedbackConstants.LONG_PRESS

        private void Play(int effect)
        {
            if (!profile.VibrationOn)
            {
                return;
            }

#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidJavaObject activity = UnityEngine.Android.AndroidApplication.currentActivity;
            activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
            {
                using AndroidJavaObject window = activity.Call<AndroidJavaObject>("getWindow");
                using AndroidJavaObject view = window.Call<AndroidJavaObject>("getDecorView");
                view.Call<bool>("performHapticFeedback", effect);
            }));
#endif
        }
    }
}
