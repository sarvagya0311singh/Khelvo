using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>The wide card that goes straight back to the last unfinished game.</summary>
    public sealed class ContinueCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private CardMotion motion;
        [SerializeField] private Image logo;
        [SerializeField, Tooltip("Everything that takes the game's own colour.")] private Graphic[] accented;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text detailText;

        /// <param name="entry">The game to continue, or null to hide the card.</param>
        public void Show(LobbyEntry entry, Action onChosen)
        {
            gameObject.SetActive(entry != null);
            if (entry == null)
            {
                return;
            }

            logo.sprite = entry.Game.Logo;
            nameText.text = entry.Game.DisplayName;
            detailText.text = entry.Info.Unfinished;
            foreach (Graphic graphic in accented)
            {
                graphic.color = entry.Game.AccentColor;
            }

            motion.Begin(0, entry.Game.AccentColor);
            button.onClick.AddListener(() => onChosen());
        }
    }
}
