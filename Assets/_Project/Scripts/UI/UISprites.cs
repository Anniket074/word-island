using System.Collections.Generic;
using UnityEngine;

namespace WordIsland
{
    public enum IconId
    {
        None,
        Coin,
        Star,
        Hint,
        Shuffle,
        Plus,
        Pause,
        Home,
        Gear,
        Sound,
        SoundOff,
        Back,
        Close,
        Check,
        Lock,
        Video,
        Calendar,
        Postcard,
        Play,
        Trophy,
        Stamp,
        Grid,
        Arrow,
        Gift,
        Frame
    }

    /// <summary>
    /// Generates and caches every sprite used by the UI. White artwork is tinted by Image.color,
    /// so each shape only needs one texture.
    /// </summary>
    public static class UISprites
    {
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite Panel(int radius)
        {
            string key = "panel" + radius;
            if (Cache.TryGetValue(key, out var s)) return s;

            int pad = 2;
            int size = radius * 2 + pad * 2 + 4;
            var c = new PixelCanvas(size, size);
            c.Clear(new Color(1, 1, 1, 0));
            c.FillRoundRect(pad, pad, size - pad * 2, size - pad * 2, radius, Color.white);
            var tex = c.ToTexture("UI_Panel_" + radius);
            s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(radius + 1, radius + 1, radius + 1, radius + 1));
            Cache[key] = s;
            return s;
        }

