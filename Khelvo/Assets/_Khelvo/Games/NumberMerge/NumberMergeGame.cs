using System.Collections;
using System.Collections.Generic;
using Khelvo.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.NumberMerge
{
    /// <summary>Connects the rules, the board on screen, the swipes and the save file.</summary>
    public sealed class NumberMergeGame : MiniGame
    {
        private const int SaveVersion = 1;

        [SerializeField] private BoardView board;
        [SerializeField] private SwipeInput swipeInput;
        [SerializeField] private GameObject hintPanel;
        [SerializeField] private Button hintButton;
        [SerializeField] private GameObject winPanel;
        [SerializeField] private Button keepGoingButton;
        [SerializeField] private Button finishButton;

        private readonly Queue<MoveDirection> waitingSwipes = new Queue<MoveDirection>();
        private readonly IRandomSource random = new SystemRandomSource();
        private NumberMergeRules rules;
        private bool isAnimating;

        private bool IsMessageOpen => hintPanel.activeSelf || winPanel.activeSelf;

        public override bool HandleBack()
        {
            if (hintPanel.activeSelf)
            {
                CloseHint();
                return true;
            }

            if (winPanel.activeSelf)
            {
                KeepGoing();
                return true;
            }

            return false;
        }

        protected override void OnStartGame()
        {
            if (Context.Save.TryLoad(SaveVersion, out NumberMergeState saved, NumberMergeRules.IsValid))
            {
                rules = new NumberMergeRules(random, saved);
                PlaySeconds = saved.playSeconds;
                SetScore(rules.Score);
            }
            else
            {
                rules = new NumberMergeRules(random);
            }

            ShowBoard();
            hintPanel.SetActive(!Context.HasSeenHint);
            CheckForEnd();
        }

        protected override void OnRestartGame()
        {
            rules = new NumberMergeRules(random);
            SaveMatch();
            ShowBoard();
        }

        protected override void OnPauseGame() => SaveMatch();

        protected override void OnQuitGame()
        {
            if (State != GameState.Finished)
            {
                SaveMatch();
            }
        }

        protected override void OnTick()
        {
            while (!isAnimating && !IsMessageOpen && State == GameState.Running && waitingSwipes.Count > 0)
            {
                PlayMove(waitingSwipes.Dequeue());
            }
        }

        private void Awake()
        {
            hintPanel.SetActive(false);
            winPanel.SetActive(false);
            hintButton.onClick.AddListener(CloseHint);
            keepGoingButton.onClick.AddListener(KeepGoing);
            finishButton.onClick.AddListener(FinishAfterWin);
            swipeInput.Swiped += OnSwiped;
        }

        private void OnSwiped(MoveDirection direction)
        {
            if (State == GameState.Running && !IsMessageOpen)
            {
                waitingSwipes.Enqueue(direction);
            }
        }

        private void PlayMove(MoveDirection direction)
        {
            MoveResult move = rules.Move(direction);
            if (!move.Moved)
            {
                return;
            }

            // Save before animating, so closing the app at any moment keeps this move.
            SaveMatch();
            SetScore(rules.Score);
            if (move.ScoreGained > 0)
            {
                Context.Haptics.Tap();
            }

            isAnimating = true;
            StartCoroutine(AnimateMove(move));
        }

        private IEnumerator AnimateMove(MoveResult move)
        {
            yield return board.Animate(move, rules, () => waitingSwipes.Count > 0);

            // The player may have paused during the animation. Wait, so the end is not missed.
            while (State == GameState.Paused)
            {
                yield return null;
            }

            isAnimating = false;
            CheckForEnd();
        }

        private void CheckForEnd()
        {
            if (rules.ShouldShowWin)
            {
                waitingSwipes.Clear();
                winPanel.SetActive(true);
            }
            else if (rules.IsGameOver)
            {
                EndMatch();
            }
        }

        private void KeepGoing()
        {
            winPanel.SetActive(false);
            rules.AnswerWin();
            SaveMatch();
            CheckForEnd();
        }

        private void FinishAfterWin()
        {
            winPanel.SetActive(false);
            EndMatch();
        }

        private void EndMatch()
        {
            waitingSwipes.Clear();
            Context.Save.Clear();
            Finish(rules.HasWon ? GameOutcome.Win : GameOutcome.Lose);
        }

        private void CloseHint()
        {
            hintPanel.SetActive(false);
            Context.MarkHintSeen();
        }

        private void ShowBoard()
        {
            StopAllCoroutines();
            isAnimating = false;
            waitingSwipes.Clear();
            winPanel.SetActive(false);
            board.ShowNow(rules);
        }

        private void SaveMatch() => Context.Save.Write(SaveVersion, rules.ToState(PlaySeconds));
    }
}
