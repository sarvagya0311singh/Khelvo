using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>
    /// Works out a slab's colour from its level. Colours blend by hue, saturation and lightness, the short
    /// way round the colour wheel. Blending red, green and blue directly would look muddy.
    /// </summary>
    public static class SlabColors
    {
        public static Color ForLevel(Color[] stops, int levelsPerColor, int level)
        {
            int index = level / levelsPerColor;
            float part = level % levelsPerColor / (float)levelsPerColor;
            return Blend(stops[index % stops.Length], stops[(index + 1) % stops.Length], part);
        }

        public static Color Blend(Color from, Color to, float part)
        {
            Vector3 a = ToHsl(from);
            Vector3 b = ToHsl(to);
            float turn = b.x - a.x;
            if (turn > 0.5f)
            {
                turn -= 1f;
            }
            else if (turn < -0.5f)
            {
                turn += 1f;
            }

            return FromHsl(Mathf.Repeat(a.x + turn * part, 1f), Mathf.Lerp(a.y, b.y, part), Mathf.Lerp(a.z, b.z, part));
        }

        private static Vector3 ToHsl(Color color)
        {
            float max = Mathf.Max(color.r, color.g, color.b);
            float min = Mathf.Min(color.r, color.g, color.b);
            float range = max - min;
            float lightness = (max + min) / 2f;
            if (range <= 0f)
            {
                return new Vector3(0f, 0f, lightness);
            }

            float saturation = range / (lightness <= 0.5f ? max + min : 2f - max - min);
            float hue = max == color.r ? (color.g - color.b) / range + (color.g < color.b ? 6f : 0f)
                : max == color.g ? (color.b - color.r) / range + 2f
                : (color.r - color.g) / range + 4f;
            return new Vector3(hue / 6f, saturation, lightness);
        }

        private static Color FromHsl(float hue, float saturation, float lightness)
        {
            float high = lightness <= 0.5f
                ? lightness * (1f + saturation)
                : lightness + saturation - lightness * saturation;
            float low = 2f * lightness - high;
            return new Color(Channel(low, high, hue + 1f / 3f), Channel(low, high, hue), Channel(low, high, hue - 1f / 3f));
        }

        private static float Channel(float low, float high, float hue)
        {
            hue = Mathf.Repeat(hue, 1f);
            return hue < 1f / 6f ? low + (high - low) * 6f * hue
                : hue < 0.5f ? high
                : hue < 2f / 3f ? low + (high - low) * 6f * (2f / 3f - hue)
                : low;
        }
    }
}
