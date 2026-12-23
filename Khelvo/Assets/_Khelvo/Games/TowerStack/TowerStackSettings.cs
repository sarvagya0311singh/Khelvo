using System;
using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>Every number and colour of Sky Stack in one place. The values come from docs/sky-stack/spec.md.</summary>
    [CreateAssetMenu(fileName = "TowerStackSettings", menuName = "Khelvo/Sky Stack Settings")]
    public sealed class TowerStackSettings : ScriptableObject
    {
        [SerializeField, Tooltip("These decide how hard the game is.")]
        private TowerSettings rules = new TowerSettings();
        [SerializeField] private CameraNumbers camera = new CameraNumbers();
        [SerializeField] private SlabLook slabs = new SlabLook();
        [SerializeField] private SkyLook sky = new SkyLook();
        [SerializeField] private DustLook dust = new DustLook();
        [SerializeField] private EffectNumbers effects = new EffectNumbers();
        [SerializeField, Tooltip("The PERFECT value at 1 or 2 in a row.")]
        private Color goodColor = new Color32(0x3D, 0xFF, 0xC5, 0xFF);

        [Header("Timing, in seconds")]
        [SerializeField, Range(0f, 1f)] private float ignoreTapsAtStart = 0.2f;
        [SerializeField, Range(0.2f, 3f)] private float resultDelay = 1.1f;
        [SerializeField, Range(1, 5)] private int countdown = 3;

        public TowerSettings Rules => rules;
        public CameraNumbers Camera => camera;
        public SlabLook Slabs => slabs;
        public SkyLook Sky => sky;
        public DustLook Dust => dust;
        public EffectNumbers Effects => effects;
        public Color GoodColor => goodColor;
        public float IgnoreTapsAtStart => ignoreTapsAtStart;
        public float ResultDelay => resultDelay;
        public int Countdown => countdown;

        [Serializable]
        public sealed class CameraNumbers
        {
            public float halfHeight = 5.6f;
            [Tooltip("Never show less than this, so the whole slide fits on narrow phones.")]
            public float leastHalfWidth = 6.4f;
            [Tooltip("In radians, about 34 degrees.")] public float elevation = 0.6f;
            public float distance = 300f;
            public float orbitSpeed = 0.28f;
            public float startFocus = -1.5f;
            public float turnEase = 4f;
            public float followEase = 3.2f;
            public float revealEase = 2.2f;
            public float focusBelowTop = 1.4f;
            public float tallScreenShift = 0.35f;
            public float revealBottom = -3f;
            public float revealMargin = 2.4f;
            public float shakeFade = 1.4f;
        }

        [Serializable]
        public sealed class SlabLook
        {
            public float height = 0.55f;
            [Tooltip("How much a slab glows in its own colour.")] public float glow = 0.22f;
            [Tooltip("The colours slabs move through, as the tower grows.")] public Color[] colors =
            {
                new Color32(0xFF, 0x2E, 0x97, 0xFF), new Color32(0xFF, 0x7A, 0x45, 0xFF),
                new Color32(0xFF, 0xC8, 0x57, 0xFF), new Color32(0x3D, 0xFF, 0xC5, 0xFF),
                new Color32(0x5A, 0xD1, 0xFF, 0xFF), new Color32(0x9B, 0x6B, 0xFF, 0xFF)
            };
            public int levelsPerColor = 7;
            public float pedestalHeight = 14f;
            public float floorBelowPedestalTop = 4f;
        }

        [Serializable]
        public sealed class SkyLook
        {
            public SkyStop[] stops =
            {
                new SkyStop(0, new Color32(0x3B, 0x12, 0x40, 0xFF), new Color32(0x0D, 0x09, 0x19, 0xFF)),
                new SkyStop(18, new Color32(0x2C, 0x16, 0x56, 0xFF), new Color32(0x0B, 0x08, 0x20, 0xFF)),
                new SkyStop(40, new Color32(0x13, 0x2A, 0x52, 0xFF), new Color32(0x07, 0x05, 0x0D, 0xFF)),
                new SkyStop(75, new Color32(0x1D, 0x0D, 0x36, 0xFF), new Color32(0x02, 0x01, 0x06, 0xFF))
            };
            public float glowAtGround = 0.42f;
            public float glowHighUp = 0.08f;
            public float glowFadeLevels = 60f;
            public float starsAtGround = 0.25f;
            public float starLevels = 45f;
            public float scrollPerUnit = 0.012f;
        }

        [Serializable]
        public sealed class DustLook
        {
            public int count = 170;
            public Vector3 box = new Vector3(30f, 36f, 30f);
            [Tooltip("Rising speed, in units per second.")] public float slowest = 0.15f;
            public float fastest = 0.6f;
            public Color[] colors =
            {
                new Color32(0xFF, 0xC8, 0x57, 0xFF), new Color32(0xFF, 0x2E, 0x97, 0xFF),
                new Color32(0x5A, 0xD1, 0xFF, 0xFF), new Color32(0x3D, 0xFF, 0xC5, 0xFF),
                new Color32(0xF6, 0xF0, 0xFF, 0xFF)
            };
        }

        [Serializable]
        public sealed class EffectNumbers
        {
            [Header("Flash of a slab that lands")]
            public float flashGlow = 1.1f;
            public float flashSeconds = 0.35f;

            [Header("Ring after a perfect drop")]
            public float ringSeconds = 0.7f;
            public float ringBorder = 0.07f;
            public float ringAbove = 0.01f;
            public float ringGrowth = 0.9f;
            public float ringExtra = 0.6f;

            [Header("Falling pieces")]
            public float gravity = 26f;
            public float cutSpeed = 1.6f;
            public float cutLift = 1.2f;
            public float cutSpin = 3.2f;
            [Tooltip("Share of the sliding speed a missed slab keeps.")] public float missSpeedShare = 0.4f;
            public float missLift = 0.5f;
            public float missSpin = 2.2f;
            public float edgeFadeStart = 1.2f;
            public float edgeFadeEnd = 2.2f;
            public float pieceSeconds = 2.4f;

            [Header("Screen shake")]
            public float cutShake = 0.12f;
            public float missShake = 0.35f;
        }

        [Serializable]
        public struct SkyStop
        {
            public float level;
            public Color bottom;
            public Color top;

            public SkyStop(float level, Color bottom, Color top)
            {
                this.level = level;
                this.bottom = bottom;
                this.top = top;
            }
        }
    }
}
