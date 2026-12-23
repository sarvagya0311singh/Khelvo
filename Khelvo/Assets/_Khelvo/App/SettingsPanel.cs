using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>Sound and vibration switches, and the way to the credits.</summary>
    public sealed class SettingsPanel : MonoBehaviour
    {
        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private Button soundButton;
        [SerializeField] private TMP_Text soundText;
        [SerializeField] private Button vibrationButton;
        [SerializeField] private TMP_Text vibrationText;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private CreditsPanel creditsPanel;

        private PlayerProfile Profile => AppSession.Profile;

        public bool IsOpen => gameObject.activeSelf;

        public void Open()
        {
            gameObject.SetActive(true);
            Refresh();
        }

        public void Close()
        {
            creditsPanel.Close();
            gameObject.SetActive(false);
        }

        /// <summary>The back button closes the credits first, then this panel.</summary>
        public void GoBack()
        {
            if (creditsPanel.IsOpen)
            {
                creditsPanel.Close();
            }
            else
            {
                Close();
            }
        }

        private void Awake()
        {
            soundButton.onClick.AddListener(ToggleSound);
            vibrationButton.onClick.AddListener(ToggleVibration);
            closeButton.onClick.AddListener(Close);
            creditsButton.onClick.AddListener(creditsPanel.Open);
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
            ShowSwitch(soundText, "Sound", Profile.SoundOn);
            ShowSwitch(vibrationText, "Vibration", Profile.VibrationOn);
        }

        private void ShowSwitch(TMP_Text label, string title, bool isOn)
        {
            label.text = $"{title}: {(isOn ? "On" : "Off")}";
            label.color = theme.GetColor(isOn ? ThemeColor.Accent : ThemeColor.SecondaryText);
        }
    }
}
