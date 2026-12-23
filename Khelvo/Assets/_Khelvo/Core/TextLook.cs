using System;
using TMPro;
using UnityEngine;

namespace Khelvo.Core
{
    /// <summary>How one kind of text looks. With no font, the text keeps the look it already has.</summary>
    [Serializable]
    public sealed class TextLook
    {
        public TMP_FontAsset font;
        [Tooltip("Optional. For example a glow or a colour fade.")] public Material material;
        [Min(0f), Tooltip("0 uses the theme's normal size.")] public float size;
        [Tooltip("In hundredths of the letter size.")] public float letterSpacing;
        public bool upperCase;
    }
}
