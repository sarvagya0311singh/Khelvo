using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>Sound and vibration switches.</summary>
    public sealed class SettingsPanel : MonoBehaviour
    {
        [SerializeField] private Button soundButton;
        [SerializeField] private TMP_Text soundText;
        [SerializeField] private Button vibrationButton;
        [SerializeField] private TMP_Text vibrationText;
        [SerializeField] private Button closeButton;

        private PlayerProfile Profile => AppSession.Profile;

        public bool IsOpen => gameObject.activeSelf;

        public void Open()
        {
            gameObject.SetActive(true);
            Refresh();
        }

        public void Close() => gameObject.SetActive(false);

        private void Awake()
        {
            soundButton.onClick.AddListener(ToggleSound);
            vibrationButton.onClick.AddListener(ToggleVibration);
            closeButton.onClick.AddListener(Close);
        }

        private void ToggleSound()
        {
            Profile.SoundOn = !Profile.SoundOn;
            Refresh();
        }

        private void ToggleVibration()
        {
            Profile.VibrationOn = !Profile.VibrationOn;
            Refresh();
        }

        private void Refresh()
        {
            soundText.text = Profile.SoundOn ? "Sound: On" : "Sound: Off";
            vibrationText.text = Profile.VibrationOn ? "Vibration: On" : "Vibration: Off";
        }
    }
}
