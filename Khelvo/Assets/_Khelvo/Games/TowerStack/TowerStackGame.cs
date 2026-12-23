using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>Connects the rules, the exact clock, taps, the picture, the sounds and the save file.</summary>
    public sealed class TowerStackGame : MiniGame
    {
        private enum Step
        {
            StartScreen,
            Countdown,
            Moving,
            Missing
        }

        [SerializeField] private TowerStackSettings settings;
        [SerializeField] private TowerView tower;
        [SerializeField] private SkyCamera skyCamera;
        [SerializeField] private SkyStage stage;
        [SerializeField] private DropEffects effects;
        [SerializeField] private SkySounds sounds;
        [SerializeField] private TapInput tapInput;
        [SerializeField] private TowerHud hud;
        [SerializeField] private KhelvoTheme theme;

        private readonly BlockClock clock = new BlockClock();
        private TowerSave save;
        private TowerRules rules;

        private Step step;
        private float stepSeconds;
        private bool needsCountdown;
        private double realTimeOffset;

        // One steady time for the whole frame, on the same clock as the touch times.
        private double FrameTime => Time.unscaledTimeAsDouble + realTimeOffset;

        protected override void OnStartGame()
        {
            save = TowerSave.Load(Context.Save, settings.Rules, out rules);
            if (rules != null)
            {
                PlaySeconds = save.game.playSeconds;
                SetScore(rules.Score);
                needsCountdown = true;
                ShowTower();
                StartSlab();
            }
            else
            {
                rules = new TowerRules(settings.Rules);
                ShowTower();
                skyCamera.Circle();
                hud.ShowStartScreen(true);
                SetStep(Step.StartScreen);
            }
        }

        protected override void OnRestartGame()
        {
            rules = new TowerRules(settings.Rules);
            SaveGame();
            StartRun();
        }

        protected override void OnPauseGame()
        {
            clock.Stop(Time.realtimeSinceStartupAsDouble);
            stage.enabled = false;
            hud.HideForPause();
            needsCountdown = true;
            SaveGame();
        }

        protected override void OnResumeGame()
        {
            stage.enabled = true;
            if (step == Step.StartScreen)
            {
                hud.ShowStartScreen(true);
            }
            else if (step == Step.Moving || step == Step.Countdown)
            {
                SetStep(Step.Countdown);
            }
        }

        protected override void OnQuitGame() => SaveGame();

        protected override void OnTick()
        {
            float seconds = Time.unscaledDeltaTime;
            stepSeconds += seconds;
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
            hud.StartPressed += OnStartPressed;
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
            hud.ShowProgress(rules, save.bestScore);
            hud.ShowStartScreen(false);
            effects.Clear();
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

        private void OnStartPressed()
        {
            if (State == GameState.Running && step == Step.StartScreen)
            {
                StartRun();
            }
        }

        private void StartRun()
        {
            stage.enabled = true;
            needsCountdown = false;
            sounds.PlayStart();
            ShowTower();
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
            hud.ShowProgress(rules, save.bestScore);
            if (result.Kind == DropKind.Miss)
            {
                ShowMiss(result);
                return;
            }

            tower.Add(result.Placed);
            tower.FlashTop();
            skyCamera.Follow(tower.CenterY(rules.Height));
            if (result.Kind == DropKind.Perfect)
            {
                effects.ShowRing(result.Placed, rules.Height);
                hud.ShowPerfect(rules.Streak);
                sounds.PlayPerfect();
                Context.Haptics.Tap();
            }
            else
            {
                effects.DropPiece(result, rules.Height);
                skyCamera.Shake(settings.Effects.cutShake);
                sounds.PlayCut();
            }

            StartSlab();
        }

        private void ShowMiss(DropResult result)
        {
            tower.HideMoving();
            effects.DropPiece(result, rules.Level);
            skyCamera.Shake(settings.Effects.missShake);
            skyCamera.Reveal();
            sounds.PlayMiss();
            Context.Haptics.Strong();
            SetStep(Step.Missing);
        }

        private void EndGame() => Finish(GameOutcome.Lose, SkyWords.Result(rules.Height, rules.Score,
            rules.BestStreak, theme.GetColor(ThemeColor.SecondaryText), theme.GetColor(ThemeColor.Text)));

        private void SaveGame()
        {
            save.Record(rules, PlaySeconds);
            Context.Save.Write(TowerSave.Version, save);
        }
    }
}
