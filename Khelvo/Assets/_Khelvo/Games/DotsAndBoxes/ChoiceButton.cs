using System;
using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>One button in a group where only one can be chosen.</summary>
    public sealed class ChoiceButton : MonoBehaviour
    {
        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;

        public event Action Chosen;

        public void SetSelected(bool isSelected)
        {
            background.color = theme.GetColor(isSelected ? ThemeColor.Accent : ThemeColor.EmptyCell);
            label.color = theme.GetColor(isSelected ? ThemeColor.TextOnAccent : ThemeColor.Text);
        }

        private void Awake() => button.onClick.AddListener(() => Chosen?.Invoke());
    }
}