        public static Sprite Circle
        {
            get
            {
                const string key = "circle";
                if (Cache.TryGetValue(key, out var s)) return s;
                var c = new PixelCanvas(64, 64);
                c.Clear(new Color(1, 1, 1, 0));
                c.FillCircle(32, 32, 30, Color.white);
                var tex = c.ToTexture("UI_Circle");
                s = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 100f);
                Cache[key] = s;
                return s;
            }
        }

        public static Sprite Glow
        {
            get
            {
                const string key = "glow";
                if (Cache.TryGetValue(key, out var s)) return s;
                var c = new PixelCanvas(64, 64);
                c.Clear(new Color(1, 1, 1, 0));
                for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(32, 32)) / 32f;
                    float a = Mathf.Clamp01(1f - d);
                    c.Pixels[y * 64 + x] = new Color(1, 1, 1, a * a);
                }
                var tex = c.ToTexture("UI_Glow");
                s = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 100f);
                Cache[key] = s;
                return s;
            }
        }

        public static Sprite Icon(IconId id, bool filled = true)
        {
            string key = "icon_" + id + (filled ? "" : "_o");
            if (Cache.TryGetValue(key, out var s)) return s;

            const int S = 64;
            var c = new PixelCanvas(S, S);
            c.Clear(new Color(1, 1, 1, 0));
            Color w = Color.white;
            float ink = 5f;

            switch (id)
            {
                case IconId.Coin:
                    c.FillCircle(32, 32, 27, w);
                    c.PunchCircle(32, 32, 20);
                    c.FillCircle(32, 32, 10, w);
                    break;

                case IconId.Star:
                    c.FillPolygon(StarPoints(32, 30, 29, 13, -90), w);
                    break;

                case IconId.Hint:
                    c.FillCircle(32, 38, 17, w);
                    c.FillRoundRect(25, 12, 14, 12, 3, w);
                    c.FillRoundRect(27, 5, 10, 5, 2, w);
                    break;

                case IconId.Shuffle:
                    c.Line(new Vector2(8, 46), new Vector2(56, 44), ink, w);
                    c.Line(new Vector2(12, 18), new Vector2(56, 46), ink, w);
                    c.FillPolygon(new[] { new Vector2(56, 44), new Vector2(42, 47), new Vector2(48, 34) }, w);
                    c.FillPolygon(new[] { new Vector2(12, 18), new Vector2(26, 15), new Vector2(20, 28) }, w);
                    break;

                case IconId.Plus:
                    c.FillRoundRect(27, 8, 10, 48, 4, w);
                    c.FillRoundRect(8, 27, 48, 10, 4, w);
                    break;

                case IconId.Pause:
                    c.FillRoundRect(15, 10, 12, 44, 5, w);
                    c.FillRoundRect(37, 10, 12, 44, 5, w);
                    break;

                case IconId.Play:
                    c.FillPolygon(new[] { new Vector2(20, 10), new Vector2(54, 32), new Vector2(20, 54) }, w);
                    break;

                case IconId.Home:
                    c.FillPolygon(new[] { new Vector2(32, 4), new Vector2(64, 34), new Vector2(0, 34) }, w);
                    c.FillRoundRect(15, 32, 34, 28, 3, w);
                    break;

                case IconId.Gear:
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * 45f * Mathf.Deg2Rad;
                        c.FillCircle(32 + Mathf.Cos(a) * 23, 32 + Mathf.Sin(a) * 23, 7, w);
                    }
                    c.FillCircle(32, 32, 21, w);
                    c.PunchCircle(32, 32, 9);
                    break;

                case IconId.Sound:
                    c.FillPolygon(new[] { new Vector2(8, 24), new Vector2(22, 24), new Vector2(38, 10), new Vector2(38, 54), new Vector2(22, 40), new Vector2(8, 40) }, w);
                    c.Arc(40, 32, 12, -55, 55, 5, w);
                    c.Arc(40, 32, 20, -50, 50, 5, w);
                    break;

                case IconId.SoundOff:
                    c.FillPolygon(new[] { new Vector2(6, 24), new Vector2(20, 24), new Vector2(34, 10), new Vector2(34, 54), new Vector2(20, 40), new Vector2(6, 40) }, w);
                    c.Line(new Vector2(40, 22), new Vector2(58, 42), 5, w);
                    c.Line(new Vector2(58, 22), new Vector2(40, 42), 5, w);
                    break;

                case IconId.Back:
                    c.Polyline(new[] { new Vector2(40, 8), new Vector2(16, 32), new Vector2(40, 56) }, 9, w);
                    break;

                case IconId.Arrow:
                    c.Line(new Vector2(8, 32), new Vector2(50, 32), 9, w);
                    c.FillPolygon(new[] { new Vector2(58, 32), new Vector2(40, 46), new Vector2(40, 18) }, w);
                    break;

                case IconId.Close:
                    c.Line(new Vector2(12, 12), new Vector2(52, 52), 9, w);
                    c.Line(new Vector2(52, 12), new Vector2(12, 52), 9, w);
                    break;

                case IconId.Check:
                    c.Polyline(new[] { new Vector2(10, 34), new Vector2(24, 18), new Vector2(54, 48) }, 9, w);
                    break;

                case IconId.Lock:
                    c.Arc(32, 22, 14, 0, 180, 7, w);
                    c.FillRoundRect(17, 26, 30, 26, 5, w);
                    c.PunchCircle(32, 38, 3.5f);
                    break;

                case IconId.Video:
                    c.FillRoundRect(6, 14, 52, 36, 8, w);
                    c.PunchPolygon(new[] { new Vector2(28, 24), new Vector2(42, 32), new Vector2(28, 40) });
                    break;

                case IconId.Calendar:
                    c.FillRoundRect(8, 12, 48, 44, 6, w);
                    c.PunchRect(14, 30, 36, 20);
                    c.PunchRect(16, 18, 6, 6);
                    c.PunchRect(29, 18, 6, 6);
                    c.PunchRect(42, 18, 6, 6);
                    break;

                case IconId.Postcard:
                    c.FillRoundRect(6, 16, 52, 34, 5, w);
                    c.PunchRect(12, 22, 18, 12);
                    c.PunchLine(new Vector2(34, 46), new Vector2(52, 46), 3);
                    c.PunchLine(new Vector2(34, 38), new Vector2(52, 38), 3);
                    c.PunchLine(new Vector2(34, 30), new Vector2(48, 30), 3);
                    break;

                case IconId.Trophy:
                    c.FillRoundRect(20, 34, 24, 14, 4, w);
                    c.FillPolygon(new[] { new Vector2(20, 44), new Vector2(44, 44), new Vector2(38, 58), new Vector2(26, 58) }, w);
                    c.Arc(18, 40, 9, 90, 270, 5, w);
                    c.Arc(46, 40, 9, -90, 90, 5, w);
                    c.FillRoundRect(26, 6, 12, 6, 2, w);
                    break;

                case IconId.Stamp:
                    c.FillRoundRect(14, 14, 36, 36, 3, w);
                    c.PunchRoundRect(24, 24, 16, 16, 2);
                    break;

                case IconId.Grid:
                    c.FillRoundRect(8, 8, 20, 20, 4, w);
                    c.FillRoundRect(36, 8, 20, 20, 4, w);
                    c.FillRoundRect(8, 36, 20, 20, 4, w);
                    c.FillRoundRect(36, 36, 20, 20, 4, w);
                    break;

                case IconId.Gift:
                    c.FillRoundRect(8, 10, 48, 40, 5, w);
                    c.PunchRect(29, 10, 6, 40);
                    c.PunchRect(8, 27, 48, 6);
                    c.FillRoundRect(24, 44, 16, 14, 4, w);
                    c.FillCircle(22, 50, 10, w);
                    c.FillCircle(42, 50, 10, w);
                    break;

                case IconId.Frame:
                    c.StrokeRoundRect(8, 8, 48, 48, 6, 6, w);
                    c.StrokeRoundRect(20, 20, 24, 24, 3, 4, w);
                    break;

                default:
                    c.FillCircle(32, 32, 22, w);
                    break;
            }

            var tex = c.ToTexture("UI_Icon_" + id);
            s = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 100f);
            Cache[key] = s;
            return s;
        }

        static Vector2[] StarPoints(float cx, float cy, float outer, float inner, float startDeg)
        {
            var pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float a = (startDeg + i * 36f) * Mathf.Deg2Rad;
                float r = i % 2 == 0 ? outer : inner;
                pts[i] = new Vector2(cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r);
            }
            return pts;
        }

        /// <summary>Slider knob: cream disc with an ink ring so it reads on a cream panel.</summary>
        public static Sprite Knob
        {
            get
            {
                const string key = "knob";
                if (Cache.TryGetValue(key, out var s)) return s;

                const int size = 96;
                var c = new PixelCanvas(size, size);
                c.Clear(new Color(1, 1, 1, 0));
                c.FillCircle(size * 0.5f, size * 0.5f, size * 0.46f, Palette.Ink);
                c.FillCircle(size * 0.5f, size * 0.5f, size * 0.38f, Palette.UiCream);
                c.FillCircle(size * 0.5f, size * 0.5f, size * 0.2f, Palette.Success);

                var tex = c.ToTexture("UI_Knob");
                s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
                Cache[key] = s;
                return s;
            }
        }

        /// <summary>Cartoon pointing hand used by the level-1 tutorial. Ink outline baked in.</summary>
        public static Sprite Hand
        {
            get
            {
                const string key = "hand";
                if (Cache.TryGetValue(key, out var s)) return s;

                const int size = 96;
                var c = new PixelCanvas(size, size);
                c.Clear(new Color(1, 1, 1, 0));

                Color ink = Palette.Ink;
                Color cream = Palette.UiCream;

                // Ink silhouette first, then the cream hand inset by three pixels.
                c.FillRoundRect(28, 40, 44, 44, 16, ink);
                c.FillRoundRect(40, 8, 18, 44, 9, ink);
                c.FillRoundRect(14, 46, 20, 30, 10, ink);

                c.FillRoundRect(32, 44, 36, 36, 12, cream);
                c.FillRoundRect(44, 13, 10, 34, 5, cream);
                c.FillRoundRect(18, 50, 13, 22, 6, cream);

                // Cuff detail
                c.FillRectAA(32, 78, 36, 6, Palette.Hex("D9C49B"));

                var tex = c.ToTexture("UI_Hand");
                s = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.9f), 100f);
                Cache[key] = s;
                return s;
            }
        }
    }
}
