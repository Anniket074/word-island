using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Tiny software rasterizer used to generate the game's UI art at runtime.
    /// No sprite assets are shipped; every panel and icon is drawn from code.
    /// </summary>
    public class PixelCanvas
    {
        public readonly int Width;
        public readonly int Height;
        public readonly Color32[] Pixels;

        public PixelCanvas(int width, int height)
        {
            Width = width;
            Height = height;
            Pixels = new Color32[width * height];
        }

        public void Clear(Color color)
        {
            var c = (Color32)color;
            for (int i = 0; i < Pixels.Length; i++) Pixels[i] = c;
        }

        void Blend(int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height) return;
            int i = y * Width + x;
            if (_erase)
            {
                Color32 d0 = Pixels[i];
                d0.a = (byte)(d0.a * (1f - Mathf.Clamp01(color.a)));
                Pixels[i] = d0;
                return;
            }
            Color32 dst = Pixels[i];
            float sa = color.a;
            if (sa <= 0f) return;
            float da = dst.a / 255f;
            float oa = sa + da * (1f - sa);
            if (oa <= 0.0001f) { Pixels[i] = new Color32(0, 0, 0, 0); return; }
            float r = (color.r * sa + dst.r / 255f * da * (1f - sa)) / oa;
            float g = (color.g * sa + dst.g / 255f * da * (1f - sa)) / oa;
            float b = (color.b * sa + dst.b / 255f * da * (1f - sa)) / oa;
            Pixels[i] = new Color32((byte)(Mathf.Clamp01(r) * 255f), (byte)(Mathf.Clamp01(g) * 255f),
                (byte)(Mathf.Clamp01(b) * 255f), (byte)(Mathf.Clamp01(oa) * 255f));
        }

        public void FillRect(float x, float y, float w, float h, Color color)
        {
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            int x1 = Mathf.CeilToInt(x + w), y1 = Mathf.CeilToInt(y + h);
            for (int py = y0; py < y1; py++)
            for (int px = x0; px < x1; px++)
                Blend(px, py, color);
        }

        public void FillRectAA(float x, float y, float w, float h, Color color)
        {
            float x1 = x + w, y1 = y + h;
            int x0i = Mathf.FloorToInt(x) - 1, y0i = Mathf.FloorToInt(y) - 1;
            int x1i = Mathf.CeilToInt(x1) + 1, y1i = Mathf.CeilToInt(y1) + 1;
            for (int py = y0i; py < y1i; py++)
            for (int px = x0i; px < x1i; px++)
            {
                float cx = px + 0.5f, cy = py + 0.5f;
                float dx = Mathf.Min(cx - x, x1 - cx);
                float dy = Mathf.Min(cy - y, y1 - cy);
                float cover = Mathf.Clamp01(Mathf.Min(dx, dy) + 0.5f);
                if (cover <= 0f) continue;
                var c = color;
                c.a *= cover;
                Blend(px, py, c);
            }
        }

        public void FillRoundRect(float x, float y, float w, float h, float radius, Color color)
        {
            radius = Mathf.Min(radius, Mathf.Min(w, h) * 0.5f);
            float x1 = x + w, y1 = y + h;
            int px0 = Mathf.FloorToInt(x) - 1, py0 = Mathf.FloorToInt(y) - 1;
            int px1 = Mathf.CeilToInt(x1) + 1, py1 = Mathf.CeilToInt(y1) + 1;

            for (int py = py0; py < py1; py++)
            for (int px = px0; px < px1; px++)
            {
                float cx = px + 0.5f, cy = py + 0.5f;
                float clampedX = Mathf.Clamp(cx, x + radius, x1 - radius);
                float clampedY = Mathf.Clamp(cy, y + radius, y1 - radius);
                float d = Vector2.Distance(new Vector2(cx, cy), new Vector2(clampedX, clampedY));
                float cover = Mathf.Clamp01(radius - d + 0.5f);
                if (cover <= 0f) continue;
                var c = color;
                c.a *= cover;
                Blend(px, py, c);
            }
        }

        public void StrokeRoundRect(float x, float y, float w, float h, float radius, float thickness, Color color)
        {
            radius = Mathf.Min(radius, Mathf.Min(w, h) * 0.5f);
            float x1 = x + w, y1 = y + h;
            int px0 = Mathf.FloorToInt(x) - 1, py0 = Mathf.FloorToInt(y) - 1;
            int px1 = Mathf.CeilToInt(x1) + 1, py1 = Mathf.CeilToInt(y1) + 1;

            for (int py = py0; py < py1; py++)
            for (int px = px0; px < px1; px++)
            {
                float cx = px + 0.5f, cy = py + 0.5f;
                float clampedX = Mathf.Clamp(cx, x + radius, x1 - radius);
                float clampedY = Mathf.Clamp(cy, y + radius, y1 - radius);
                float d = Vector2.Distance(new Vector2(cx, cy), new Vector2(clampedX, clampedY));
                float outer = Mathf.Clamp01(radius - d + 0.5f);
                float inner = Mathf.Clamp01(radius - thickness - d + 0.5f);
                float cover = outer - inner;
                if (cover <= 0f) continue;
                var c = color;
                c.a *= cover;
                Blend(px, py, c);
            }
        }

        public void FillCircle(float cx, float cy, float radius, Color color)
        {
            int x0 = Mathf.FloorToInt(cx - radius) - 1, x1 = Mathf.CeilToInt(cx + radius) + 1;
            int y0 = Mathf.FloorToInt(cy - radius) - 1, y1 = Mathf.CeilToInt(cy + radius) + 1;
            for (int py = y0; py <= y1; py++)
            for (int px = x0; px <= x1; px++)
            {
                float d = Vector2.Distance(new Vector2(px + 0.5f, py + 0.5f), new Vector2(cx, cy));
                float cover = Mathf.Clamp01(radius - d + 0.5f);
                if (cover <= 0f) continue;
                var c = color;
                c.a *= cover;
                Blend(px, py, c);
            }
        }

        public void StrokeCircle(float cx, float cy, float radius, float thickness, Color color)
        {
            int x0 = Mathf.FloorToInt(cx - radius) - 2, x1 = Mathf.CeilToInt(cx + radius) + 2;
            int y0 = Mathf.FloorToInt(cy - radius) - 2, y1 = Mathf.CeilToInt(cy + radius) + 2;
            for (int py = y0; py <= y1; py++)
            for (int px = x0; px <= x1; px++)
            {
                float d = Vector2.Distance(new Vector2(px + 0.5f, py + 0.5f), new Vector2(cx, cy));
                float outer = Mathf.Clamp01(radius + thickness * 0.5f - d + 0.5f);
                float inner = Mathf.Clamp01(radius - thickness * 0.5f - d + 0.5f);
                float cover = outer - inner;
                if (cover <= 0f) continue;
                var c = color;
                c.a *= cover;
                Blend(px, py, c);
            }
        }

        public void Line(Vector2 a, Vector2 b, float thickness, Color color)
        {
            float len = Vector2.Distance(a, b);
            int steps = Mathf.CeilToInt(len * 2f) + 1;
            for (int i = 0; i <= steps; i++)
            {
                Vector2 p = Vector2.Lerp(a, b, i / (float)steps);
                FillCircle(p.x, p.y, thickness * 0.5f, color);
            }
        }

        public void Polyline(Vector2[] points, float thickness, Color color)
        {
            for (int i = 0; i < points.Length - 1; i++) Line(points[i], points[i + 1], thickness, color);
            for (int i = 0; i < points.Length; i++) FillCircle(points[i].x, points[i].y, thickness * 0.5f, color);
        }

        public void FillPolygon(Vector2[] pts, Color color)
        {
            if (pts.Length < 3) return;
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            for (int i = 0; i < pts.Length; i++)
            {
                minX = Mathf.Min(minX, pts[i].x); maxX = Mathf.Max(maxX, pts[i].x);
                minY = Mathf.Min(minY, pts[i].y); maxY = Mathf.Max(maxY, pts[i].y);
            }
            int x0 = Mathf.FloorToInt(minX) - 1, x1 = Mathf.CeilToInt(maxX) + 1;
            int y0 = Mathf.FloorToInt(minY) - 1, y1 = Mathf.CeilToInt(maxY) + 1;
            for (int py = y0; py <= y1; py++)
            for (int px = x0; px <= x1; px++)
            {
                if (!InsidePolygon(pts, px + 0.5f, py + 0.5f)) continue;
                Blend(px, py, color);
            }
        }

        static bool InsidePolygon(Vector2[] pts, float x, float y)
        {
            bool inside = false;
            for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
            {
                if ((pts[i].y > y) != (pts[j].y > y) &&
                    x < (pts[j].x - pts[i].x) * (y - pts[i].y) / (pts[j].y - pts[i].y) + pts[i].x)
                    inside = !inside;
            }
            return inside;
        }

        /// <summary>Filled arc ring segment, used for speaker arcs and smile shapes.</summary>
        public void Arc(float cx, float cy, float radius, float startDeg, float endDeg, float thickness, Color color)
        {
            int steps = Mathf.Max(6, Mathf.CeilToInt(Mathf.Abs(endDeg - startDeg) / 4f));
            for (int i = 0; i <= steps; i++)
            {
                float a = Mathf.Lerp(startDeg, endDeg, i / (float)steps) * Mathf.Deg2Rad;
                FillCircle(cx + Mathf.Cos(a) * radius, cy + Mathf.Sin(a) * radius, thickness * 0.5f, color);
            }
        }

        bool _erase;

        public void PunchCircle(float cx, float cy, float radius)
        {
            _erase = true;
            FillCircle(cx, cy, radius, Color.white);
            _erase = false;
        }

        public void PunchRect(float x, float y, float w, float h)
        {
            _erase = true;
            FillRectAA(x, y, w, h, Color.white);
            _erase = false;
        }

        public void PunchRoundRect(float x, float y, float w, float h, float radius)
        {
            _erase = true;
            FillRoundRect(x, y, w, h, radius, Color.white);
            _erase = false;
        }

        public void PunchPolygon(Vector2[] pts)
        {
            _erase = true;
            FillPolygon(pts, Color.white);
            _erase = false;
        }

        public void PunchLine(Vector2 a, Vector2 b, float thickness)
        {
            _erase = true;
            Line(a, b, thickness, Color.white);
            _erase = false;
        }

        public Texture2D ToTexture(string name = "Generated")
        {
            var tex = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
            {
                name = name,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            tex.SetPixels32(Pixels);
            tex.Apply(false, false);
            return tex;
        }
    }
}
