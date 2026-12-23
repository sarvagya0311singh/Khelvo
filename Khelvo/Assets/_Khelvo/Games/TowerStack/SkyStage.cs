using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Moves everything that is only for show: camera, sky, dust, flash, rings and falling pieces.
    /// It keeps going behind the start and result screens, and stops during a pause.
    /// </summary>
    public sealed class SkyStage : MonoBehaviour
    {
        private const float LongestFrame = 0.05f;

        [SerializeField] private TowerView tower;
        [SerializeField] private SkyCamera skyCamera;
        [SerializeField] private SkyView sky;
        [SerializeField] private DustView dust;
        [SerializeField] private DropEffects effects;

        // Late, so the picture always shows this frame's drop.
        private void LateUpdate()
        {
            float seconds = Mathf.Min(Time.unscaledDeltaTime, LongestFrame);
            tower.Tick(seconds);
            effects.Tick(seconds);
            skyCamera.Tick(seconds);
            sky.Tick(seconds, skyCamera.FocusY);
            dust.Tick(seconds, skyCamera.FocusY);
        }
    }
}
