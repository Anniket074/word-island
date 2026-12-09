using System.Collections;
using UnityEngine;

namespace WordIsland
{
    /// <summary>Small pooled-free VFX: dust rings, sparkles and confetti, all mesh-based.</summary>
    public static class Fx
    {
        static Material _dustMaterial;

        static Material DustMaterial
        {
            get
            {
                if (_dustMaterial == null)
                {
                    _dustMaterial = new Material(ArtLibrary.TransparentShader);
                    _dustMaterial.SetTexture("_MainTex", ArtLibrary.ShadowTexture);
                }
                return _dustMaterial;
            }
        }

        public static void Dust(Vector3 localPosition, IslandTheme theme)
        {
            if (Settings.ReducedMotion || GameBootstrap.I == null) return;

            var go = new GameObject("Dust");
            go.transform.SetParent(GameBootstrap.I.WorldRoot, false);
            go.transform.localPosition = localPosition + Vector3.up * 0.06f;
            go.AddComponent<MeshFilter>().sharedMesh = ArtLibrary.Disc(20);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = DustMaterial;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;

            var mpb = new MaterialPropertyBlock();
            Color color = Palette.Lighten(theme.Sand, 0.2f);
            mpb.SetColor("_BaseColor", new Color(color.r, color.g, color.b, 0.85f));
            mr.SetPropertyBlock(mpb);

            Tw.Run(DustRoutine(go.transform, mr, mpb));
        }

        static IEnumerator DustRoutine(Transform t, MeshRenderer mr, MaterialPropertyBlock mpb)
        {
            float time = 0f;
            const float duration = 0.45f;
            while (time < duration && t != null)
            {
                time += Time.unscaledDeltaTime;
                float k = time / duration;
                t.localScale = Vector3.one * Mathf.Lerp(0.6f, 2.6f, Tw.Apply(Ease.OutCubic, k));
                mpb.SetColor("_BaseColor", new Color(1f, 0.98f, 0.93f, 0.85f * (1f - k)));
                if (mr != null) mr.SetPropertyBlock(mpb);
                yield return null;
            }
            if (t != null) Object.Destroy(t.gameObject);
        }

        public static void Confetti(Transform parent)
        {
            if (Settings.ReducedMotion || parent == null) return;

            Color[] colors =
            {
                Palette.Roof, Palette.Accent, Palette.Cyan, Palette.Success, Palette.Hex("F27FA5"), Palette.UiCream
            };

            for (int i = 0; i < 26; i++)
            {
                var go = new GameObject("Confetti");
                go.transform.SetParent(parent, false);
                go.transform.localPosition = new Vector3(Random.Range(-2f, 2f), 2.6f, Random.Range(-2f, 2f));
                go.transform.localScale = Vector3.one * Random.Range(0.07f, 0.13f);

                var mb = new MeshBuilder();
                mb.AddBox(Vector3.zero, new Vector3(1f, 1f, 0.18f), colors[Random.Range(0, colors.Length)],
                    Quaternion.identity);
                go.AddComponent<MeshFilter>().sharedMesh = mb.Build("MESH_Confetti");
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = ArtLibrary.World;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                var bit = go.AddComponent<ConfettiBit>();
                bit.Velocity = new Vector3(Random.Range(-1.6f, 1.6f), Random.Range(1.2f, 3.2f), Random.Range(-1.6f, 1.6f));
                bit.Spin = new Vector3(Random.Range(-360f, 360f), Random.Range(-360f, 360f), Random.Range(-360f, 360f));
                bit.Life = Random.Range(1.2f, 1.9f);
            }
        }

        public static void Sparkle(Vector3 localPosition, Color color)
        {
            if (Settings.ReducedMotion || GameBootstrap.I == null) return;

            var go = new GameObject("Sparkle");
            go.transform.SetParent(GameBootstrap.I.WorldRoot, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = Vector3.one * 0.4f;
            go.AddComponent<MeshFilter>().sharedMesh = ArtLibrary.Disc(12);
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = DustMaterial;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var mpb = new MaterialPropertyBlock();
            mpb.SetColor("_BaseColor", new Color(color.r, color.g, color.b, 1f));
            mr.SetPropertyBlock(mpb);

            Tw.Run(SparkleRoutine(go.transform, mr, mpb));
        }

        static IEnumerator SparkleRoutine(Transform t, MeshRenderer mr, MaterialPropertyBlock mpb)
        {
            float time = 0f;
            const float duration = 0.35f;
            while (time < duration && t != null)
            {
                time += Time.unscaledDeltaTime;
                float k = time / duration;
                t.localScale = Vector3.one * Mathf.Lerp(0.3f, 1.1f, k);
                mpb.SetColor("_BaseColor", new Color(1f, 1f, 1f, 1f - k));
                if (mr != null) mr.SetPropertyBlock(mpb);
                yield return null;
            }
            if (t != null) Object.Destroy(t.gameObject);
        }
    }

    public class ConfettiBit : MonoBehaviour
    {
        public Vector3 Velocity;
        public Vector3 Spin;
        public float Life = 1.5f;
        float _age;

        void Update()
        {
            _age += Time.deltaTime;
            Velocity += Vector3.down * (Time.deltaTime * 3.2f);
            transform.localPosition += Velocity * Time.deltaTime;
            transform.localRotation = Quaternion.Euler(Spin * Time.deltaTime) * transform.localRotation;
            if (_age >= Life) Destroy(gameObject);
        }
    }
}
