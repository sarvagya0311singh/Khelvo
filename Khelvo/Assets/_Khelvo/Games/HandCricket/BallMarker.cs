using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.HandCricket
{
    /// <summary>A small circle that shows what happened on one ball.</summary>
    public sealed class BallMarker : MonoBehaviour
    {
        // The theme's strong pink number tile. It stands out from the other markers.
        private const int WicketColorLevel = 8;

        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text label;

        public void Show(CompletedBall ball)
        {
            Color color = ball.IsWicket ? theme.GetTileColor(WicketColorLevel) : theme.GetColor(ThemeColor.EmptyCell);
            background.color = color;
            label.color = theme.GetReadableTextColor(color);
            label.text = ball.IsWicket ? "W" : ball.Runs.ToString();
        }

        public void ShowEmpty()
        {
            background.color = theme.GetColor(ThemeColor.Board);
            label.text = string.Empty;
        }
    }
}
