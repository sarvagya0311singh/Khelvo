using Khelvo.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Khelvo.Tests
{
    public sealed class KhelvoThemeTests
    {
        private const float EasyToRead = 4.5f;

        private static KhelvoTheme Theme =>
            AssetDatabase.LoadAssetAtPath<KhelvoTheme>("Assets/_Khelvo/Settings/KhelvoTheme.asset");

        [Test]
        public void TileNumbers_AreEasyToRead()
        {
            for (int level = 0; level < 17; level++)
            {
                Color tile = Theme.GetTileColor(level);
                float contrast = KhelvoTheme.Contrast(tile, Theme.GetReadableTextColor(tile));
                Assert.That(contrast, Is.GreaterThanOrEqualTo(EasyToRead), $"Tile {2 << level}");
            }
        }

        [TestCase(ThemeColor.Text, ThemeColor.Background)]
        [TestCase(ThemeColor.Text, ThemeColor.Surface)]
        [TestCase(ThemeColor.Text, ThemeColor.EmptyCell)]
        [TestCase(ThemeColor.SecondaryText, ThemeColor.Background)]
        [TestCase(ThemeColor.SecondaryText, ThemeColor.Surface)]
        [TestCase(ThemeColor.TextOnAccent, ThemeColor.Accent)]
        public void ScreenText_IsEasyToRead(ThemeColor text, ThemeColor background) =>
            Assert.That(KhelvoTheme.Contrast(Theme.GetColor(text), Theme.GetColor(background)),
                Is.GreaterThanOrEqualTo(EasyToRead));
    }
}
