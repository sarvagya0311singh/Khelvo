using Khelvo.Core;
using UnityEngine;

namespace Khelvo.Games.TowerStack
{
    /// <summary>The changing words of Sky Stack, from section 9 of the spec.</summary>
    public static class SkyWords
    {
        public static string Perfect(int streak) => streak > 1 ? $"PERFECT ×{streak}" : "PERFECT";

        public static string Streak(int streak) => streak > 0 ? $"×{streak}" : "—";

        public static ResultWords Result(int height, int score, int bestStreak, Color softColor, Color strongColor)
        {
            string soft = $"<color=#{ColorUtility.ToHtmlStringRGB(softColor)}>";
            string start = $"<color=#{ColorUtility.ToHtmlStringRGB(strongColor)}><b>";
            const string End = "</b></color>";
            return new ResultWords("TOWER DOWN", $"{height} high",
                $"{soft}Score {start}{score}{End} · best perfect streak {start}{bestStreak}{End}</color>", "Stack again");
        }
    }
}
