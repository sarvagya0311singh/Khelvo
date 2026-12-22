using System.Collections.Generic;
using Khelvo.Core;
using TMPro;
using UnityEngine;

namespace Khelvo.Games.HandCricket
{
    /// <summary>Draws the scoreboard, both hands, the message line and the last six balls.</summary>
    public sealed class MatchView : MonoBehaviour
    {
        [SerializeField] private SidePanel playerPanel;
        [SerializeField] private SidePanel cpuPanel;
        [SerializeField] private TMP_Text situationText;
        [SerializeField] private HandView playerHand;
        [SerializeField] private HandView cpuHand;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private BallMarker[] markers;
        [SerializeField] private GameObject[] matchOnlyParts;

        public void ShowToss()
        {
            SetMatchPartsVisible(false);
            HideHands();
        }

        public void ShowMatch(HandCricketMatch match, CpuDifficulty difficulty)
        {
            SetMatchPartsVisible(true);
            ShowPanel(playerPanel, "You", match, Side.Player);
            ShowPanel(cpuPanel, $"CPU ({difficulty})", match, Side.Cpu);
            situationText.text = HandCricketText.Situation(match);
            ShowMarkers(match.Balls);
        }

        public void HideHands()
        {
            playerHand.Hide();
            cpuHand.Hide();
        }

        public void ShowHands(int playerPick, int cpuPick)
        {
            playerHand.Show(playerPick);
            cpuHand.Show(cpuPick);
        }

        public void ShowMessage(string message) => messageText.text = message;

        private static void ShowPanel(SidePanel panel, string sideName, HandCricketMatch match, Side side)
        {
            bool isBatting = match.Batter == side;
            panel.Show(sideName, match.ScoreOf(side), match.Rules, isBatting, match.IsSecondInnings);
        }

        private void SetMatchPartsVisible(bool isVisible)
        {
            foreach (GameObject part in matchOnlyParts)
            {
                part.SetActive(isVisible);
            }
        }

        private void ShowMarkers(IReadOnlyList<CompletedBall> balls)
        {
            int first = Mathf.Max(0, balls.Count - markers.Length);
            for (int i = 0; i < markers.Length; i++)
            {
                if (first + i < balls.Count)
                {
                    markers[i].Show(balls[first + i]);
                }
                else
                {
                    markers[i].ShowEmpty();
                }
            }
        }
    }
}
