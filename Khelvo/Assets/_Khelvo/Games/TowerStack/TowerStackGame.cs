using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>Connects the rules, the exact clock, taps, the picture and the save file.</summary>
    public sealed class TowerStackGame : MiniGame
    {
        private enum Step
        {
            Hint,
            Countdown,
            Moving,
            Missing
        }

        [SerializeField] private TowerStackSettings settings;
        [SerializeField] private TowerView tower;
        [SerializeField] private SkyCamera skyCamera;
        [SerializeField] private SkyView sky;
        [SerializeField] private TapInput tapInput;
        [SerializeField] private TowerHud hud;

        private readonly BlockClock clock = new BlockClock();
        private TowerSave save;
        private TowerRules rules;
        private int bestScoreBefore;

        private Step step;
        private float stepSeconds;
        private bool needsCountdown;
        private double realTimeOffset;

        // One steady time for the whole frame, on the same clock as the touch times.
        private double FrameTime => Time.unscaledTimeAsDouble + realTimeOffset;

        public override bool HandleBack()
        {
            if (!hud.IsHintOpen)
            {
                return false;
            }

            hud.CloseHint();
            return true;
        }

        protected override void OnStartGame()
        {
            save = TowerSave.Load(Context.Save, settings.Rules, out rules);
            needsCountdown = rules != null;
            if (rules != null)
            {
                bestScoreBefore = save.game.bestScoreBefore;
                PlaySeconds = save.game.playSeconds;
                SetScore(rules.Score);
            }
            else
            {
                rules = new TowerRules(settings.Rules);
                bestScoreBefore = save.bestScore;
            }

            ShowTower();
            if (Context.HasSeenHint)
            {
                StartSlab();
            }
            else
            {
                SetStep(Step.Hint);
                hud.OpenHint();
            }
        }

        protected override void OnRestartGame()
        {
            rules = new TowerRules(settings.Rules);
            bestScoreBefore = save.bestScore;
            needsCountdown = false;
            SaveGame();
            ShowTower();
            if (!hud.IsHintOpen)
            {
                StartSlab();
            }
        }

        protected override void OnPauseGame()
        {
            clock.Stop(Time.realtimeSinceStartupAsDouble);
            needsCountdown = true;
            SaveGame();
        }

        protected override void OnResumeGame()
        {
            if (step == Step.Moving || step == Step.Countdown)
            {
                SetStep(Step.Countdown);
            }
        }

        protected override void OnQuitGame() => SaveGame();

        protected override void OnTick()
        {
            float seconds = Time.unscaledDeltaTime;
            stepSeconds += seconds;
            skyCamera.Tick(seconds);
            sky.Tick(seconds, skyCamera.FocusY);
            hud.Tick(seconds);

            switch (step)
            {
                case Step.Countdown:
                    TickCountdown();
                    break;
                case Step.Moving:
                    ShowMovingSlab();
                    break;
                case Step.Missing:
                    if (stepSeconds >= settings.ResultDelay)
                    {
                        EndGame();
                    }

                    break;
            }
        }

        private void Awake()
        {
            tapInput.Tapped += OnTapped;
            hud.HintClosed += OnHintClosed;
        }

        private void SetStep(Step next)
        {
            step = next;
            stepSeconds = 0f;
        }

        private void ShowTower()
        {
            clock.Reset();
            hud.ClearMessages();
            hud.ShowProgress(rules.Height, rules.Streak);
            tower.ShowTower(rules);
            if (rules.Height > 0)
            {
                skyCamera.ContinueRun(tower.CenterY(rules.Height));
            }
            else
            {
                skyCamera.StartRun();
            }
        }

        private void OnHintClosed()
        {
            Context.MarkHintSeen();
            StartSlab();
        }

        private void StartSlab()
        {
            clock.Reset();
            if (needsCountdown)
            {
                SetStep(Step.Countdown);
                ShowMovingSlab();
            }
            else
            {
                RunSlab();
            }
        }

        private void RunSlab()
        {
            needsCountdown = false;
            realTimeOffset = Time.realtimeSinceStartupAsDouble - Time.unscaledTimeAsDouble;
            clock.Run(FrameTime);
            SetStep(Step.Moving);
            ShowMovingSlab();
        }

        private void TickCountdown()
        {
            float left = settings.Countdown - stepSeconds;
            hud.ShowCountdown(Mathf.Max(0, Mathf.CeilToInt(left)));
            if (left <= 0f)
            {
                RunSlab();
            }
        }

        private void ShowMovingSlab() =>
            tower.ShowMoving(rules.MovingSlabAt(clock.SecondsAt(FrameTime)), rules.Level);

        private void OnTapped(double tapTime)
        {
            if (State != GameState.Running || step != Step.Moving)
            {
                return;
            }

            double seconds = clock.SecondsAt(tapTime);
            if (seconds < settings.IgnoreTapsAtStart && rules.Height == 0)
            {
                return;
            }

            clock.Reset();
            DropResult result = rules.Drop(seconds);

            // Save before drawing, so closing the app at any moment keeps this slab.
            SaveGame();
            SetScore(rules.Score);
            hud.ShowProgress(rules.Height, rules.Streak);
            if (result.Kind == DropKind.Miss)
            {
                tower.HideMoving();
                skyCamera.Reveal();
                SetStep(Step.Missing);
                return;
            }

            tower.Add(result.Placed);
            skyCamera.Follow(tower.CenterY(rules.Height));
            StartSlab();
        }

        private void EndGame()
        {
            string details = $"Height {rules.Height}\nScore {rules.Score}\n"
                + $"Best perfect streak {rules.BestStreak}";
            if (rules.Score > bestScoreBefore)
            {
                details += "\n\nNew best!";
            }

            Finish(GameOutcome.Lose, details);
        }

        private void SaveGame()
        {
            save.Record(rules, bestScoreBefore, PlaySeconds);
            Context.Save.Write(TowerSave.Version, save);
        }
    }
}
