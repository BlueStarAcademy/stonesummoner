using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace StoneSummoner.UI
{
    /// <summary>Touch/mouse pan for the sky-island map content inside a viewport.</summary>
    public sealed class IslandMapPan : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public RectTransform Content;
        public RectTransform Viewport;
        public float Elastic = 48f;

        Vector2 last;
        bool dragging;
        public bool DidDrag { get; private set; }

        public void OnBeginDrag(PointerEventData eventData)
        {
            dragging = true;
            DidDrag = false;
            last = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!dragging || Content == null || Viewport == null) return;
            var delta = eventData.position - last;
            last = eventData.position;
            if (delta.sqrMagnitude > 4f) DidDrag = true;
            Content.anchoredPosition += delta;
            Clamp();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            dragging = false;
            Clamp();
        }

        public void Clamp()
        {
            if (Content == null || Viewport == null) return;
            var view = Viewport.rect.size;
            var size = Content.rect.size;
            var halfExcess = (size - view) * 0.5f;
            var p = Content.anchoredPosition;
            if (size.x <= view.x) p.x = 0;
            else p.x = Mathf.Clamp(p.x, -halfExcess.x - Elastic, halfExcess.x + Elastic);
            if (size.y <= view.y) p.y = 0;
            else p.y = Mathf.Clamp(p.y, -halfExcess.y - Elastic, halfExcess.y + Elastic);
            Content.anchoredPosition = p;
        }

        public void CenterOnNormalized(float nx, float ny)
        {
            if (Content == null || Viewport == null) return;
            var view = Viewport.rect.size;
            var size = Content.rect.size;
            // nx,ny 0–1 from top-left of content; convert to anchored (center pivot)
            var targetLocal = new Vector2((nx - 0.5f) * size.x, (0.5f - ny) * size.y);
            Content.anchoredPosition = -targetLocal;
            Clamp();
        }
    }
}
