namespace StoneSummoner.Data
{
    /// <summary>
    /// Runtime paths are Resources-relative (no extension).
    /// Editor also resolves the same keys under Assets/Resources/Art.
    /// </summary>
    public static class ArtPaths
    {
        public const string HubRoot = "Art/Hub";
        public const string HomeRoot = "Art/Home";
        public const string ResRoot = "Art/UI/Res";
        public const string BattleBgRoot = "Art/Battle/Bg";
        public const string MonsterRoot = "Art/Monster";

        public static string HomeIsland() => $"{HomeRoot}/home-island-tri";
        public static string HomeSky() => $"{HomeRoot}/home-island-bg";

        public static string Portrait(string artKey) =>
            $"{MonsterRoot}/{artKey}";

        public static string BattleFront(string artKey) =>
            $"{MonsterRoot}/Battle/{artKey}-front";

        public static string SkillIcon(string familyId, string element, int slot1Based) =>
            $"{MonsterRoot}/Skill/{familyId}-{element}-s{slot1Based}";

        public static string HubBuilding(string stem) =>
            $"{HubRoot}/{stem}";

        public static string BattleBg(string id) =>
            $"{BattleBgRoot}/{id}";

        public static string ResIcon(string stem) =>
            $"{ResRoot}/{stem}";

        public static string ElementKey(Element el) => el switch
        {
            Element.Fire => "fire",
            Element.Water => "water",
            Element.Wind => "wind",
            Element.Light => "light",
            Element.Dark => "dark",
            _ => "fire"
        };

        public static Element ParseElement(string s)
        {
            if (string.IsNullOrEmpty(s)) return Element.Fire;
            switch (s.ToLowerInvariant())
            {
                case "fire": return Element.Fire;
                case "water": return Element.Water;
                case "wind": return Element.Wind;
                case "light": return Element.Light;
                case "dark": return Element.Dark;
                default: return Element.Fire;
            }
        }
    }
}
