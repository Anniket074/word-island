using System.Collections.Generic;
using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Builds the floating diorama island for a theme, plus the eight piece anchors
    /// used by level data.
    /// </summary>
    public static class IslandBuilder
    {
        public const float Radius = 5.2f;
        const int Segments = 30;

        static readonly Dictionary<string, Mesh> Cache = new Dictionary<string, Mesh>();

        /// <summary>Anchor slots around the island top, in preference order.</summary>
        public static readonly Vector3[] Anchors =
        {
            new Vector3(-2.35f, 0.16f, -1.55f),
            new Vector3(-0.15f, 0.16f, -2.55f),
            new Vector3(2.15f, 0.16f, -1.85f),
            new Vector3(2.75f, 0.16f, 0.55f),
            new Vector3(0.95f, 0.16f, 2.35f),
            new Vector3(-1.75f, 0.16f, 2.05f),
            new Vector3(-3.05f, 0.16f, 0.45f),
            new Vector3(0.15f, 0.16f, 0.1f)
        };

        public static GameObject Create(IslandTheme theme, Transform parent)
        {
            var go = ArtLibrary.MeshObject("Island_" + theme.Id, BuildMesh(theme), parent);
            go.AddComponent<IslandIdle>();
            return go;
        }

        public static Mesh BuildMesh(IslandTheme theme)
        {
            if (Cache.TryGetValue(theme.Id, out var cached) && cached != null) return cached;

            var mb = new MeshBuilder();

            // Ring heights and radii shape the plateau: grass top, sand lip, rock underside.
            var top = RingPoints(5.0f, 0.14f, 0.03f, 11);
            var lip = RingPoints(5.5f, -0.02f, 0.04f, 23);
            var sandEdge = RingPoints(5.4f, -0.55f, 0.05f, 31);
            var rockUpper = RingPoints(4.9f, -1.25f, 0.09f, 41);
            var rockMid = RingPoints(3.6f, -2.35f, 0.12f, 53);
            var rockLow = RingPoints(1.95f, -3.25f, 0.14f, 67);
            var apex = new Vector3(0.12f, -4.05f, -0.08f);

            Color grass = theme.Grass;
            Color grassAlt = theme.GrassAlt;
            Color sand = theme.Sand;
            Color rock = theme.Rock;

            // Top surface: fan from the centre so the grass reads as one continuous cap.
            Vector3 center = new Vector3(0f, 0.2f, 0f);
            for (int i = 0; i < Segments; i++)
            {
                Vector3 a = top[i];
                Vector3 b = top[(i + 1) % Segments];
                Color c = Color.Lerp(grass, grassAlt, 0.08f + 0.12f * (0.5f + 0.5f * Mathf.Sin(i * 1.9f)));
                mb.AddTriangle(center, b, a, c);
            }

            Strip(mb, top, lip, new Vector3(0, 0.05f, 0), Color.Lerp(grass, sand, 0.35f));
            Strip(mb, lip, sandEdge, new Vector3(0, -0.3f, 0), sand);
            Strip(mb, sandEdge, rockUpper, new Vector3(0, -0.9f, 0), Color.Lerp(sand, rock, 0.35f));
            Strip(mb, rockUpper, rockMid, new Vector3(0, -1.8f, 0), rock);
            Strip(mb, rockMid, rockLow, new Vector3(0, -2.8f, 0), Palette.Darken(rock, 0.08f));
            Strip(mb, rockLow, apex, new Vector3(0, -3.4f, 0), Palette.Darken(rock, 0.16f));

            var mesh = mb.Build("MESH_Island_" + theme.Id);
            Cache[theme.Id] = mesh;
            return mesh;
        }

        static Vector3[] RingPoints(float radius, float y, float jitter, int seed)
        {
            var pts = new Vector3[Segments];
            for (int i = 0; i < Segments; i++)
            {
                float a = i / (float)Segments * Mathf.PI * 2f;
                float n = Mathf.Sin(a * 2.7f + seed * 0.7f) * 0.62f + Mathf.Sin(a * 5.1f + seed * 0.31f) * 0.38f;
                float r = radius * (1f + n * jitter);
                float yy = y + n * jitter * 0.4f;
                pts[i] = new Vector3(Mathf.Cos(a) * r, yy, Mathf.Sin(a) * r);
            }
            return pts;
        }

        static void Strip(MeshBuilder mb, Vector3[] upper, Vector3[] lower, Vector3 reference, Color color)
        {
            for (int i = 0; i < upper.Length; i++)
            {
                int j = (i + 1) % upper.Length;
                mb.AddQuadOutward(upper[i], upper[j], lower[j], lower[i], reference, color);
            }
        }

        static void Strip(MeshBuilder mb, Vector3[] upper, Vector3 apex, Vector3 reference, Color color)
        {
            for (int i = 0; i < upper.Length; i++)
            {
                int j = (i + 1) % upper.Length;
                mb.AddQuadOutward(upper[i], upper[j], apex, apex, reference, color);
            }
        }
    }

    /// <summary>Slow vertical bob that sells "this island is floating".</summary>
    public class IslandIdle : MonoBehaviour
    {
        Vector3 _base;
        float _phase;

        void Start()
        {
            _base = transform.localPosition;
            _phase = Random.value * Mathf.PI * 2f;
        }

        void Update()
        {
            if (Settings.ReducedMotion)
            {
                transform.localPosition = _base;
                return;
            }
            transform.localPosition = _base + Vector3.up * (Mathf.Sin(Time.time * 1.57f + _phase) * 0.05f);
        }
    }
}
