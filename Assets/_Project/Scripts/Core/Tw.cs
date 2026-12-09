using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace WordIsland
{
    public enum Ease
    {
        Linear,
        OutQuad,
        OutCubic,
        OutBack,
        InOutCubic,
        InQuad
    }

    /// <summary>
    /// Minimal tween engine. The GDD's animation table is all short eased transforms,
    /// so a tiny coroutine driver beats pulling in a tween package.
    /// </summary>
    public class Tw : MonoBehaviour
    {
        static Tw _runner;

        static Tw Runner
        {
            get
            {
                if (_runner == null)
                {
                    var go = new GameObject("~TweenRunner");
                    UnityEngine.Object.DontDestroyOnLoad(go);
                    go.hideFlags = HideFlags.HideAndDontSave;
                    _runner = go.AddComponent<Tw>();
                }
                return _runner;
            }
        }

        public static float Apply(Ease ease, float t)
        {
            t = Mathf.Clamp01(t);
            switch (ease)
            {
                case Ease.OutQuad: return 1f - (1f - t) * (1f - t);
                case Ease.OutCubic: return 1f - Mathf.Pow(1f - t, 3f);
                case Ease.InQuad: return t * t;
                case Ease.InOutCubic: return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
                case Ease.OutBack:
                    const float c1 = 1.70158f;
                    const float c3 = c1 + 1f;
                    return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
                default: return t;
            }
        }

        public static void Kill(MonoBehaviour target)
        {
            if (target != null) target.StopAllCoroutines();
        }

        public static Coroutine Run(IEnumerator routine) => Runner.StartCoroutine(routine);

        public static void Delay(float seconds, Action action)
        {
            if (action == null) return;
            Run(DelayRoutine(seconds, action));
        }

        static IEnumerator DelayRoutine(float seconds, Action action)
        {
            if (seconds > 0f) yield return new WaitForSecondsRealtime(seconds);
            action();
        }

        public static void Scale(Transform t, Vector3 to, float duration, Ease ease = Ease.OutCubic, Action done = null)
        {
            if (t == null) return;
            Run(ScaleRoutine(t, to, duration, ease, done));
        }

        static IEnumerator ScaleRoutine(Transform t, Vector3 to, float duration, Ease ease, Action done)
        {
            Vector3 from = t.localScale;
            float time = 0f;
            while (time < duration && t != null)
            {
                time += Time.unscaledDeltaTime;
                float k = Apply(ease, time / duration);
                if (t != null) t.localScale = Vector3.LerpUnclamped(from, to, k);
                yield return null;
            }
            if (t != null) t.localScale = to;
            done?.Invoke();
        }

        public static void ScalePop(Transform t, float peak, float duration)
        {
            if (t == null) return;
            Run(ScalePopRoutine(t, peak, duration));
        }

        static IEnumerator ScalePopRoutine(Transform t, float peak, float duration)
        {
            Vector3 baseScale = Vector3.one;
            float half = duration * 0.45f;
            float time = 0f;
            while (time < half && t != null)
            {
                time += Time.unscaledDeltaTime;
                float k = Apply(Ease.OutQuad, time / half);
                t.localScale = Vector3.LerpUnclamped(baseScale, Vector3.one * peak, k);
                yield return null;
            }
            time = 0f;
            while (time < duration - half && t != null)
            {
                time += Time.unscaledDeltaTime;
                float k = Apply(Ease.OutBack, time / (duration - half));
                t.localScale = Vector3.LerpUnclamped(Vector3.one * peak, baseScale, k);
                yield return null;
            }
            if (t != null) t.localScale = baseScale;
        }

        public static void Move(RectTransform rt, Vector2 to, float duration, Ease ease = Ease.OutCubic, Action done = null)
        {
            if (rt == null) return;
            Run(MoveRoutine(rt, to, duration, ease, done));
        }

        static IEnumerator MoveRoutine(RectTransform rt, Vector2 to, float duration, Ease ease, Action done)
        {
            Vector2 from = rt.anchoredPosition;
            float time = 0f;
            while (time < duration && rt != null)
            {
                time += Time.unscaledDeltaTime;
                if (rt != null) rt.anchoredPosition = Vector2.LerpUnclamped(from, to, Apply(ease, time / duration));
                yield return null;
            }
            if (rt != null) rt.anchoredPosition = to;
            done?.Invoke();
        }

        public static void MoveWorld(Transform t, Vector3 to, float duration, Ease ease = Ease.OutCubic, Action done = null)
        {
            if (t == null) return;
            Run(MoveWorldRoutine(t, to, duration, ease, done));
        }

        static IEnumerator MoveWorldRoutine(Transform t, Vector3 to, float duration, Ease ease, Action done)
        {
            Vector3 from = t.position;
            float time = 0f;
            while (time < duration && t != null)
            {
                time += Time.unscaledDeltaTime;
                if (t != null) t.position = Vector3.LerpUnclamped(from, to, Apply(ease, time / duration));
                yield return null;
            }
            if (t != null) t.position = to;
            done?.Invoke();
        }

        public static void Fade(CanvasGroup group, float to, float duration, Action done = null)
        {
            if (group == null) return;
            Run(FadeRoutine(group, to, duration, done));
        }

        static IEnumerator FadeRoutine(CanvasGroup group, float to, float duration, Action done)
        {
            float from = group.alpha;
            float time = 0f;
            while (time < duration && group != null)
            {
                time += Time.unscaledDeltaTime;
                if (group != null) group.alpha = Mathf.Lerp(from, to, Apply(Ease.OutQuad, time / duration));
                yield return null;
            }
            if (group != null) group.alpha = to;
            done?.Invoke();
        }

        public static void Shake(Transform t, float magnitude, float duration)
        {
            if (t == null) return;
            Run(ShakeRoutine(t, magnitude, duration));
        }

        static IEnumerator ShakeRoutine(Transform t, float magnitude, float duration)
        {
            Vector3 origin = t.localPosition;
            float time = 0f;
            while (time < duration && t != null)
            {
                time += Time.unscaledDeltaTime;
                float falloff = 1f - Mathf.Clamp01(time / duration);
                float x = Mathf.Sin(time * 70f) * magnitude * falloff;
                if (t != null) t.localPosition = origin + new Vector3(x, 0, 0);
                yield return null;
            }
            if (t != null) t.localPosition = origin;
        }

        public static void Pulse(UnityEngine.UI.Image img, float duration)
        {
            if (img == null) return;
            Run(PulseRoutine(img, duration));
        }

        static IEnumerator PulseRoutine(UnityEngine.UI.Image img, float duration)
        {
            float time = 0f;
            while (time < duration && img != null)
            {
                time += Time.unscaledDeltaTime;
                float k = Mathf.Sin(time / duration * Mathf.PI);
                if (img != null) img.color = new Color(img.color.r, img.color.g, img.color.b, 0.35f + 0.65f * k);
                yield return null;
            }
        }
    }

    /// <summary>Press feedback for every button: gentle scale and a tiny lift.</summary>
    public class ButtonJuice : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler,
        UnityEngine.EventSystems.IPointerUpHandler, UnityEngine.EventSystems.IPointerExitHandler
    {
        bool _pressed;

        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData)
        {
            _pressed = true;
            transform.localScale = Vector3.one * 0.95f;
        }

        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_pressed) return;
            _pressed = false;
            Tw.Scale(transform, Vector3.one, 0.18f, Ease.OutBack);
        }

        public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (!_pressed) return;
            _pressed = false;
            Tw.Scale(transform, Vector3.one, 0.18f, Ease.OutBack);
        }

        void OnDisable()
        {
            transform.localScale = Vector3.one;
        }
    }
}
