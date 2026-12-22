using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>The one place to tune Tower Stack without changing code.</summary>
    [CreateAssetMenu(fileName = "TowerStackSettings", menuName = "Khelvo/Tower Stack Settings")]
    public sealed class TowerStackSettings : ScriptableObject
    {
        [SerializeField, Tooltip("These decide how hard the game is.")]
        private TowerSettings rules = new TowerSettings();

        [Header("Timing and look. These do not change how hard the game is.")]
        [SerializeField, Range(0.05f, 0.5f)] private float dropSeconds = 0.12f;
        [SerializeField, Range(0.2f, 2f)] private float missSeconds = 0.7f;
        [SerializeField, Range(1, 5)] private int countdownSeconds = 3;
        [SerializeField, Range(0.3f, 2f)] private float blockHeight = 0.8f;
        [SerializeField, Range(0.2f, 2f)] private float perfectMessageSeconds = 0.8f;

        public TowerSettings Rules => rules;
        public float DropSeconds => dropSeconds;
        public float MissSeconds => missSeconds;
        public int CountdownSeconds => countdownSeconds;
        public float BlockHeight => blockHeight;
        public float PerfectMessageSeconds => perfectMessageSeconds;
    }
}
