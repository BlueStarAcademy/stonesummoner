using UnityEngine;
using UnityEngine.UI;

namespace StoneSummoner.UI
{
    /// <summary>Vertical list inside a sheet scroll region.</summary>
    public sealed class UiScrollList
    {
        public readonly RectTransform Content;
        public readonly ScrollRect Scroll;

        public UiScrollList(Transform bodyParent)
        {
            var scrollGo = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scrollGo.transform.SetParent(bodyParent, false);
            UiLayout.Stretch(scrollGo.GetComponent<RectTransform>());
            scrollGo.GetComponent<Image>().color = new Color(0, 0, 0, 0.12f);

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
            viewport.transform.SetParent(scrollGo.transform, false);
            UiLayout.Stretch(viewport.GetComponent<RectTransform>());
            viewport.GetComponent<Image>().color = Color.clear;

            var contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(viewport.transform, false);
            Content = contentGo.GetComponent<RectTransform>();
            Content.anchorMin = new Vector2(0, 1);
            Content.anchorMax = new Vector2(1, 1);
            Content.pivot = new Vector2(0.5f, 1f);
            Content.anchoredPosition = Vector2.zero;
            Content.sizeDelta = new Vector2(0, 0);

            var vlg = contentGo.GetComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.spacing = 8f;
            vlg.padding = new RectOffset(0, 0, 4, 8);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var fitter = contentGo.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            Scroll = scrollGo.GetComponent<ScrollRect>();
            Scroll.viewport = viewport.GetComponent<RectTransform>();
            Scroll.content = Content;
            Scroll.horizontal = false;
            Scroll.vertical = true;
            Scroll.movementType = ScrollRect.MovementType.Clamped;
        }

        public RectTransform AddRow(string name, float heightPx = UiLayout.RowHeightPx)
        {
            var row = new GameObject(name, typeof(RectTransform), typeof(LayoutElement), typeof(Image), typeof(Button));
            row.transform.SetParent(Content, false);
            var le = row.GetComponent<LayoutElement>();
            le.preferredHeight = heightPx;
            le.flexibleWidth = 1f;
            var rt = row.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, heightPx);
            return rt;
        }
    }
}