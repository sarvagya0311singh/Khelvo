using System;
using Khelvo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Khelvo.App
{
    /// <summary>One game's card in the lobby. The whole card is a button.</summary>
    public sealed class LobbyCard : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private CardMotion motion;
        [SerializeField] private Image logo;
        [SerializeField] private Image glow;
        [SerializeField, Tooltip("Everything else that takes the game's own colour.")] private Graphic[] accented;
        [SerializeField] private TMP_Text tagText;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text detailText;
        [SerializeField] private GameObject continueMark;

        public void Show(LobbyEntry entry, int order, Action onChosen)
        {
            GameDefinition game = entry.Game;
            logo.sprite = game.Logo;
            tagText.text = game.Type == GameType.VsCpu ? "vs CPU" : "Solo";
            nameText.text = game.DisplayName;
            detailText.text = entry.Info.Detail;
            continueMark.SetActive(entry.Info.CanContinue);
            foreach (Graphic graphic in accented)
            {
                graphic.color = game.AccentColor;
            }

            motion.Begin(order, game.AccentColor);
            Color light = game.AccentColor;
            light.a = glow.color.a;
            glow.color = light;
            button.onClick.AddListener(() => onChosen());
        }
    }
}
