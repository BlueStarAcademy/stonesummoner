using System.Collections.Generic;

namespace StoneSummoner.Home
{
    public enum IslandBuildingId
    {
        SummonHearth,
        PowerCircle,
        Gateway,
        ChallengeTower,
        Shop,
        ManaPond,
        Wish,
        Dojo,
        CrystalMine,
        Party,
        Glory,
        Guild,
        Fusion
    }

    public readonly struct IslandBuildingSpot
    {
        public readonly IslandBuildingId Id;
        public readonly string ArtStem;
        public readonly string LabelKo;
        /// <summary>Percent of island map (0–100), same as web ISLAND_LAYOUT_DEFAULT.</summary>
        public readonly float XPct;
        public readonly float YPct;

        public IslandBuildingSpot(IslandBuildingId id, string artStem, string labelKo, float xPct, float yPct)
        {
            Id = id;
            ArtStem = artStem;
            LabelKo = labelKo;
            XPct = xPct;
            YPct = yPct;
        }
    }

    /// <summary>SW-style sky-island building pads (from apps/web ISLAND_LAYOUT_DEFAULT).</summary>
    public static class IslandLayout
    {
        public static readonly IReadOnlyList<IslandBuildingSpot> Spots = new[]
        {
            new IslandBuildingSpot(IslandBuildingId.SummonHearth, "bldg-summon", "소환진", 46.7f, 38.8f),
            new IslandBuildingSpot(IslandBuildingId.PowerCircle, "bldg-forge", "강화진", 41.9f, 31.2f),
            new IslandBuildingSpot(IslandBuildingId.Gateway, "bldg-gate", "출정문", 55.5f, 33.1f),
            new IslandBuildingSpot(IslandBuildingId.ChallengeTower, "bldg-gate", "시련의 탑", 62.4f, 38.9f),
            new IslandBuildingSpot(IslandBuildingId.Shop, "bldg-shop", "상점", 30.8f, 37.6f),
            new IslandBuildingSpot(IslandBuildingId.ManaPond, "bldg-pond", "진액연못", 19f, 62.2f),
            new IslandBuildingSpot(IslandBuildingId.Wish, "bldg-wish", "소원의 사당", 30.3f, 58.7f),
            new IslandBuildingSpot(IslandBuildingId.Dojo, "bldg-dojo", "진문 수련장", 27f, 67.6f),
            new IslandBuildingSpot(IslandBuildingId.CrystalMine, "bldg-mine", "수정 광맥", 35.5f, 66.2f),
            new IslandBuildingSpot(IslandBuildingId.Party, "bldg-party", "파티", 74.3f, 63.6f),
            new IslandBuildingSpot(IslandBuildingId.Glory, "bldg-glory", "영광 광장", 63.2f, 64.8f),
            new IslandBuildingSpot(IslandBuildingId.Guild, "bldg-guild", "길드", 85.1f, 64.4f),
            new IslandBuildingSpot(IslandBuildingId.Fusion, "bldg-fusion", "융합의 별", 80.1f, 69f),
        };
    }
}
