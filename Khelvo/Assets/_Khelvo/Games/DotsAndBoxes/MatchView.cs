using Khelvo.Core;
using TMPro;
using UnityEngine;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>Shows the board, both scores, whose turn it is and short messages.</summary>
    public sealed class MatchView : MonoBehaviour
    {
        [SerializeField] private SideStyle style;
        [SerializeField] private ScorePanel playerPanel;
        [SerializeField] private ScorePanel cpuPanel;
        [SerializeField] private TMP_Text turnText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private BoardView board;

        public BoardView Board => board;

        public void Show(DotsMatch match, CpuDifficulty difficulty)
        {
            gameObject.SetActive(true);
            bool isPlayerTurn = !match.IsOver && match.Turn == Side.Player;
            bool isCpuTurn = !match.IsOver && match.Turn == Side.Cpu;
            playerPanel.Show(style, Side.Player, "You", match.ScoreOf(Side.Player), isPlayerTurn);
            cpuPanel.Show(style, Side.Cpu, $"CPU ({difficulty})", match.ScoreOf(Side.Cpu), isCpuTurn);
            turnText.text = match.IsOver
                ? "Match over"
                : match.Lines.Count == 0 ? DotsText.Starts(match.Turn) : DotsText.Turn(match.Turn);
            board.Show(match, style);
        }

        public void ShowMessage(string message) => messageText.text = message;

        public void Close() => gameObject.SetActive(false);
    }
}
