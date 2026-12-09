using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace StoneSummoner.UI
{
    /// <summary>
    /// Mobile island camera: one-finger pan, pinch zoom, mouse wheel zoom.
    /// Content localScale is the zoom; building spots parented under Content scale with it.
    /// </summary>
    public sealed class IslandMapPan : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
    {
        public RectTransform Content;
        public RectTransform Viewport;
        public float MinZoom = 0.55f;
        public float MaxZoom = 2.4f;
        public float WheelZoomSpeed = 0.12f;
        public float Elastic = 32f;

        Vector2 last;
        bool dragging;
        float pinchStartDist;
        float pinchStartZoom;
        bool pinching;

        public bool DidDrag { get; private set; }
        public float Zoom => Content != null ? Content.localScale.x : 1f;

        void Update()
        {
            if (Content == null || Viewport == null) return;
            HandlePinch();
#if UNITY_EDITOR || UNITY_STANDALONE
            // Editor: ctrl+wheel already via IScrollHandler; middle-drag optional
#endif
        }

        void HandlePinch()
        {
            var touchscreen = Touchscreen.current;
            if (touchscreen == null) return;
            var touches = touchscreen.touches;
            var active = 0;
            Vector2 a = default, b = default;
            for (var i = 0; i < touches.Count; i++)
            {
                var t = touches[i];
                if (!t.press.isPressed) continue;
                if (active == 0) a = t.position.ReadValue();
                else if (active == 1) b = t.position.ReadValue();
                active++;
                if (active >= 2) break;
            }

            if (active < 2)
            {
                pinching = false;
                return;
            }

            var dist = Vector2.Distance(a, b);
            if (!pinching)
            {
                pinching = true;
                dragging = false;
                DidDrag = true;
                pinchStartDist = Mathf.Max(1f, dist);
                pinchStartZoom = Zoom;
                return;
            }

            var factor = dist / pinchStartDist;
            SetZoom(pinchStartZoom * factor, (a + b) * 0.5f);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (pinching) return;
            dragging = true;
            DidDrag = false;
            last = eventData.position;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (pinching || !dragging || Content == null) return;
            var delta = eventData.position - last;
            last = eventData.position;
            if (delta.sqrMagnitude > 9f) DidDrag = true;
            Content.anchoredPosition += delta;
            Clamp();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            dragging = false;
            Clamp();
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (Content == null) return;
            var delta = eventData.scrollDelta.y;
            if (Mathf.Abs(delta) < 0.01f) return;
            DidDrag = true;
            SetZoom(Zoom * (1f + delta * WheelZoomSpeed), eventData.position);
        }

        public void SetZoom(float zoom, Vector2? screenPivot = null)
        {
            if (Content == null || Viewport == null) return;
            zoom = Mathf.Clamp(zoom, MinZoom, MaxZoom);
            var before = Zoom;
            if (Mathf.Abs(before - zoom) < 0.0001f) return;

            Vector2 localPivot = Vector2.zero;
            if (screenPivot.HasValue &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    Content, screenPivot.Value, null, out var local))
            {
                localPivot = local;
            }

            Content.localScale = Vector3.one * zoom;
            // Keep the pivot point under the fingers/cursor
            if (screenPivot.HasValue && before > 0.0001f)
            {
                var ratio = zoom / before;
                Content.anchoredPosition -= localPivot * (ratio - 1f);
            }
            Clamp();
        }

        public void Clamp()
        {
            if (Content == null || Viewport == null) return;
            var view = Viewport.rect.size;
            var size = Content.rect.size * Zoom;
            var halfExcess = (size - view) * 0.5f;
            var p = Content.anchoredPosition;
            if (size.x <= view.x) p.x = 0;
            else p.x = Mathf.Clamp(p.x, -halfExcess.x - Elastic, halfExcess.x + Elastic);
            if (size.y <= view.y) p.y = 0;
            else p.y = Mathf.Clamp(p.y, -halfExcess.y - Elastic, halfExcess.y + Elastic);
            Content.anchoredPosition = p;
        }

        /// <summary>Fit map so shortest side fills viewport, then apply SW-style oversize zoom-in.</summary>
        public void FitAndCenter(float oversize = 1.7f, float focusX = 0.47f, float focusY = 0.40f)
        {
            if (Content == null || Viewport == null) return;
            Canvas.ForceUpdateCanvases();
            var view = Viewport.rect.size;
            var baseSize = Content.rect.size;
            if (view.x < 1f || view.y < 1f || baseSize.x < 1f || baseSize.y < 1f) return;

            var fit = Mathf.Max(view.x / baseSize.x, view.y / baseSize.y);
            var zoom = Mathf.Clamp(fit * oversize, MinZoom, MaxZoom);
            Content.localScale = Vector3.one * zoom;
            CenterOnNormalized(focusX, focusY);
        }

        public void CenterOnNormalized(float nx, float ny)
        {
            if (Content == null || Viewport == null) return;
            var size = Content.rect.size * Zoom;
            var target = new Vector2((nx - 0.5f) * size.x, (0.5f - ny) * size.y);
            Content.anchoredPosition = -target;
            Clamp();
        }
    }
}
