using System.Collections.Generic;
using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Debug-only viewer that lays every registered piece out in a grid so the art can be
    /// reviewed in one screenshot. Enabled with -gallery &lt;islandId&gt;.
    /// </summary>
    public static class DebugGallery
    {
        public static bool TryShow(string islandId)
        {
            if (LevelRepository.Instance == null) return false;

            ScreenFlow.ClearScreen();
            ScreenFlow.DestroyIsland();
            var theme = Themes.ById(string.IsNullOrEmpty(islandId) ? "cozy" : islandId);

            var ids = new List<string>();
            foreach (var level in LevelRepository.Instance.Levels)
            {
                if (level.IslandId != theme.Id) continue;
                foreach (var piece in level.Pieces)
                    if (!ids.Contains(piece)) ids.Add(piece);
            }
            if (ids.Count == 0) return false;

            GameBootstrap game = GameBootstrap.I;
            game.SetBoardActive(false);
            game.RefreshSky(theme);

            var root = new GameObject("Gallery");
            root.transform.SetParent(game.WorldRoot, false);

            const int columns = 6;
            const float spacing = 3.2f;
            int rows = Mathf.CeilToInt(ids.Count / (float)columns);

            for (int i = 0; i < ids.Count; i++)
            {
                int col = i % columns;
                int row = i / columns;
                float x = (col - (columns - 1) * 0.5f) * spacing;
                float z = (row - (rows - 1) * 0.5f) * spacing;

                var go = Pieces.Spawn(ids[i], theme, root.transform, new Vector3(x, 0f, z));
                go.name = ids[i];
                go.transform.localRotation = Quaternion.identity;

                var label = new GameObject("Label");
                label.transform.SetParent(go.transform, false);
                label.transform.localPosition = new Vector3(0f, 0.05f, 1.15f);
                var text = label.AddComponent<TMPro.TextMeshPro>();
                text.text = ids[i].Replace("_", " ");
                text.font = UIFonts.Body;
                text.fontSize = 20f;
                text.color = Palette.Ink;
                text.alignment = TMPro.TextAlignmentOptions.Center;
                text.rectTransform.sizeDelta = new Vector2(80f, 30f);
                text.ForceMeshUpdate();
                float height = Mathf.Max(0.1f, text.GetPreferredValues().y);
                label.transform.localScale = Vector3.one * (0.42f / height);
            }

            float halfWidth = (columns - 1) * spacing * 0.5f + 2f;
            float halfHeight = (rows - 1) * spacing * 0.5f + 2.2f;
            float aspect = game.Cam.aspect > 0.01f ? game.Cam.aspect : 16f / 9f;
            float size = Mathf.Max(halfHeight, halfWidth / aspect) + 0.6f;
            game.SetFraming(new Vector3(0f, 0f, 0f), size);

            return true;
        }
    }
}
