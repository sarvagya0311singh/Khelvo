using UnityEngine;

namespace Khelvo.Core
{
    /// <summary>Describes one game: its id, name, icon, scene and type.</summary>
    [CreateAssetMenu(fileName = "NewGame", menuName = "Khelvo/Game Definition")]
    public sealed class GameDefinition : ScriptableObject
    {
        [SerializeField, Tooltip("Never change this after release. Best scores and saves use it.")]
        private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;
        [SerializeField, Tooltip("The scene's file name, without .unity. It must be in the build's scene list.")]
        private string sceneName;
        [SerializeField] private GameType type;

        [Header("Optional")]
        [SerializeField, Tooltip("This game's own colours and fonts. Empty uses the shared look.")]
        private KhelvoTheme theme;
        [SerializeField, Tooltip("On if the game draws its own score, so the shared one is hidden.")]
        private bool showsOwnScore;
        [SerializeField, Min(1), Tooltip("Raise this when the rules change so much that old best scores must not count.")]
        private int recordsVersion = 1;

        public string Id => id;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public string SceneName => sceneName;
        public GameType Type => type;
        public KhelvoTheme Theme => theme;
        public bool ShowsOwnScore => showsOwnScore;
        public int RecordsVersion => recordsVersion;
    }
}
