using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.HandCricket
{
    /// <summary>One side's name, job, score and overs.</summary>
    public sealed class SidePanel : MonoBehaviour
    {
        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text oversText;

        public void Show(string sideName, InningsScore score, FormatRules rules, bool isBatting, bool hasBatted)
        {
            background.color = theme.GetColor(isBatting ? ThemeColor.Accent : ThemeColor.Surface);
            Color textColor = theme.GetColor(isBatting ? ThemeColor.TextOnAccent : ThemeColor.Text);
            nameText.color = scoreText.color = oversText.color = textColor;

            nameText.text = $"{sideName}: {(isBatting ? "batting" : "bowling")}";
            scoreText.text = isBatting || hasBatted ? HandCricketText.Score(score) : "-";
            oversText.text = isBatting || hasBatted
                ? $"{HandCricketText.Overs(score.Balls)} of {rules.Overs} overs"
                : "Yet to bat";
        }
    }
}
