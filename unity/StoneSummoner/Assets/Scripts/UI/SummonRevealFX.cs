using System.Collections;
using StoneSummoner.Core;
using StoneSummoner.Data;
using UnityEngine;
using UnityEngine.UI;

namespace StoneSummoner.UI
{
    /// <summary>
    /// Soft-overlay summon ritual: rotating summon-circle → star-tier flash → elastic portrait reveal.
    /// </summary>
    public sealed class SummonRevealFX : MonoBehaviour
    {
        GameObject root;
        Image backdrop;
        Image circle;
        Image aura;
        Image portrait;
        Image flash;
        Text titleText;
        Text subText;
        Coroutine routine;
        System.Action onClosed;

        public void Init(Transform parent)
        {
            root = new GameObject("SummonRevealOverlay", typeof(RectTransform), typeof(Image), typeof(Button));
            root.transform.SetParent(parent, false);
            var rt = root.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            backdrop = root.GetComponent<Image>();
            backdrop.color = new Color(0.027f, 0.02f, 0.047f, 0.65f);
            root.GetComponent<Button>().onClick.AddListener(Close);

            // Rotating summon circle
            circle = MakeImage(root.transform, "Circle", new Vector2(0.08f, 0.25f), new Vector2(0.92f, 0.78f));
            ArtSprites.Apply(circle, ArtSprites.Hub("summon-circle"), new Color(0.9f, 0.75f, 0.35f, 0.35f));
            circle.raycastTarget = false;

            // Star-tier aura glow behind monster
            aura = MakeImage(root.transform, "Aura", new Vector2(0.18f, 0.32f), new Vector2(0.82f, 0.72f));
            aura.raycastTarget = false;

            // Monster portrait
            portrait = MakeImage(root.transform, "Portrait", new Vector2(0.14f, 0.30f), new Vector2(0.86f, 0.76f));
            portrait.raycastTarget = false;

            titleText = MakeLabel(root.transform, "", 48, Palette.Accent, FontStyle.Bold,
                new Vector2(0.08f, 0.19f), new Vector2(0.92f, 0.28f));
            subText = MakeLabel(root.transform, "", 28, Palette.UiText, FontStyle.Bold,
                new Vector2(0.1f, 0.13f), new Vector2(0.9f, 0.20f));

            // Full-screen flash on top
            flash = MakeImage(root.transform, "Flash", Vector2.zero, Vector2.one);
            flash.preserveAspect = false;
            flash.color = new Color(1, 1, 1, 0);
            flash.raycastTarget = false;

            root.SetActive(false);
        }

        public void Play(OwnedMonster monster, System.Action closed = null)
        {
            if (monster == null || root == null) return;
            onClosed = closed;
            root.transform.SetAsLastSibling();
            root.SetActive(true);
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(PlayRoutine(monster));
        }

        public void Close()
        {
            if (routine != null)
            {
                StopCoroutine(routine);
                routine = null;
            }
            if (root != null) root.SetActive(false);
            var cb = onClosed;
            onClosed = null;
            cb?.Invoke();
        }

        IEnumerator PlayRoutine(OwnedMonster m)
        {
            var def = m.Def;
            var tierColor = TierColor(def.Stars);

            ArtSprites.Apply(portrait, ArtSprites.Portrait(def.ArtKey), Palette.UiPanel);
            portrait.rectTransform.localScale = Vector3.zero;
            portrait.color = new Color(1, 1, 1, 0);

            aura.color = new Color(tierColor.r, tierColor.g, tierColor.b, 0f);
            aura.rectTransform.localScale = Vector3.one * 0.4f;

            circle.color = new Color(tierColor.r, tierColor.g, tierColor.b, 0.85f);
            circle.rectTransform.localScale = Vector3.one * 0.6f;
            circle.rectTransform.localRotation = Quaternion.identity;

            titleText.text = "";
            subText.text = "";
            flash.color = new Color(1, 1, 1, 0);

            // Phase 1: Charge — circle spins up and scales in
            var chargeDur = 0.55f;
            var t = 0f;
            while (t < chargeDur)
            {
                t += Time.unscaledDeltaTime;
                var p = Mathf.Clamp01(t / chargeDur);
                var ease = 1f - Mathf.Pow(1f - p, 3f);
                circle.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.15f, ease);
                circle.rectTransform.Rotate(0f, 0f, -240f * Time.unscaledDeltaTime * (0.5f + p * 1.8f));
                aura.color = new Color(tierColor.r, tierColor.g, tierColor.b, p * 0.45f);
                aura.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.4f, 1.0f, ease);
                yield return null;
            }

            // Phase 2: Burst flash + elastic portrait pop
            flash.color = new Color(tierColor.r * 0.4f + 0.6f, tierColor.g * 0.4f + 0.6f, tierColor.b * 0.4f + 0.6f, 0.92f);
            portrait.color = Color.white;
            titleText.text = def.Name;
            titleText.color = tierColor;
            subText.text = $"{new string('★', Mathf.Clamp(def.Stars, 1, 5))}  {def.Element}";

            var popDur = 0.42f;
            t = 0f;
            while (t < popDur)
            {
                t += Time.unscaledDeltaTime;
                var p = Mathf.Clamp01(t / popDur);
                // Overshoot elastic curve
                var s = p < 0.7f
                    ? Mathf.Lerp(0.2f, 1.14f, p / 0.7f)
                    : Mathf.Lerp(1.14f, 1.0f, (p - 0.7f) / 0.3f);
                portrait.rectTransform.localScale = Vector3.one * s;
                flash.color = new Color(flash.color.r, flash.color.g, flash.color.b, Mathf.Lerp(0.92f, 0f, p));
                circle.rectTransform.Rotate(0f, 0f, -65f * Time.unscaledDeltaTime);
                yield return null;
            }

            portrait.rectTransform.localScale = Vector3.one;
            flash.color = new Color(1, 1, 1, 0);

            // Idle slow spin while player admires the summon
            while (root.activeSelf)
            {
                circle.rectTransform.Rotate(0f, 0f, -24f * Time.unscaledDeltaTime);
                var pulse = 0.95f + 0.06f * Mathf.Sin(Time.unscaledTime * 3.2f);
                aura.rectTransform.localScale = Vector3.one * pulse;
                yield return null;
            }
        }

        static Color TierColor(int stars)
        {
            if (stars >= 5) return new Color(1.0f, 0.84f, 0.28f, 1f); // Gold
            if (stars == 4) return new Color(0.76f, 0.48f, 1.0f, 1f); // Violet
            return new Color(0.55f, 0.85f, 1.0f, 1f);                 // Sky
        }

        static Image MakeImage(Transform parent, string name, Vector2 min, Vector2 max)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.preserveAspect = true;
            return img;
        }

        static Text MakeLabel(Transform parent, string text, int size, Color color, FontStyle style, Vector2 min, Vector2 max)
        {
            var go = new GameObject("Label", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.raycastTarget = false;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            var rt = t.rectTransform;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return t;
        }
    }
}
