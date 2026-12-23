using System;
using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.HandCricket
{
    /// <summary>Lets the player choose the difficulty and format, and shows their record.</summary>
    public sealed class SetupPanel : MonoBehaviour
    {
        [SerializeField, Tooltip("Easy, Medium, Hard.")] private ChoiceButton[] difficultyButtons;
        [SerializeField, Tooltip("Quick, Classic.")] private ChoiceButton[] formatButtons;
        [SerializeField] private TMP_Text recordText;
        [SerializeField] private Button startButton;
        [SerializeField, Tooltip("Parts of the match that must not show through.")] private GameObject[] hiddenBehind;

        private HandCricketRecord record;
        private CpuDifficulty difficulty;
        private MatchFormat format;

        public event Action<CpuDifficulty, MatchFormat> Started;

        public void Open(HandCricketRecord playerRecord, CpuDifficulty lastDifficulty, MatchFormat lastFormat)
        {
            record = playerRecord;
            difficulty = lastDifficulty;
            format = lastFormat;
            SetShown(true);
            Refresh();
        }

        public void Close() => SetShown(false);

        private void SetShown(bool isShown)
        {
            gameObject.SetActive(isShown);
            foreach (GameObject part in hiddenBehind)
            {
                part.SetActive(!isShown);
            }
        }

        private void Awake()
        {
            for (int i = 0; i < difficultyButtons.Length; i++)
            {
                var choice = (CpuDifficulty)i;
                difficultyButtons[i].Chosen += () =>
                {
                    difficulty = choice;
                    Refresh();
                };
            }

            for (int i = 0; i < formatButtons.Length; i++)
            {
                var choice = (MatchFormat)i;
                formatButtons[i].Chosen += () =>
                {
                    format = choice;
                    Refresh();
                };
            }

            startButton.onClick.AddListener(() => Started?.Invoke(difficulty, format));
        }

        private void Refresh()
        {
            for (int i = 0; i < difficultyButtons.Length; i++)
            {
                difficultyButtons[i].SetSelected(i == (int)difficulty);
            }

            for (int i = 0; i < formatButtons.Length; i++)
            {
                formatButtons[i].SetSelected(i == (int)format);
            }

            recordText.text = HandCricketText.Record(record, difficulty);
        }
    }
}
