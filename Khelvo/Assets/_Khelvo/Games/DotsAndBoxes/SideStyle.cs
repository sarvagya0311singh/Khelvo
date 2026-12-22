using System;
using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.DotsAndBoxes
{
    /// <summary>How each side looks. They differ in colour and in symbol, so colour alone never matters.</summary>
    [Serializable]
    public sealed class SideStyle
    {
        [SerializeField] private KhelvoTheme theme;
        [SerializeField] private Sprite playerSymbol;
        [SerializeField] private Sprite cpuSymbol;
        [SerializeField, Tooltip("Which tile colour of the theme the CPU uses.")] private int cpuTileColor = 8;

        public Sprite SymbolOf(Side side) => side == Side.Player ? playerSymbol : cpuSymbol;

        public Color ColorOf(Side side) =>
            side == Side.Player ? theme.GetColor(ThemeColor.Accent) : theme.GetTileColor(cpuTileColor);
    }
}
