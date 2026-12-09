namespace StoneSummoner.Data
{
    public static class ArtPaths
    {
        public const string HubRoot = "Assets/Art/Hub";
        public const string HomeRoot = "Assets/Art/Home";
        public const string ResRoot = "Assets/Art/UI/Res";
        public const string BattleBgRoot = "Assets/Art/Battle/Bg";
        public const string MonsterRoot = "Assets/Art/Monster";

        public static string HomeIsland() => $"{HomeRoot}/home-island-tri.png";
        public static string HomeSky() => $"{HomeRoot}/home-island-bg.png";

        public static string Portrait(string artKey) =>
            $"{MonsterRoot}/{artKey}.png";

        public static string BattleFront(string artKey) =>
            $"{MonsterRoot}/Battle/{artKey}-front.png";

        public static string SkillIcon(string familyId, string element, int slot1Based) =>
            $"{MonsterRoot}/Skill/{familyId}-{element}-s{slot1Based}.png";

        public static string HubBuilding(string stem) =>
            $"{HubRoot}/{stem}.png";

        public static string BattleBg(string id) =>
            $"{BattleBgRoot}/{id}.png";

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
