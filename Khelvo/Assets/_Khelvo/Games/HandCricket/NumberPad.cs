using System;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.HandCricket
{
    /// <summary>The six number buttons.</summary>
    public sealed class NumberPad : MonoBehaviour
    {
        [SerializeField, Tooltip("In order, from 1 to 6.")] private Button[] buttons;

        public event Action<int> Picked;

        public void SetOpen(bool isOpen)
        {
            foreach (Button button in buttons)
            {
                button.interactable = isOpen;
            }
        }

        private void Awake()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                int number = i + 1;
                buttons[i].onClick.AddListener(() => Picked?.Invoke(number));
            }
        }
    }
}
