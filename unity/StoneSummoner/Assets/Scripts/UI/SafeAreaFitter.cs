using UnityEngine;

namespace StoneSummoner.UI
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        RectTransform rt;
        Rect last;

        void Awake() => rt = (RectTransform)transform;

        void OnEnable() => Apply(Screen.safeArea);

        void Update()
        {
            if (Screen.safeArea != last) Apply(Screen.safeArea);
        }

        public void Apply(Rect safe)
        {
            last = safe;
            var anchorMin = safe.position;
            var anchorMax = safe.position + safe.size;
            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
