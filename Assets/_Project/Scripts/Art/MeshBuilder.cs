using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace WordIsland
{
    /// <summary>
    /// Builds flat-shaded, vertex-coloured meshes as triangle soup.
    /// Every primitive is oriented outward automatically, so winding mistakes cannot
    /// produce invisible geometry.
    /// </summary>
    public class MeshBuilder
    {
        readonly List<Vector3> _verts = new List<Vector3>(512);
        readonly List<int> _tris = new List<int>(1024);
        readonly List<Color> _colors = new List<Color>(512);

        public int VertexCount => _verts.Count;

        public void Clear()
        {
            _verts.Clear();
            _tris.Clear();
            _colors.Clear();
        }

        public void AddTriangle(Vector3 a, Vector3 b, Vector3 c, Color color)
        {
            int i = _verts.Count;
            _verts.Add(a); _verts.Add(b); _verts.Add(c);
            _colors.Add(color); _colors.Add(color); _colors.Add(color);
            _tris.Add(i); _tris.Add(i + 1); _tris.Add(i + 2);
        }

        void AddTriOutward(Vector3 a, Vector3 b, Vector3 c, Vector3 center, Color color)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            Vector3 mid = (a + b + c) / 3f - center;
            if (Vector3.Dot(n, mid) < 0f) AddTriangle(a, c, b, color);
            else AddTriangle(a, b, c, color);
        }

        public void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color color)
        {
            AddTriangle(a, b, c, color);
            AddTriangle(a, c, d, color);
        }

        /// <summary>Quad with an explicit outward normal (used for flat panels and decals).</summary>
        public void AddQuadNormal(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, Color color)
        {
            Vector3 n = Vector3.Cross(b - a, c - a);
            if (Vector3.Dot(n, normal) < 0f) AddQuad(a, d, c, b, color);
            else AddQuad(a, b, c, d, color);
        }

        /// <summary>Quad wound so its face points away from a reference point (works for rings).</summary>
        public void AddQuadOutward(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 reference, Color color)
        {
            AddTriOutward(a, b, c, reference, color);
            AddTriOutward(a, c, d, reference, color);
        }

        public void AddBox(Vector3 center, Vector3 size, Color color, Quaternion? rot = null)
        {
            Quaternion q = rot ?? Quaternion.identity;
            Vector3 h = size * 0.5f;

            Vector3 P(float x, float y, float z) => center + q * new Vector3(x * h.x, y * h.y, z * h.z);

            // +Z
            AddTriOutward(P(-1, -1, 1), P(1, -1, 1), P(1, 1, 1), center, color);
            AddTriOutward(P(-1, -1, 1), P(1, 1, 1), P(-1, 1, 1), center, color);
            // -Z
            AddTriOutward(P(1, -1, -1), P(-1, -1, -1), P(-1, 1, -1), center, color);
            AddTriOutward(P(1, -1, -1), P(-1, 1, -1), P(1, 1, -1), center, color);
            // +X
            AddTriOutward(P(1, -1, 1), P(1, -1, -1), P(1, 1, -1), center, color);
            AddTriOutward(P(1, -1, 1), P(1, 1, -1), P(1, 1, 1), center, color);
            // -X
            AddTriOutward(P(-1, -1, -1), P(-1, -1, 1), P(-1, 1, 1), center, color);
            AddTriOutward(P(-1, -1, -1), P(-1, 1, 1), P(-1, 1, -1), center, color);
            // +Y
            AddTriOutward(P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), center, color);
            AddTriOutward(P(-1, 1, 1), P(1, 1, -1), P(-1, 1, -1), center, color);
            // -Y
            AddTriOutward(P(-1, -1, -1), P(1, -1, -1), P(1, -1, 1), center, color);
            AddTriOutward(P(-1, -1, -1), P(1, -1, 1), P(-1, -1, 1), center, color);
        }

        public void AddCylinder(Vector3 center, float radiusTop, float radiusBottom, float height,
            int segments, Color color, Quaternion? rot = null, bool showTop = true, bool showBottom = true)
        {
            segments = Mathf.Max(3, segments);
            Quaternion q = rot ?? Quaternion.identity;
            float hh = height * 0.5f;

            Vector3 Ring(int i, float radius, float y)
            {
                float a = i / (float)segments * Mathf.PI * 2f;
                return center + q * new Vector3(Mathf.Cos(a) * radius, y, Mathf.Sin(a) * radius);
            }

            for (int i = 0; i < segments; i++)
            {
                Vector3 b0 = Ring(i, radiusBottom, -hh);
                Vector3 b1 = Ring(i + 1, radiusBottom, -hh);
                Vector3 t0 = Ring(i, radiusTop, hh);
                Vector3 t1 = Ring(i + 1, radiusTop, hh);
                AddTriOutward(b0, t0, t1, center, color);
                AddTriOutward(b0, t1, b1, center, color);
            }

            if (showTop)
            {
                for (int i = 0; i < segments; i++)
                {
                    Vector3 t0 = Ring(i, radiusTop, hh);
                    Vector3 t1 = Ring(i + 1, radiusTop, hh);
                    AddTriOutward(center + q * new Vector3(0, hh, 0), t0, t1, center, color);
                }
            }

            if (showBottom)
            {
                for (int i = 0; i < segments; i++)
                {
                    Vector3 b0 = Ring(i, radiusBottom, -hh);
                    Vector3 b1 = Ring(i + 1, radiusBottom, -hh);
                    AddTriOutward(center + q * new Vector3(0, -hh, 0), b0, b1, center, color);
                }
            }
        }

        public void AddCone(Vector3 baseCenter, float radius, float height, int segments, Color color, Quaternion? rot = null)
        {
            segments = Mathf.Max(3, segments);
            Quaternion q = rot ?? Quaternion.identity;
            Vector3 apex = baseCenter + q * new Vector3(0, height, 0);

            Vector3 Ring(int i)
            {
                float a = i / (float)segments * Mathf.PI * 2f;
                return baseCenter + q * new Vector3(Mathf.Cos(a) * radius, 0, Mathf.Sin(a) * radius);
            }

            Vector3 mid = baseCenter + q * new Vector3(0, height * 0.33f, 0);

            for (int i = 0; i < segments; i++)
            {
                Vector3 b0 = Ring(i);
                Vector3 b1 = Ring(i + 1);
                AddTriOutward(b0, apex, b1, mid, color);
                AddTriOutward(baseCenter, b0, b1, mid, color);
            }
        }

        public void AddSphere(Vector3 center, Vector3 radius, int rings, int segments, Color color, float jitter = 0f, int seed = 1)
        {
            rings = Mathf.Max(2, rings);
            segments = Mathf.Max(3, segments);
            var rnd = new System.Random(seed);

            Vector3 P(int ring, int seg)
            {
                float v = ring / (float)rings;
                float phi = v * Mathf.PI;
                float theta = seg / (float)segments * Mathf.PI * 2f;
                float j = jitter > 0f ? 1f + ((float)rnd.NextDouble() - 0.5f) * jitter * 2f : 1f;
                return center + new Vector3(
                    Mathf.Sin(phi) * Mathf.Cos(theta) * radius.x * j,
                    Mathf.Cos(phi) * radius.y * j,
                    Mathf.Sin(phi) * Mathf.Sin(theta) * radius.z * j);
            }

            for (int r = 0; r < rings; r++)
            {
                for (int s = 0; s < segments; s++)
                {
                    Vector3 p00 = P(r, s);
                    Vector3 p01 = P(r, s + 1);
                    Vector3 p10 = P(r + 1, s);
                    Vector3 p11 = P(r + 1, s + 1);
                    AddTriOutward(p00, p01, p11, center, color);
                    AddTriOutward(p00, p11, p10, center, color);
                }
            }
        }

        /// <summary>Triangular prism roof. Cross-section triangle in XY, extruded along Z.</summary>
        public void AddPrism(Vector3 baseCenter, Vector3 size, Color color, Quaternion? rot = null)
        {
            Quaternion q = rot ?? Quaternion.identity;
            float hx = size.x * 0.5f, hz = size.z * 0.5f, h = size.y;

            Vector3 P(float x, float y, float z) => baseCenter + q * new Vector3(x, y, z);

            Vector3 a = P(-hx, 0, -hz);
            Vector3 b = P(hx, 0, -hz);
            Vector3 c = P(0, h, -hz);
            Vector3 d = P(-hx, 0, hz);
            Vector3 e = P(hx, 0, hz);
            Vector3 f = P(0, h, hz);

            AddTriOutward(a, b, c, baseCenter, color);           // back
            AddTriOutward(d, f, e, baseCenter, color);           // front
            AddQuadNormal(a, d, f, c, q * Vector3.left, color);  // left slope
            AddQuadNormal(b, c, f, e, q * Vector3.right, color); // right slope
            AddQuadNormal(a, d, e, b, q * Vector3.down, color);  // bottom
        }

        /// <summary>Four-sided hip roof pyramid.</summary>
        public void AddPyramid(Vector3 baseCenter, Vector3 size, Color color, Quaternion? rot = null)
        {
            Quaternion q = rot ?? Quaternion.identity;
            float hx = size.x * 0.5f, hz = size.z * 0.5f, h = size.y;
            Vector3 apex = baseCenter + q * new Vector3(0, h, 0);
            Vector3 a = baseCenter + q * new Vector3(-hx, 0, -hz);
            Vector3 b = baseCenter + q * new Vector3(hx, 0, -hz);
            Vector3 c = baseCenter + q * new Vector3(hx, 0, hz);
            Vector3 d = baseCenter + q * new Vector3(-hx, 0, hz);
            Vector3 mid = baseCenter + q * new Vector3(0, h * 0.25f, 0);
            AddTriOutward(a, b, apex, mid, color);
            AddTriOutward(b, c, apex, mid, color);
            AddTriOutward(c, d, apex, mid, color);
            AddTriOutward(d, a, apex, mid, color);
            AddTriOutward(a, d, c, mid, color);
            AddTriOutward(a, c, b, mid, color);
        }

        /// <summary>Adds an arbitrary sub-mesh produced by another builder (already transformed).</summary>
        public void AddBuilder(MeshBuilder other, Vector3 offset, Quaternion rotation, Color tint)
        {
            int start = _verts.Count;
            for (int i = 0; i < other._verts.Count; i++)
            {
                _verts.Add(offset + rotation * other._verts[i]);
                _colors.Add(other._colors[i] * tint);
            }
            for (int i = 0; i < other._tris.Count; i++) _tris.Add(start + other._tris[i]);
        }

        public Mesh Build(string name = "GeneratedMesh", Transform parent = null)
        {
            var mesh = new Mesh { name = name };
            if (_verts.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
            // Vertex alpha is reserved as an emissive mask; plain albedo must stay at zero.
            for (int i = 0; i < _colors.Count; i++)
            {
                Color c = _colors[i];
                c.a = 0f;
                _colors[i] = c;
            }
            mesh.SetVertices(_verts, 0, _verts.Count, 0);
            mesh.SetColors(_colors, 0, _colors.Count, 0);
            mesh.SetTriangles(_tris, 0, true);
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
