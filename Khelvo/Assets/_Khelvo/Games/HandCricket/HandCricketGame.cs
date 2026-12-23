using System;
using Khelvo.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.Games.HandCricket
{
    /// <summary>Leads the player through setup, toss, both innings and the result, and saves on the way.</summary>
    public sealed class HandCricketGame : MiniGame
    {
        private enum Step
        {
            Message,
            TossPick,
            BallPick,
            Reveal
        }

        [SerializeField] private SetupPanel setupPanel;
        [SerializeField] private MatchView view;
        [SerializeField] private NumberPad numberPad;
        [SerializeField] private MessageDialog dialog;
        [SerializeField, Tooltip("Covers the screen during a reveal, so a tap skips the wait.")]
        private Button skipButton;
        [SerializeField, Min(0f)] private float resultDelay = 0.3f;
        [SerializeField, Min(0f)] private float revealSeconds = 1.1f;

        private readonly IRandomSource random = new SystemRandomSource();
        private HandCricketSave save;
        private HandCricketSession session;
        private Toss toss;
        private CpuDifficulty difficulty;
        private MatchFormat format;
        private bool playerCalledOdd;

        private Step step = Step.Message;
        private float revealTime;
        private string revealResult;
        private Action afterReveal;

        public override string RestartWarning => !IsMatchUnfinished
            ? null
            : session.Match.Balls.Count > 0
                ? "This match will count as a loss."
                : "There will be a new toss.";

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
            save = HandCricketSave.Load(Context.Save, random, out session);
            if (session != null)
            {
                PlaySeconds = save.match.playSeconds;
                SetScore(session.Match.ScoreOf(Side.Player).Runs);
                setupPanel.Close();
                view.HideHands();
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
            if (IsMatchUnfinished && session.Match.Balls.Count > 0)
            {
                save.record.Add(session.Difficulty, GameOutcome.Lose);
            }

            session = null;
            dialog.Close();
            SaveAll();
            OpenSetup();
        }

        protected override void OnPauseGame() => SaveAll();

        protected override void OnQuitGame() => SaveAll();

        protected override void OnTick()
        {
            if (step != Step.Reveal)
            {
                return;
            }

            revealTime += Time.unscaledDeltaTime;
            if (revealTime >= resultDelay)
            {
                view.ShowMessage(revealResult);
            }

            if (revealTime >= revealSeconds)
            {
                EndReveal();
            }
        }

        private void Awake()
        {
            setupPanel.Close();
            dialog.Close();
            SetStep(Step.Message);
            setupPanel.Started += StartToss;
            numberPad.Picked += OnPicked;
            skipButton.onClick.AddListener(SkipReveal);
        }

        private void SetStep(Step next)
        {
            step = next;
            numberPad.SetOpen(next == Step.TossPick || next == Step.BallPick);
            skipButton.gameObject.SetActive(next == Step.Reveal);
        }

        private void OpenSetup()
        {
            SetStep(Step.Message);
            SetStatus(null, null);
            view.ShowToss();
            view.ShowMessage(string.Empty);
            setupPanel.Open(save.record, (CpuDifficulty)save.lastDifficulty, (MatchFormat)save.lastFormat);
        }

        private void ShowHint() => dialog.Show("How to play",
            "You and the CPU each pick a number from 1 to 6.\n\n"
            + "Different numbers: the batter scores the number they picked.\n\n"
            + "Same number: the batter is OUT!\n\n"
            + "Score more than the CPU to win.",
            "Got it", () =>
            {
                Context.MarkHintSeen();
                ContinueMatch();
            });

        private void StartToss(CpuDifficulty chosenDifficulty, MatchFormat chosenFormat)
        {
            difficulty = chosenDifficulty;
            format = chosenFormat;
            save.lastDifficulty = (int)difficulty;
            save.lastFormat = (int)format;
            SaveAll();

            setupPanel.Close();
            toss = new Toss(random);
            dialog.Show("Toss", "You and the CPU will each pick a number.\nWill the total be odd or even?",
                "Odd", () => CallToss(true), "Even", () => CallToss(false));
        }

        private void CallToss(bool isOdd)
        {
            playerCalledOdd = isOdd;
            view.ShowMessage($"You called {(isOdd ? "odd" : "even")}. Pick a number!");
            SetStep(Step.TossPick);
        }

        private void OnPicked(int number)
        {
            if (State != GameState.Running)
            {
                return;
            }

            if (step == Step.TossPick)
            {
                PlayToss(number);
            }
            else if (step == Step.BallPick)
            {
                PlayBall(number);
            }
        }

        private void PlayToss(int number)
        {
            int total = number + toss.CpuNumber;
            string sum = $"{number} + {toss.CpuNumber} = {total}, {(total % 2 == 0 ? "even" : "odd")}";
            view.ShowHands(number, toss.CpuNumber);

            if (toss.DoesPlayerWin(playerCalledOdd, number))
            {
                StartReveal(sum, () => dialog.Show("You won the toss!", sum,
                    "Bat first", () => StartMatch(Side.Player), "Bowl first", () => StartMatch(Side.Cpu)));
                return;
            }

            Side firstBatter = toss.ChooseFirstBatterForCpu();
            string choice = firstBatter == Side.Cpu ? "bat" : "bowl";
            CreateSession(firstBatter);
            StartReveal(sum, () => dialog.Show("CPU won the toss", $"{sum}\n\nThe CPU chose to {choice} first.",
                "Start", BeginMatch));
        }

        private void StartMatch(Side firstBatter)
        {
            CreateSession(firstBatter);
            BeginMatch();
        }

        private void CreateSession(Side firstBatter)
        {
            session = new HandCricketSession(format, difficulty, firstBatter, random);
            SaveAll();
        }

        private void BeginMatch()
        {
            ShowMatch();
            ContinueMatch();
        }

        // Also runs after a hint or when a saved match opens. Without a match, setup is already showing.
        private void ContinueMatch()
        {
            if (session == null)
            {
                return;
            }

            if (session.Match.IsInningsBreak)
            {
                SetStep(Step.Message);
                dialog.Show("Innings break", HandCricketText.Break(session.Match), "Continue", WaitForPick);
                return;
            }

            WaitForPick();
        }

        private void WaitForPick()
        {
            view.HideHands();
            view.ShowMessage(session.Match.Batter == Side.Player
                ? "You bat. CPU is ready. Pick a number!"
                : "You bowl. CPU is ready. Pick a number!");
            SetStep(Step.BallPick);
        }

        private void PlayBall(int number)
        {
            CompletedBall ball = session.PlayBall(number);
            HandCricketMatch match = session.Match;
            if (match.IsOver)
            {
                save.record.Add(session.Difficulty, match.Outcome);
            }

            // Save before the reveal, so closing the app at any moment keeps this ball.
            SaveAll();
            Context.Haptics.Tap();
            view.ShowHands(ball.PlayerPick, ball.CpuPick);
            StartReveal(HandCricketText.Ball(ball), AfterBall);
        }

        private void AfterBall()
        {
            if (session.Match.IsOver)
            {
                Finish(session.Match.Outcome, HandCricketText.Result(session.Match));
            }
            else
            {
                ContinueMatch();
            }
        }

        private void StartReveal(string result, Action next)
        {
            view.ShowMessage(string.Empty);
            revealTime = 0f;
            revealResult = result;
            afterReveal = next;
            SetStep(Step.Reveal);
        }

        // The first moment cannot be skipped, so a double tap does not hide the numbers.
        private void SkipReveal()
        {
            if (State == GameState.Running && step == Step.Reveal && revealTime >= resultDelay)
            {
                EndReveal();
            }
        }

        private void EndReveal()
        {
            SetStep(Step.Message);
            if (session != null)
            {
                SetScore(session.Match.ScoreOf(Side.Player).Runs);
                ShowMatch();
            }

            afterReveal();
        }

        private void ShowMatch()
        {
            HandCricketMatch match = session.Match;
            view.ShowMatch(match, session.Difficulty);
            SetStatus($"{match.ScoreOf(Side.Player).Runs} - {match.ScoreOf(Side.Cpu).Runs}",
                $"You vs CPU ({session.Difficulty})");
        }

        private void SaveAll()
        {
            save.SetMatch(IsMatchUnfinished ? session : null, PlaySeconds);
            Context.Save.Write(HandCricketSave.Version, save);
        }
    }
}
