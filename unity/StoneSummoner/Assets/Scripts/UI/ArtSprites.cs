using System.Collections.Generic;
using StoneSummoner.Data;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StoneSummoner.UI
{
    /// <summary>
    /// Loads painted PNG sprites for Editor + mobile player builds via Resources.
    /// </summary>
    public static class ArtSprites
    {
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite Load(string resourcesPath)
        {
            if (string.IsNullOrEmpty(resourcesPath)) return null;
            if (Cache.TryGetValue(resourcesPath, out var hit) && hit != null) return hit;

            Sprite sp = Resources.Load<Sprite>(resourcesPath);
            if (sp == null)
            {
                var tex = Resources.Load<Texture2D>(resourcesPath);
                if (tex != null)
                    sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }

#if UNITY_EDITOR
            if (sp == null)
            {
                var assetPath = $"Assets/Resources/{resourcesPath}.png";
                sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                if (sp == null)
                {
                    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                    if (tex != null)
                        sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
                }
            }
#endif

            if (sp != null) Cache[resourcesPath] = sp;
            return sp;
        }

        public static Sprite Portrait(string artKey)
        {
            var sp = Load(ArtPaths.Portrait(artKey));
            if (sp == null) sp = Load(ArtPaths.Portrait("wolf_fighter_fire"));
            return sp;
        }

        public static Sprite BattleFront(string artKey)
        {
            var sp = Load(ArtPaths.BattleFront(artKey));
            if (sp == null) sp = Load(ArtPaths.BattleFront("wolf_fighter_fire"));
            if (sp == null) sp = Portrait(artKey);
            return sp;
        }

        public static Sprite BattleBg(string id)
        {
            var sp = Load(ArtPaths.BattleBg(id));
            if (sp == null) sp = Load(ArtPaths.BattleBg("map-01"));
            if (sp == null) sp = Load(ArtPaths.BattleBg("arena"));
            return sp;
        }

        public static Sprite Skill(string familyId, Element element, int slot1Based) =>
            Load(ArtPaths.SkillIcon(familyId, ArtPaths.ElementKey(element), slot1Based));

        public static Sprite Hub(string stem) => Load(ArtPaths.HubBuilding(stem));

        public static Sprite HomeIsland() => Load(ArtPaths.HomeIsland());
        public static Sprite HomeSky() => Load(ArtPaths.HomeSky());

        public static Sprite Res(string stem) => Load(ArtPaths.ResIcon(stem));

        public static void Apply(UnityEngine.UI.Image image, Sprite sprite, Color? fallback = null)
        {
            if (image == null) return;
            if (sprite != null)
            {
                image.sprite = sprite;
                image.color = Color.white;
                image.preserveAspect = true;
            }
            else if (fallback.HasValue)
            {
                image.sprite = null;
                image.color = fallback.Value;
            }
        }
    }
}
