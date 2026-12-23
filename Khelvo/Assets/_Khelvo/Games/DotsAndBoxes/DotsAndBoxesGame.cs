using System.Threading.Tasks;
using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>Leads the player through setup, turns and the result, and saves after every line.</summary>
    public sealed class DotsAndBoxesGame : MiniGame
    {
        private enum Step
        {
            Message,
            PlayerTurn,
            CpuTurn,
            Ended
        }

        [SerializeField] private SetupPanel setupPanel;
        [SerializeField] private MatchView view;
        [SerializeField] private BoardInput boardInput;
        [SerializeField] private MessageDialog dialog;

        [Header("Pauses before the CPU draws, in seconds")]
        [SerializeField, Min(0f)] private float firstLinePause = 1.2f;
        [SerializeField, Min(0f)] private float normalPause = 0.6f;
        [SerializeField, Min(0f), Tooltip("When it claims many boxes in a row.")]
        private float extraTurnPause = 0.2f;
        [SerializeField, Min(0f)] private float resultPause = 0.8f;

        private DotsSave save;
        private DotsSession session;
        private Task<int> thinking;
        private Step step = Step.Message;
        private float stepSeconds;
        private float cpuPause;

        public override string RestartWarning => !IsMatchUnfinished
            ? null
            : session.Match.HasPlayerDrawn
                ? "This match will count as a loss."
                : "You will choose the settings again.";

        private bool IsMatchUnfinished => session != null && !session.Match.IsOver;

        public override bool HandleBack()
        {
            if (!dialog.HasOneButton)
            {
                return false;
            }

            dialog.PressFirst();
            return true;
        }

        protected override void OnStartGame()
        {
            save = DotsSave.Load(Context.Save, new SystemRandomSource(), out session);
            if (session != null)
            {
                PlaySeconds = save.match.playSeconds;
                setupPanel.Close();
                ShowMatch();
            }
            else
            {
                OpenSetup();
            }

            if (Context.HasSeenHint)
            {
                ContinueMatch();
            }
            else
            {
                ShowHint();
            }
        }

        protected override void OnRestartGame()
        {
            if (IsMatchUnfinished && session.Match.HasPlayerDrawn)
            {
                save.Count(session, GameOutcome.Lose);
            }

            session = null;
            thinking = null;
            dialog.Close();
            SaveAll();
            OpenSetup();
        }

        protected override void OnPauseGame()
        {
            CancelTouch();
            SaveAll();
        }

        protected override void OnQuitGame() => SaveAll();

        protected override void OnTick()
        {
            stepSeconds += Time.unscaledDeltaTime;
            if (step == Step.CpuTurn)
            {
                TickCpuTurn();
            }
            else if (step == Step.Ended && stepSeconds >= resultPause)
            {
                Finish(session.Match.Outcome, DotsText.Result(session.Match));
            }
        }

        private void Awake()
        {
            setupPanel.Close();
            dialog.Close();
            view.Close();
            setupPanel.Started += StartMatch;
            boardInput.Pointed += OnPointed;
            boardInput.Released += OnReleased;
        }

        private void SetStep(Step next)
        {
            step = next;
            stepSeconds = 0f;
        }

        private void OpenSetup()
        {
            SetStep(Step.Message);
            SetStatus(null, null);
            view.Close();
            setupPanel.Open(save);
        }

        private void ShowHint() => dialog.Show("How to play",
            "Take turns drawing a line between two dots.\n\n"
            + "Draw the fourth side of a box to claim it and get an extra turn.\n\n"
            + "Touch near a line, slide to change it, and lift your finger to draw it. "
            + "Slide off the board to cancel.\n\n"
            + "Most boxes wins!",
            "Got it", () =>
            {
                Context.MarkHintSeen();
                ContinueMatch();
            });

        private void StartMatch(CpuDifficulty difficulty, BoardSize size)
        {
            save.lastDifficulty = (int)difficulty;
            save.lastSize = (int)size;
            session = new DotsSession(size, difficulty, (Side)save.nextFirstTurn, new SystemRandomSource());
            SaveAll();
            setupPanel.Close();
            view.ShowMessage(string.Empty);
            ShowMatch();
            ContinueMatch();
        }

        // Also runs after the hint or when a saved match opens. Without a match, setup is already showing.
        private void ContinueMatch()
        {
            if (session == null)
            {
                return;
            }

            if (session.IsCpuTurn)
            {
                StartCpuTurn(session.Match.Lines.Count == 0 ? firstLinePause : normalPause);
            }
            else
            {
                SetStep(Step.PlayerTurn);
            }
        }

        private void OnPointed(Vector2 position)
        {
            if (State == GameState.Running && step == Step.PlayerTurn)
            {
                view.Board.ShowPreview(view.Board.LineAt(position));
            }
            else
            {
                // A finger that landed too early must not draw a line when the turn changes.
                boardInput.Cancel();
            }
        }

        private void OnReleased(Vector2 position)
        {
            if (State != GameState.Running || step != Step.PlayerTurn)
            {
                return;
            }

            int line = view.Board.LineAt(position);
            view.Board.ShowPreview(LinePicker.None);
            if (line != LinePicker.None)
            {
                Context.Haptics.Tap();
                AfterLine(session.PlayPlayer(line));
            }
        }

        private void CancelTouch()
        {
            boardInput.Cancel();
            if (session != null)
            {
                view.Board.ShowPreview(LinePicker.None);
            }
        }

        private void StartCpuTurn(float pause)
        {
            cpuPause = pause;
            SetStep(Step.CpuTurn);
            if (!session.HasCpuChoice)
            {
                // The CPU thinks in the background, so the screen never freezes.
                DotsSession current = session;
                CpuView seen = session.ViewForCpu();
                thinking = Task.Run(() => current.Think(seen));
            }
        }

        private void TickCpuTurn()
        {
            if (!session.HasCpuChoice)
            {
                if (!thinking.IsCompleted)
                {
                    return;
                }

                session.KeepCpuChoice(ReadChoice());
                thinking = null;
                SaveAll();
            }

            if (stepSeconds >= cpuPause)
            {
                AfterLine(session.PlayCpu());
            }
        }

        private int ReadChoice()
        {
            if (thinking.Status == TaskStatus.RanToCompletion)
            {
                return thinking.Result;
            }

            // Should never happen. If it does, the match can still go on.
            Debug.LogException(thinking.Exception);
            return new MediumCpu().Choose(session.ViewForCpu(), new SystemRandomSource());
        }

        private void AfterLine(int claimed)
        {
            DotsMatch match = session.Match;
            if (match.IsOver)
            {
                save.Count(session, match.Outcome);
            }

            // Save before showing anything, so closing the app at any moment keeps this line.
            SaveAll();
            view.ShowMessage(claimed > 0 && !match.IsOver ? "Extra turn!" : string.Empty);
            ShowMatch();

            if (match.IsOver)
            {
                SetStep(Step.Ended);
            }
            else if (match.Turn == Side.Cpu)
            {
                StartCpuTurn(claimed > 0 ? extraTurnPause : normalPause);
            }
            else
            {
                SetStep(Step.PlayerTurn);
            }
        }

        private void ShowMatch()
        {
            SetScore(session.Match.ScoreOf(Side.Player));
            view.Show(session.Match, session.Difficulty);
            SetStatus($"{session.Match.ScoreOf(Side.Player)} - {session.Match.ScoreOf(Side.Cpu)}",
                $"You vs CPU ({session.Difficulty})");
        }

        private void SaveAll()
        {
            save.SetMatch(session, PlaySeconds);
            Context.Save.Write(DotsSave.Version, save);
        }
    }
}
