using System;
using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>One game's card on Home.</summary>
    public sealed class GameCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text detailText;

        public void Show(GameDefinition game, int bestScore, Action onChosen)
        {
            icon.sprite = game.Icon;
            nameText.text = game.DisplayName;
            string type = game.Type == GameType.VsCpu ? "vs CPU" : "Solo";
            detailText.text = $"{type}  |  Best {bestScore}";
            button.onClick.AddListener(() => onChosen());
        }
    }
}
