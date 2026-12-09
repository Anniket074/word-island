using TMPro;
using UnityEngine;

namespace WordIsland
{
    /// <summary>Single source of truth for board dimensions so layout, camera and hit-tests agree.</summary>
    public static class BoardStyle
    {
        public const float SlotSize = 0.8f;
        public const float SlotGap = 0.12f;
        public const float RowHeight = 1.15f;
        public const float TrayGap = 0.45f;
        public const float TileDepth = 0.18f;
        public const float LiftHeight = 0.55f;
        /// <summary>12 bank letters maximum, plus the one Extra Letter assist.</summary>
        public const int MaxTrayTiles = 13;

        public static float RowWidth(int letters) => letters * SlotSize + (letters - 1) * SlotGap;
    }

    /// <summary>
    /// A chunky wooden letter tile rendered in 3D with baked text.
    /// Tiles are moved by the board, never by their own Update.
    /// </summary>
    public class LetterTileView : MonoBehaviour
    {
        public char Letter;
        public Vector3 Home;
        public int RowIndex = -1;
        public int SlotIndex = -1;
        public bool Selected;

        MeshRenderer _renderer;
        TextMeshPro _text;
        MaterialPropertyBlock _mpb;
        static Mesh _mesh;

        public static Mesh TileMesh
        {
            get
            {
                if (_mesh != null) return _mesh;
                var mb = new MeshBuilder();
                // Body
                mb.AddBox(Vector3.zero, new Vector3(BoardStyle.SlotSize, BoardStyle.SlotSize, BoardStyle.TileDepth),
                    Palette.Hex("F3E3C3"), Quaternion.identity);
                // Inset face plate, slightly forward (-Z faces the camera)
                mb.AddBox(new Vector3(0, 0, -BoardStyle.TileDepth * 0.5f - 0.004f),
                    new Vector3(BoardStyle.SlotSize * 0.84f, BoardStyle.SlotSize * 0.84f, 0.012f),
                    Palette.Hex("FFF6E4"), Quaternion.identity);
                // Bottom lip for weight
                mb.AddBox(new Vector3(0, -BoardStyle.SlotSize * 0.5f + 0.02f, 0),
                    new Vector3(BoardStyle.SlotSize * 0.98f, 0.06f, BoardStyle.TileDepth * 0.9f),
                    Palette.Hex("D9C49B"), Quaternion.identity);
                _mesh = mb.Build("MESH_LetterTile");
                return _mesh;
            }
        }

        public static LetterTileView Create(Transform parent, char letter)
        {
            var go = new GameObject("Tile_" + char.ToUpperInvariant(letter));
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = TileMesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = ArtLibrary.World;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;

            var tile = go.AddComponent<LetterTileView>();
            tile.Letter = letter;
            tile._renderer = mr;
            tile._mpb = new MaterialPropertyBlock();

            var textGo = new GameObject("Letter");
            textGo.transform.SetParent(go.transform, false);
            textGo.transform.localPosition = new Vector3(0, 0.01f, -BoardStyle.TileDepth * 0.5f - 0.02f);
            textGo.transform.localRotation = Quaternion.identity;
            textGo.transform.localScale = Vector3.one * 0.055f;

            var tmp = textGo.AddComponent<TextMeshPro>();
            tmp.font = UIFonts.Heading;
            tmp.text = char.ToUpperInvariant(letter).ToString();
            tmp.fontSize = 72f;
            tmp.color = Palette.Ink;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.rectTransform.sizeDelta = new Vector2(100f, 100f);
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.enableAutoSizing = false;
            tmp.ForceMeshUpdate();

            Vector2 preferred = tmp.GetPreferredValues();
            float targetHeight = BoardStyle.SlotSize * 0.95f;
            float scale = targetHeight / Mathf.Max(1f, preferred.y);
            textGo.transform.localScale = Vector3.one * scale;
            tile._text = tmp;

            return tile;
        }

        public void SetTint(Color color)
        {
            if (_renderer == null) return;
            if (_mpb == null) _mpb = new MaterialPropertyBlock();
            _renderer.GetPropertyBlock(_mpb);
            _mpb.SetColor("_BaseColor", color);
            _renderer.SetPropertyBlock(_mpb);

            if (_text != null)
            {
                float lum = color.r * 0.299f + color.g * 0.587f + color.b * 0.114f;
                _text.color = lum < 0.65f ? Palette.UiCream : Palette.Ink;
            }
        }

        public void ClearTint() => SetTint(Color.white);

        public void Place(Vector3 position, bool animate = true)
        {
            transform.localPosition = position;
            transform.localScale = Vector3.one;
        }

        public void SnapTo(Vector3 position, float duration = 0.12f)
        {
            if (!animateAllowed) { transform.localPosition = position; return; }
            Tw.MoveWorld(transform, transform.parent.TransformPoint(position), duration, Ease.OutCubic);
        }

        public bool animateAllowed = true;

        public void SetSelected(bool selected)
        {
            Selected = selected;
            transform.localScale = selected ? Vector3.one * 1.08f : Vector3.one;
        }

        public void SetRaycastVisible(bool visible)
        {
            var mr = GetComponent<MeshRenderer>();
            if (mr != null) mr.enabled = visible;
            if (_text != null) _text.enabled = visible;
        }
    }
}
