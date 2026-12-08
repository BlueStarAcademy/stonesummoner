using UnityEngine;

namespace StoneSummoner.Core
{
    /// <summary>
    /// Art bible — "Painted summoner island: warm dusk board, ink stones, amber accent."
    /// Mood: late sun over the magic circle; cool shadow under units.
    /// </summary>
    public static class Palette
    {
        public static readonly Color Floor = Hex("#2B2438");
        public static readonly Color Board = Hex("#4A3B2A");
        public static readonly Color BoardLine = Hex("#C9B08A");
        public static readonly Color CharacterPrimary = Hex("#D4A574");
        public static readonly Color CharacterSecondary = Hex("#F0E2C8");
        public static readonly Color EnemyPrimary = Hex("#7A4E6E");
        public static readonly Color Props = Hex("#3E6B5A");
        public static readonly Color Shadow = Hex("#1A1524");
        public static readonly Color Accent = Hex("#F2B134");
        public static readonly Color AllyStone = Hex("#1A1A1A");
        public static readonly Color EnemyStone = Hex("#F5F0E6");
        public static readonly Color UiPanel = Hex("#241C30");
        public static readonly Color UiText = Hex("#F5EBD9");
        public static readonly Color Danger = Hex("#E85D5D");
        public static readonly Color Heal = Hex("#6BCB77");

        static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }
    }
}
