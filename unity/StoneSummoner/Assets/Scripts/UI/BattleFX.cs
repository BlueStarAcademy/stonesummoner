using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace StoneSummoner.UI
{
    /// <summary>
    /// Lightweight battle juice: hit shake, white hit-flash, floating damage/heal numbers, screen shake, ult flash.
    /// </summary>
    public sealed class BattleFX : MonoBehaviour
    {
        RectTransform shakeTarget;
        Image screenFlash;
        Transform popupHost;
        Vector2 shakeOrigin;
        Coroutine shakeCo;
        Coroutine flashCo;

        public void Init(RectTransform battleRoot, Transform host)
        {
            shakeTarget = battleRoot;
            shakeOrigin = battleRoot != null ? battleRoot.anchoredPosition : Vector2.zero;
            popupHost = host;

            var go = new GameObject("BattleFlash", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(battleRoot, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            screenFlash = go.GetComponent<Image>();
            screenFlash.color = new Color(1, 1, 1, 0);
            screenFlash.raycastTarget = false;
        }

        public void PunchUnit(RectTransform unitRt, Image unitImg, bool heal)
        {
            if (unitRt != null && gameObject.activeInHierarchy)
                StartCoroutine(UnitPunchRoutine(unitRt, unitImg, heal));
        }

        public void SpawnPopup(Vector2 anchoredPos, string text, Color color, int size = 34)
        {
            if (popupHost == null || !gameObject.activeInHierarchy) return;
            var go = new GameObject("DmgPopup", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(popupHost, false);
            var t = go.GetComponent<Text>();
            t.text = text;
            t.fontSize = size;
            t.fontStyle = FontStyle.Bold;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(360, 80);
            rt.anchoredPosition = anchoredPos;
            StartCoroutine(PopupRoutine(rt, t));
        }

        public void ScreenShake(float intensity = 16f, float duration = 0.22f)
        {
            if (shakeTarget == null || !gameObject.activeInHierarchy) return;
            if (shakeCo != null) StopCoroutine(shakeCo);
            shakeCo = StartCoroutine(ShakeRoutine(intensity, duration));
        }

        public void Flash(Color color, float duration = 0.28f)
        {
            if (screenFlash == null || !gameObject.activeInHierarchy) return;
            if (flashCo != null) StopCoroutine(flashCo);
            flashCo = StartCoroutine(FlashRoutine(color, duration));
        }

        IEnumerator UnitPunchRoutine(RectTransform rt, Image img, bool heal)
        {
            var origPos = rt.anchoredPosition;
            var origColor = img != null ? img.color : Color.white;
            if (img != null) img.color = heal ? new Color(0.55f, 1f, 0.65f, 1f) : new Color(1f, 0.55f, 0.55f, 1f);
            var dur = 0.22f;
            var t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                var p = t / dur;
                var amp = (1f - p) * (heal ? 6f : 14f);
                rt.anchoredPosition = origPos + new Vector2(Mathf.Sin(p * 42f) * amp, heal ? amp : 0f);
                yield return null;
            }
            rt.anchoredPosition = origPos;
            if (img != null) img.color = origColor;
        }

        IEnumerator PopupRoutine(RectTransform rt, Text label)
        {
            var start = rt.anchoredPosition;
            var c = label.color;
            var dur = 0.75f;
            var t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                var p = Mathf.Clamp01(t / dur);
                rt.anchoredPosition = start + new Vector2(0, Mathf.Lerp(0, 95f, 1f - Mathf.Pow(1f - p, 2f)));
                var s = p < 0.18f ? Mathf.Lerp(0.6f, 1.2f, p / 0.18f) : Mathf.Lerp(1.2f, 1.0f, (p - 0.18f) / 0.82f);
                rt.localScale = Vector3.one * s;
                label.color = new Color(c.r, c.g, c.b, p < 0.65f ? 1f : Mathf.Lerp(1f, 0f, (p - 0.65f) / 0.35f));
                yield return null;
            }
            Destroy(rt.gameObject);
        }

        IEnumerator ShakeRoutine(float intensity, float duration)
        {
            var t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                var decay = 1f - Mathf.Clamp01(t / duration);
                shakeTarget.anchoredPosition = shakeOrigin + Random.insideUnitCircle * (intensity * decay);
                yield return null;
            }
            shakeTarget.anchoredPosition = shakeOrigin;
            shakeCo = null;
        }

        IEnumerator FlashRoutine(Color c, float duration)
        {
            screenFlash.transform.SetAsLastSibling();
            var t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                var p = Mathf.Clamp01(t / duration);
                screenFlash.color = new Color(c.r, c.g, c.b, Mathf.Lerp(c.a, 0f, p));
                yield return null;
            }
            screenFlash.color = new Color(c.r, c.g, c.b, 0f);
            flashCo = null;
        }
    }
}
