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
            Dropping,
            Missing
        }

        [SerializeField] private TowerStackSettings settings;
        [SerializeField] private TowerView tower;
        [SerializeField] private TowerCamera towerCamera;
        [SerializeField] private TapInput tapInput;
        [SerializeField] private TowerHud hud;

        private readonly BlockClock clock = new BlockClock();
        private TowerSave save;
        private TowerRules rules;
        private int bestHeightBefore;

        private Step step;
        private float stepSeconds;
        private bool needsCountdown;
        private double realTimeOffset;
        private TowerBlock dropped;
        private DropResult dropResult;

        private int NextNumber => rules.Height + 1;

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
                bestHeightBefore = save.game.bestHeightBefore;
                PlaySeconds = save.game.playSeconds;
                SetScore(rules.Height);
            }
            else
            {
                rules = new TowerRules(settings.Rules);
                bestHeightBefore = save.bestHeight;
            }

            ShowTower();
            if (Context.HasSeenHint)
            {
                StartBlock();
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
            bestHeightBefore = save.bestHeight;
            needsCountdown = false;
            SaveGame();
            ShowTower();
            if (!hud.IsHintOpen)
            {
                StartBlock();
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
            tower.Tick(seconds);
            towerCamera.Tick(seconds);
            hud.Tick(seconds);

            switch (step)
            {
                case Step.Countdown:
                    TickCountdown();
                    break;
                case Step.Moving:
                    ShowMovingBlock();
                    break;
                case Step.Dropping:
                    TickDrop();
                    break;
                case Step.Missing:
                    if (stepSeconds >= settings.MissSeconds)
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
            hud.ShowProgress(rules.Height, rules.PerfectStreak);
            tower.ShowTower(rules);
            towerCamera.Follow(tower.TopY(rules.Height), true);
        }

        private void OnHintClosed()
        {
            Context.MarkHintSeen();
            StartBlock();
        }

        private void StartBlock()
        {
            clock.Reset();
            if (needsCountdown)
            {
                SetStep(Step.Countdown);
                ShowMovingBlock();
            }
            else
            {
                RunBlock();
            }
        }

        private void RunBlock()
        {
            needsCountdown = false;
            realTimeOffset = Time.realtimeSinceStartupAsDouble - Time.unscaledTimeAsDouble;
            clock.Run(FrameTime);
            SetStep(Step.Moving);
            ShowMovingBlock();
        }

        private void TickCountdown()
        {
            float left = settings.CountdownSeconds - stepSeconds;
            hud.ShowCountdown(Mathf.Max(0, Mathf.CeilToInt(left)));
            if (left <= 0f)
            {
                RunBlock();
            }
        }

        private void ShowMovingBlock() =>
            tower.ShowMoving(rules.MovingBlockAt(clock.SecondsAt(FrameTime)), NextNumber, 0f);

        private void OnTapped(double tapTime)
        {
            if (State != GameState.Running || step != Step.Moving)
            {
                return;
            }

            double seconds = clock.SecondsAt(tapTime);
            clock.Reset();
            dropped = rules.MovingBlockAt(seconds);
            dropResult = rules.Drop(seconds);

            // Save before the animation, so closing the app at any moment keeps this block.
            SaveGame();
            SetStep(Step.Dropping);
        }

        private void TickDrop()
        {
            bool isMiss = dropResult.Kind == DropKind.Miss;

            // The rules already counted a placed block, so its number is the new height.
            int number = isMiss ? NextNumber : rules.Height;
            float progress = Mathf.Clamp01(stepSeconds / settings.DropSeconds);
            if (progress < 1f)
            {
                tower.ShowMoving(dropped, number, progress * progress);
                return;
            }

            if (isMiss)
            {
                tower.DropMissed(dropped, number);
                hud.ShowProgress(rules.Height, rules.PerfectStreak);
                SetStep(Step.Missing);
                return;
            }

            tower.Land(dropResult, number);
            towerCamera.Follow(tower.TopY(rules.Height), false);
            SetScore(rules.Height);
            hud.ShowProgress(rules.Height, rules.PerfectStreak);
            Context.Haptics.Tap();
            if (dropResult.Kind == DropKind.Perfect)
            {
                hud.ShowPerfect(settings.PerfectMessageSeconds);
            }

            StartBlock();
        }

        private void EndGame()
        {
            tower.ClearFalling();
            string details = $"Height {rules.Height}\nBest {save.bestHeight}\n"
                + $"Best perfect streak {rules.BestPerfectStreak}";
            if (rules.Height > bestHeightBefore)
            {
                details += "\n\nNew best!";
            }

            Finish(GameOutcome.Lose, details);
        }

        private void SaveGame()
        {
            save.Record(rules, bestHeightBefore, PlaySeconds);
            Context.Save.Write(TowerSave.Version, save);
        }
    }
}
