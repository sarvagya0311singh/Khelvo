using System;
using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>Lets the player choose the difficulty and board, and shows who starts and their record.</summary>
    public sealed class SetupPanel : MonoBehaviour
    {
        [SerializeField, Tooltip("Easy, Medium, Hard.")] private ChoiceButton[] difficultyButtons;
        [SerializeField, Tooltip("Small, Normal, Large.")] private ChoiceButton[] sizeButtons;
        [SerializeField] private TMP_Text firstTurnText;
        [SerializeField] private TMP_Text recordText;
        [SerializeField] private Button startButton;

        private DotsRecord record;
        private CpuDifficulty difficulty;
        private BoardSize size;

        public event Action<CpuDifficulty, BoardSize> Started;

        public void Open(DotsSave save)
        {
            record = save.record;
            difficulty = (CpuDifficulty)save.lastDifficulty;
            size = (BoardSize)save.lastSize;
            firstTurnText.text = DotsText.Starts((Side)save.nextFirstTurn);
            gameObject.SetActive(true);
            Refresh();
        }

        public void Close() => gameObject.SetActive(false);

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

            for (int i = 0; i < sizeButtons.Length; i++)
            {
                var choice = (BoardSize)i;
                sizeButtons[i].Chosen += () =>
                {
                    size = choice;
                    Refresh();
                };
            }

            startButton.onClick.AddListener(() => Started?.Invoke(difficulty, size));
        }

        private void Refresh()
        {
            for (int i = 0; i < difficultyButtons.Length; i++)
            {
                difficultyButtons[i].SetSelected(i == (int)difficulty);
            }

            for (int i = 0; i < sizeButtons.Length; i++)
            {
                sizeButtons[i].SetSelected(i == (int)size);
            }

            recordText.text = DotsText.Record(record, difficulty, size);
        }
    }
}
