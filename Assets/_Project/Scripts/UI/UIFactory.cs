using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WordIsland
{
    /// <summary>
    /// Code-built UI in the GDD's chunky cream-and-ink style: rounded cards, inset borders
    /// and an offset shadow. Everything is a plain uGUI object so it stays cheap on WebGL.
    /// </summary>
    public static class UIFactory
    {
        public const float ReferenceWidth = 1280f;
        public const float ReferenceHeight = 720f;

        public static Canvas CreateCanvas(string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            scaler.referencePixelsPerUnit = 100f;

            EnsureEventSystem();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            UnityEngine.Object.DontDestroyOnLoad(go);
        }

        public static RectTransform Node(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        public static RectTransform Stretch(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            rt.pivot = new Vector2(0.5f, 0.5f);
            return rt;
        }

        public static RectTransform Anchor(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Image Image(Transform parent, string name, Sprite sprite, Color color, bool raycast = false)
        {
            var rt = Node(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = raycast;
            if (sprite != null && sprite.border.sqrMagnitude > 0f) img.type = UnityEngine.UI.Image.Type.Sliced;
            return img;
        }

        public static Image Solid(Transform parent, string name, Color color, bool raycast = false)
        {
            var img = Image(parent, name, null, color, raycast);
            return img;
        }

        /// <summary>Rounded card with an ink border and soft offset shadow.</summary>
        public static RectTransform Card(Transform parent, string name, Color fill, int radius = 18,
            Color? border = null, bool shadow = true, float borderPadding = 3f)
        {
            var root = Node(parent, name);

            if (shadow)
            {
                var sh = Image(root, "Shadow", UISprites.Panel(radius), new Color(0.18f, 0.15f, 0.13f, 0.22f));
                Stretch(sh.rectTransform, -1, -7, -1, 7);
                sh.rectTransform.offsetMin += new Vector2(0, 0);
            }

            var bd = Image(root, "Border", UISprites.Panel(radius), border ?? Palette.Ink);
            Stretch(bd.rectTransform, -borderPadding, -borderPadding, -borderPadding, -borderPadding);

            var bg = Image(root, "Fill", UISprites.Panel(radius), fill, true);
            Stretch(bg.rectTransform);

            return root;
        }

        public static TextMeshProUGUI Text(Transform parent, string content, float size, Color color,
            bool heading = false, TextAlignmentOptions align = TextAlignmentOptions.Center, string name = "Text")
        {
            var rt = Node(parent, name);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = heading ? UIFonts.Heading : UIFonts.Body;
            t.text = content;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.raycastTarget = false;
            t.overflowMode = TextOverflowModes.Overflow;
            t.richText = true;
            return t;
        }

        public class ButtonRef
        {
            public Button Button;
            public RectTransform Root;
            public Image Fill;
            public TextMeshProUGUI Label;
            public Image Icon;
        }

        public static ButtonRef Button(Transform parent, string label, Color fill, Vector2 size,
            Action onClick, IconId icon = IconId.None, float fontSize = 30f, bool heading = true,
            Color? textColor = null, int radius = 16)
        {
            var root = Node(parent, "Button_" + label);
            root.sizeDelta = size;

            var shadow = Image(root, "Shadow", UISprites.Panel(radius), new Color(0.17f, 0.14f, 0.12f, 0.30f));
            Stretch(shadow.rectTransform, 0, -6, 0, 6);

            var border = Image(root, "Border", UISprites.Panel(radius), Palette.Ink);
            Stretch(border.rectTransform, -3, -3, -3, -3);

            var fillImg = Image(root, "Fill", UISprites.Panel(radius), fill, true);
            Stretch(fillImg.rectTransform);

            var btn = root.gameObject.AddComponent<Button>();
            btn.targetGraphic = fillImg;
            btn.transition = Selectable.Transition.None;
            if (onClick != null) btn.onClick.AddListener(() => onClick());

            var content = Node(root, "Content");
            Stretch(content);

            var br = new ButtonRef { Button = btn, Root = root, Fill = fillImg };

            float iconSize = Mathf.Min(size.y * 0.5f, 40f);

            var text = Text(content, label, fontSize, textColor ?? Palette.Ink, heading,
                icon == IconId.None ? TextAlignmentOptions.Center : TextAlignmentOptions.Left);
            text.ForceMeshUpdate();

            if (icon != IconId.None)
            {
                float textWidth = Mathf.Min(text.GetPreferredValues(label).x + 4f, size.x - iconSize - 48f);
                float totalWidth = iconSize + 10f + textWidth;
                float startX = -totalWidth * 0.5f;

                var ic = Image(content, "Icon", UISprites.Icon(icon), Palette.Ink);
                Anchor(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(startX + iconSize * 0.5f, 0f), new Vector2(iconSize, iconSize));
                br.Icon = ic;

                Anchor(text.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f),
                    new Vector2(startX + iconSize + 10f, 0f), new Vector2(textWidth, size.y * 0.8f));
            }
            else
            {
                Stretch(text.rectTransform, 14, 0, 14, 0);
            }

            br.Label = text;

            root.gameObject.AddComponent<ButtonJuice>();
            return br;
        }

        public static ButtonRef IconButton(Transform parent, IconId icon, Vector2 size, Action onClick,
            Color? fill = null, float iconScale = 0.55f)
        {
            var br = Button(parent, "", fill ?? Palette.UiCream, size, onClick, IconId.None, 24f);
            UnityEngine.Object.Destroy(br.Label.gameObject);
            br.Label = null;
            br.Icon = Image(br.Root, "Icon", UISprites.Icon(icon), Palette.Ink);
            Anchor(br.Icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                size * iconScale);
            return br;
        }

        public static Image IconTag(Transform parent, IconId icon, float size, Color color, string name = "Icon")
        {
            var img = Image(parent, name, UISprites.Icon(icon), color);
            img.rectTransform.sizeDelta = new Vector2(size, size);
            return img;
        }

        public static void SetLabel(ButtonRef br, string text)
        {
            if (br.Label != null) br.Label.text = text;
        }

        /// <summary>Small notification dot, used for unclaimed gifts.</summary>
        public static void AddBadge(RectTransform target, Color color)
        {
            if (target == null) return;
            var dot = Image(target, "Badge", UISprites.Circle, color);
            Anchor(dot.rectTransform, new Vector2(1f, 1f), new Vector2(0.5f, 0.5f), new Vector2(-2f, -2f), new Vector2(18f, 18f));
        }

        /// <summary>Horizontal slider built from plain images; no prefabs involved.</summary>
        public static Slider Slider(Transform parent, float value, Vector2 size, System.Action<float> onChanged,
            Color? fillColor = null)
        {
            var root = Node(parent, "Slider");
            root.sizeDelta = size;

            var track = Image(root, "Track", UISprites.Panel(12), Palette.Hex("D9CBB2"));
            Stretch(track.rectTransform, 0, size.y * 0.32f, 0, size.y * 0.32f);

            var fillArea = Node(root, "FillArea");
            Stretch(fillArea, 0, size.y * 0.32f, 0, size.y * 0.32f);
            var fill = Image(fillArea, "Fill", UISprites.Panel(12), fillColor ?? Palette.Success);
            Stretch(fill.rectTransform);

            var handleArea = Node(root, "HandleArea");
            Stretch(handleArea, 12, 0, 12, 0);

            var slider = root.gameObject.AddComponent<UnityEngine.UI.Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = null;
            slider.targetGraphic = fill;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = Mathf.Clamp01(value);
            slider.onValueChanged.AddListener(v => onChanged?.Invoke(v));

            // The knob rides the fill edge so it stays circular regardless of slider internals.
            var knob = Image(fill.rectTransform, "Knob", UISprites.Knob, Color.white, true);
            knob.rectTransform.anchorMin = new Vector2(1f, 0.5f);
            knob.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            knob.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            knob.rectTransform.anchoredPosition = Vector2.zero;
            knob.rectTransform.sizeDelta = new Vector2(size.y, size.y);
            return slider;
        }

        /// <summary>Chunky on/off switch with an icon that reflects state.</summary>
        public static ButtonRef Toggle(Transform parent, string label, bool initial, Vector2 size, System.Action<bool> onChanged)
        {
            bool state = initial;
            ButtonRef br = null;

            br = Button(parent, label, state ? Palette.Success : Palette.Hex("D9CBB2"), size, () =>
            {
                state = !state;
                br.Fill.color = state ? Palette.Success : Palette.Hex("D9CBB2");
                br.Label.text = (state ? "On  ·  " : "Off  ·  ") + label;
                onChanged?.Invoke(state);
            }, IconId.None, 24f);

            br.Label.text = (state ? "On  ·  " : "Off  ·  ") + label;
            return br;
        }
    }
}
