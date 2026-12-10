using StoneSummoner.Core;
using UnityEngine;
using UnityEngine.UI;

namespace StoneSummoner.UI
{
    /// <summary>1080×1920 reference anchors, touch sizes, shared chrome.</summary>
    public static class UiLayout
    {
        public static readonly Color ModalScrim = new Color(0.027f, 0.02f, 0.047f, 0.27f);
        public static readonly Color SheetFill = new Color(0.08f, 0.06f, 0.12f, 0.94f);
        public static readonly Color DockFill = new Color(0.06f, 0.05f, 0.1f, 0.92f);
        public static readonly Color NavActive = new Color(0.32f, 0.26f, 0.14f, 0.95f);
        public static readonly Color NavIdle = new Color(0.14f, 0.12f, 0.2f, 0.88f);
        public static readonly Color ChipFill = new Color(0f, 0f, 0f, 0.42f);
        public static readonly Color RowFill = new Color(0.08f, 0.06f, 0.12f, 0.78f);
        public static readonly Color RowParty = new Color(0.18f, 0.32f, 0.2f, 0.88f);

        public const float NavBottomMin = 0.01f;
        public const float NavBottomMax = 0.125f;
        public const float MapViewportBottom = 0.13f;
        public const float MapViewportTop = 0.875f;
        public const float HudBottom = 0.88f;
        public const float HudTop = 0.985f;

        public const float RowHeightPx = 112f;
        public const float FooterHeightPx = 100f;

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public static void SetAnchors(RectTransform rt, float minX, float minY, float maxX, float maxY)
        {
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public static Text LabelAnchored(Transform parent, string text, int size, Color color, FontStyle style,
            float minX, float minY, float maxX, float maxY, TextAnchor align = TextAnchor.MiddleCenter)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.fontStyle = style;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            SetAnchors(t.rectTransform, minX, minY, maxX, maxY);
            return t;
        }

        public static void ApplyResCostChip(Transform parent, string resStem, int amount, float minX, float minY, float maxX, float maxY)
        {
            var chip = new GameObject("CostChip", typeof(RectTransform));
            chip.transform.SetParent(parent, false);
            SetAnchors(chip.GetComponent<RectTransform>(), minX, minY, maxX, maxY);

            var ico = new GameObject("ico", typeof(RectTransform), typeof(Image));
            ico.transform.SetParent(chip.transform, false);
            SetAnchors(ico.GetComponent<RectTransform>(), 0f, 0.15f, 0.32f, 0.85f);
            ArtSprites.Apply(ico.GetComponent<Image>(), ArtSprites.Res(resStem), Palette.Accent);

            LabelAnchored(chip.transform, amount.ToString(), 26, Palette.UiText, FontStyle.Bold,
                0.34f, 0f, 1f, 1f, TextAnchor.MiddleLeft);
        }
    }
}