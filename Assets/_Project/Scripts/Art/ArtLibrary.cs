using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Shared runtime art: materials, the soft blob shadow, meshes and the sky gradient.
    /// Everything is generated so the build stays tiny.
    /// </summary>
    public static class ArtLibrary
    {
        static Material _world;
        static Material _shadow;
        static Mesh _quad;
        static Mesh _quadXY;
        static Texture2D _shadowTex;
        static Texture2D _skyTex;
        static Mesh _disc;
        static Shader _transparentShader;

        public static Shader TransparentShader
        {
            get
            {
                if (_transparentShader == null) _transparentShader = Shader.Find("WordIsland/UnlitTransparent");
                return _transparentShader;
            }
        }

        public static Material World
        {
            get
            {
                if (_world == null) _world = Resources.Load<Material>("WorldMaterial");
                if (_world == null) _world = new Material(Shader.Find("WordIsland/FlatVertexColor"));
                return _world;
            }
        }

        public static Material Shadow
        {
            get
            {
                if (_shadow == null) _shadow = Resources.Load<Material>("ShadowMaterial");
                if (_shadow == null)
                {
                    _shadow = new Material(TransparentShader);
                    _shadow.SetTexture("_MainTex", ShadowTexture);
                }
                return _shadow;
            }
        }

        public static Texture2D ShadowTexture
        {
            get
            {
                if (_shadowTex != null) return _shadowTex;
                const int size = 64;
                _shadowTex = new Texture2D(size, size, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear,
                    name = "TEX_BlobShadow"
                };
                var px = new Color32[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) / size * 2f - 1f;
                    float dy = (y + 0.5f) / size * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * 0.55f;
                    px[y * size + x] = new Color(0.12f, 0.10f, 0.09f, a);
                }
                _shadowTex.SetPixels32(px);
                _shadowTex.Apply(false, false);
                return _shadowTex;
            }
        }

        public static Mesh Quad
        {
            get
            {
                if (_quad != null) return _quad;
                _quad = new Mesh { name = "Quad_XZ" };
                _quad.vertices = new[]
                {
                    new Vector3(-0.5f, 0, -0.5f), new Vector3(0.5f, 0, -0.5f),
                    new Vector3(0.5f, 0, 0.5f), new Vector3(-0.5f, 0, 0.5f)
                };
                _quad.uv = new[]
                {
                    new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1)
                };
                _quad.colors = new[] { Color.white, Color.white, Color.white, Color.white };
                _quad.triangles = new[] { 0, 2, 1, 0, 3, 2 };
                _quad.RecalculateNormals();
                _quad.RecalculateBounds();
                return _quad;
            }
        }

        public static Mesh QuadXY
        {
            get
            {
                if (_quadXY != null) return _quadXY;
                _quadXY = new Mesh { name = "Quad_XY" };
                _quadXY.vertices = new[]
                {
                    new Vector3(-0.5f, -0.5f, 0), new Vector3(0.5f, -0.5f, 0),
                    new Vector3(0.5f, 0.5f, 0), new Vector3(-0.5f, 0.5f, 0)
                };
                _quadXY.uv = new[]
                {
                    new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1)
                };
                _quadXY.colors = new[] { Color.white, Color.white, Color.white, Color.white };
                _quadXY.triangles = new[] { 0, 1, 2, 0, 2, 3 };
                _quadXY.RecalculateNormals();
                _quadXY.RecalculateBounds();
                return _quadXY;
            }
        }

        public static Mesh Disc(int segments = 24)
        {
            if (_disc != null) return _disc;
            var mb = new MeshBuilder();
            for (int i = 0; i < segments; i++)
            {
                float a0 = i / (float)segments * Mathf.PI * 2f;
                float a1 = (i + 1) / (float)segments * Mathf.PI * 2f;
                var p0 = new Vector3(Mathf.Cos(a0) * 0.5f, 0, Mathf.Sin(a0) * 0.5f);
                var p1 = new Vector3(Mathf.Cos(a1) * 0.5f, 0, Mathf.Sin(a1) * 0.5f);
                mb.AddTriangle(Vector3.zero, p0, p1, Color.white);
            }
            _disc = mb.Build("Mesh_Disc");
            return _disc;
        }

        public static Texture2D SkyGradient(Color top, Color bottom)
        {
            const int h = 128;
            if (_skyTex == null || _skyTex.height != h)
                _skyTex = new Texture2D(2, h, TextureFormat.RGBA32, false)
                {
                    wrapMode = TextureWrapMode.Clamp,
                    filterMode = FilterMode.Bilinear,
                    name = "TEX_SkyGradient"
                };
            var px = new Color[h * 2];
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)(h - 1);
                Color c = Color.Lerp(bottom, top, t);
                c.a = 1f;
                px[y * 2] = c;
                px[y * 2 + 1] = c;
            }
            _skyTex.SetPixels(px);
            _skyTex.Apply(false, false);
            return _skyTex;
        }

        public static GameObject AddShadow(Transform parent, float radius, float alpha = 1f, float y = 0.012f)
        {
            var go = new GameObject("Shadow");
            go.transform.SetParent(parent, false);
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = new Vector3(radius * 2f, 1f, radius * 2f);
            go.transform.localPosition = new Vector3(0, y, 0);
            go.AddComponent<MeshFilter>().sharedMesh = Quad;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Shadow;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            var c = Color.white;
            c.a = alpha;
            var mpb = new MaterialPropertyBlock();
            mpb.SetColor("_BaseColor", c);
            mr.SetPropertyBlock(mpb);
            return go;
        }

        /// <summary>Creates a static mesh object that shares the one world material.</summary>
        public static GameObject MeshObject(string name, Mesh mesh, Transform parent, bool castShadow = false)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            if (parent != null) go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = World;
            mr.shadowCastingMode = castShadow
                ? UnityEngine.Rendering.ShadowCastingMode.On
                : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            mr.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            return go;
        }
    }
}
