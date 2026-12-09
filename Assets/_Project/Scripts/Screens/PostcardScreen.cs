using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WordIsland
{
    /// <summary>What a collection card should show when it is opened in 3D.</summary>
    public class PostcardView
    {
        public string Id;
        public string ThemeId;
        public string Title;
        public string FeaturedPiece;
    }

    /// <summary>
    /// The 3D postcard viewer from GDD 5.6: a completed island shown as a rotating
    /// diorama inside a postcard frame, draggable with mouse or touch.
    /// </summary>
    public static class PostcardScreen
    {
        static GameObject _spin;

        /// <summary>Debug/capture entry: open an island postcard by theme id.</summary>
        public static void Show(string islandId)
        {
            var theme = Themes.ById(islandId);
            if (theme == null) return;
            Show(new PostcardView { ThemeId = theme.Id, Title = theme.DisplayName });
        }

        public static void Show(PostcardView view)
        {
            if (view == null) return;
            var theme = Themes.ById(view.ThemeId);
            if (theme == null) return;

            var game = ScreenFlow.Game;
            ScreenFlow.ClearScreen();
            ScreenFlow.DestroyIsland();
            Dismiss();

            game.SetBoardActive(false);
            game.RefreshSky(theme);

            var spin = new GameObject("PostcardSpin").transform;
            spin.SetParent(game.WorldRoot, false);
            _spin = spin.gameObject;

            var island = IslandBuilder.Create(theme, spin);
            DressIsland(theme, island.transform, view.FeaturedPiece);

            var spinner = spin.gameObject.AddComponent<IslandSpinner>();
            spinner.Target = spin;

            game.SetFraming(new Vector3(0f, -0.15f, 0f), 6.5f);
            AudioService.Instance.PlayMusic(theme);

            var root = ScreenFlow.NewScreen("Screen_Postcard");

            // Frame first so it sits behind the buttons but still receives drags.
            var catcher = UIFactory.Solid(root.transform, "DragCatcher", new Color(0f, 0f, 0f, 0f), true);
            UIFactory.Stretch(catcher.rectTransform);
            var drag = catcher.gameObject.AddComponent<DragForwarder>();
            drag.Target = spinner;

            BuildFrame(root.transform, theme);

            var title = UIFactory.Card(root.transform, "Title", Palette.UiCream, 14);
            UIFactory.Anchor(title, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -28), new Vector2(440, 54));
            var label = UIFactory.Text(title, view.Title + " postcard", 22, Palette.Ink, true);
            UIFactory.Stretch(label.rectTransform, 12, 0, 12, 0);

            var hintCard = UIFactory.Card(root.transform, "Hint", Palette.UiCream, 12, Palette.Ink, false);
            UIFactory.Anchor(hintCard, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 108), new Vector2(300, 34));
            var hint = UIFactory.Text(hintCard, "Drag to turn the island", 17, Palette.WoodDark);
            UIFactory.Stretch(hint.rectTransform, 8, 0, 8, 0);

            var close = UIFactory.Button(root.transform, "Collection", Palette.Success, new Vector2(260, 62),
                () =>
                {
                    AudioService.Instance.PlaySfx(Sfx.Button);
                    Dismiss();
                    ScreenFlow.ShowMap();
                    CollectionScreen.Show();
                }, IconId.Back, 24);
            UIFactory.Anchor(close.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 34), new Vector2(260, 62));
        }

        /// <summary>Removes the postcard diorama so it cannot leak into the next screen.</summary>
        public static void Dismiss()
        {
            if (_spin != null) Object.Destroy(_spin);
            _spin = null;
        }

        /// <summary>Photo-frame border drawn as four cream strips.</summary>
        static void BuildFrame(Transform parent, IslandTheme theme)
        {
            const float thickness = 26f;
            var top = UIFactory.Solid(parent, "FrameTop", Palette.UiCream);
            UIFactory.Anchor(top.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -thickness * 0.5f), new Vector2(4000, thickness));
            var bottom = UIFactory.Solid(parent, "FrameBottom", Palette.UiCream);
            UIFactory.Anchor(bottom.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, thickness * 0.5f), new Vector2(4000, thickness));
            var left = UIFactory.Solid(parent, "FrameLeft", Palette.UiCream);
            UIFactory.Anchor(left.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(thickness * 0.5f, 0), new Vector2(thickness, 4000));
            var right = UIFactory.Solid(parent, "FrameRight", Palette.UiCream);
            UIFactory.Anchor(right.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-thickness * 0.5f, 0), new Vector2(thickness, 4000));

            var edge = theme.Grass;
            edge.a = 0.9f;
            var innerTop = UIFactory.Solid(parent, "FrameEdgeTop", edge);
            UIFactory.Anchor(innerTop.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -thickness - 2f), new Vector2(4000, 4f));
            var innerBottom = UIFactory.Solid(parent, "FrameEdgeBottom", edge);
            UIFactory.Anchor(innerBottom.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, thickness + 2f), new Vector2(4000, 4f));
        }

        static void DressIsland(IslandTheme theme, Transform parent, string featured)
        {
            if (!string.IsNullOrEmpty(featured) && Pieces.Has(featured))
            {
                var hero = Pieces.Spawn(featured, theme, parent, IslandBuilder.Anchors[7]);
                hero.transform.localScale = Vector3.one * 1.5f;

                var dressing = DressingFor(theme.Id);
                var left = Pieces.Spawn(dressing[0], theme, parent, IslandBuilder.Anchors[3]);
                left.transform.localScale = Vector3.one * 1.1f;
                var right = Pieces.Spawn(dressing[1], theme, parent, IslandBuilder.Anchors[5]);
                right.transform.localScale = Vector3.one * 1.1f;
                return;
            }

            var levels = LevelRepository.Instance.ByIsland(theme.Id);
            var ids = new List<string>();

            for (int i = levels.Count - 1; i >= 0 && ids.Count < 6; i -= 3)
            {
                var pieces = levels[i].Pieces;
                if (pieces.Length == 0) continue;
                string id = pieces[pieces.Length - 1];
                if (!ids.Contains(id)) ids.Add(id);
            }

            var anchors = IslandBuilder.Anchors;
            for (int i = 0; i < ids.Count; i++)
            {
                Vector3 anchor = anchors[(i + 1) % anchors.Length];
                anchor = new Vector3(anchor.x * 0.9f, 0.16f, anchor.z * 0.9f);
                var go = Pieces.Spawn(ids[i], theme, parent, anchor);
                go.transform.localRotation = Quaternion.Euler(0f, i * 37f, 0f);
                go.transform.localScale = Vector3.one * 1.25f;
            }
        }

        static string[] DressingFor(string themeId)
        {
            switch (themeId)
            {
                case "dino": return new[] { "FOL_Tree_Palm", "FOL_Fern" };
                case "space": return new[] { "ROC_Rock_B", "PRP_Crate" };
                case "candy": return new[] { "PRP_Lollipop", "FOL_Flower_A" };
                case "pirate": return new[] { "FOL_Tree_Palm", "PRP_Barrel" };
                default: return new[] { "FOL_Tree_Round", "FOL_Bush_A" };
            }
        }
    }

    /// <summary>Turntable rotation with drag momentum and a slow idle spin.</summary>
    public class IslandSpinner : MonoBehaviour
    {
        public Transform Target;
        public float DragSensitivity = 0.4f;
        public float IdleSpeed = 9f;
        public float Response = 3.5f;

        float _yaw;
        float _momentum;
        bool _dragging;

        public void AddDrag(float deltaX)
        {
            _yaw -= deltaX * DragSensitivity;
            _momentum = -deltaX * DragSensitivity * 10f;
        }

        public void SetDragging(bool dragging) => _dragging = dragging;

        void Update()
        {
            if (Target == null) return;

            if (!_dragging)
            {
                _momentum = Mathf.Lerp(_momentum, IdleSpeed, Time.unscaledDeltaTime * Response);
                _yaw += _momentum * Time.unscaledDeltaTime;
            }

            if (Settings.ReducedMotion && !_dragging) _momentum = 0f;
            Target.localRotation = Quaternion.Euler(0f, _yaw, 0f);
        }
    }

    /// <summary>Full-screen invisible surface that forwards drags to the spinner.</summary>
    public class DragForwarder : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public IslandSpinner Target;

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (Target != null) Target.SetDragging(true);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (Target != null) Target.AddDrag(eventData.delta.x);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (Target != null) Target.SetDragging(false);
        }
    }
}
