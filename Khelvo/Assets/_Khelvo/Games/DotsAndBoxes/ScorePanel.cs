using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>One side's name, symbol and boxes. It has a border while it is that side's turn.</summary>
    public sealed class ScorePanel : MonoBehaviour
    {
        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private Image border;
        [SerializeField] private Image symbol;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text scoreText;

        public void Show(SideStyle style, Side side, string sideName, int score, bool isTurn)
        {
            symbol.sprite = style.SymbolOf(side);
            symbol.color = style.ColorOf(side);
            border.color = isTurn ? style.ColorOf(side) : theme.GetColor(ThemeColor.Surface);
            nameText.text = sideName;
            scoreText.text = score.ToString();
        }
    }
}
