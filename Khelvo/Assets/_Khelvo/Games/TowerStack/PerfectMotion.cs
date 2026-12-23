using System;

namespace Khelvo.Games.TowerStack
{
    /// <summary>How the "PERFECT" text fades, rises and grows, from section 6 of the spec. Plain C#.</summary>
    public static class PerfectMotion
    {
        public const float Seconds = 0.9f;

        // Time, opacity, height and size at each step. The height is in the spec's pixels, upwards.
        private static readonly float[,] Steps =
        {
            { 0f, 0f, -10f, 0.85f },
            { 0.2f, 1f, 0f, 1.06f },
            { 0.6f, 1f, 6f, 1f },
            { 1f, 0f, 22f, 1f }
        };

        public static (float opacity, float height, float size) At(float seconds)
        {
            float part = Ease(Math.Min(1f, Math.Max(0f, seconds / Seconds)));
            int next = 1;
            while (next < Steps.GetLength(0) - 1 && part > Steps[next, 0])
            {
                next++;
            }

            float between = (part - Steps[next - 1, 0]) / (Steps[next, 0] - Steps[next - 1, 0]);
            return (Mix(next, 1, between), Mix(next, 2, between), Mix(next, 3, between));
        }

        private static float Mix(int next, int column, float part) =>
            Steps[next - 1, column] + (Steps[next, column] - Steps[next - 1, column]) * part;

        // The web's cubic-bezier(0.2, 0.8, 0.2, 1): find where the curve reaches this time.
        private static float Ease(float time)
        {
            float low = 0f;
            float high = 1f;
            for (int i = 0; i < 20; i++)
            {
                float middle = (low + high) / 2f;
                if (Curve(middle, 0.2f, 0.2f) < time)
                {
                    low = middle;
                }
                else
                {
                    high = middle;
                }
            }

            return Curve(high, 0.8f, 1f);
        }

        private static float Curve(float t, float first, float second)
        {
            float left = 1f - t;
            return 3f * left * left * t * first + 3f * left * t * t * second + t * t * t;
        }
    }
}
