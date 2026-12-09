using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Postcard collection: 5 island cards, 20 landmarks (every fifth level) and 10 daily cards,
    /// matching the 35 collectibles in GDD 7.4.
    /// </summary>
    public static class CollectionScreen
    {
        class Postcard
        {
            public string Id;
            public string Title;
            public bool Unlocked;
            public Color Tint;
            public string ThemeId;
            public string FeaturedPiece;
        }

        public static void Show()
        {
            var game = ScreenFlow.Game;
            var overlay = UIFactory.Solid(game.ScreenRoot, "CollectionOverlay", new Color(0.09f, 0.08f, 0.07f, 0.55f), true);
            UIFactory.Stretch(overlay.rectTransform);
            overlay.transform.SetAsLastSibling();

            var card = UIFactory.Card(overlay.transform, "CollectionCard", Palette.UiCream, 22);
            UIFactory.Anchor(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(980, 700));

            var cards = BuildList();
            int unlocked = 0;
            for (int i = 0; i < cards.Count; i++) if (cards[i].Unlocked) unlocked++;

            var title = UIFactory.Text(card, "Postcards", 38, Palette.Ink, true);
            UIFactory.Anchor(title.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(34, -34), new Vector2(300, 44));

            var progress = UIFactory.Text(card, unlocked + " / " + cards.Count + " collected", 22, Palette.WoodDark, false,
                TextAlignmentOptions.Right);
            UIFactory.Anchor(progress.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-34, -36), new Vector2(300, 30));

            var tip = UIFactory.Text(card, "Tap a postcard to view it in 3D.", 16, Palette.WoodDark);
            UIFactory.Anchor(tip.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -70), new Vector2(460, 24));

            const float cell = 92f;
            const float gap = 10f;
            const int columns = 7;
            float totalW = columns * cell + (columns - 1) * gap;
            float startX = -totalW * 0.5f + cell * 0.5f;

            for (int i = 0; i < cards.Count; i++)
            {
                var postcard = cards[i];
                int row = i / columns;
                int col = i % columns;

                var cellRoot = UIFactory.Card(card, "Card_" + postcard.Id,
                    postcard.Unlocked ? postcard.Tint : Palette.Hex("D8CFC0"), 12,
                    Palette.Ink, true, 2f);
                UIFactory.Anchor(cellRoot, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(startX + col * (cell + gap), -100 - row * (cell + gap)), new Vector2(cell, cell));

                if (postcard.Unlocked)
                {
                    var icon = UIFactory.IconTag(cellRoot, IconId.Postcard, 40, Palette.Ink);
                    UIFactory.Anchor(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(40, 40));
                    var label = UIFactory.Text(cellRoot, postcard.Title, 13, Palette.Ink, true);
                    UIFactory.Anchor(label.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 10), new Vector2(cell - 8, 20));

                    var button = cellRoot.gameObject.AddComponent<UnityEngine.UI.Button>();
                    button.transition = UnityEngine.UI.Selectable.Transition.None;
                    var hit = UIFactory.Image(cellRoot, "Hit", null, new Color(0, 0, 0, 0), true);
                    UIFactory.Stretch(hit.rectTransform);
                    button.targetGraphic = hit;
                    var view = new PostcardView
                    {
                        Id = postcard.Id,
                        ThemeId = postcard.ThemeId,
                        Title = postcard.Title,
                        FeaturedPiece = postcard.FeaturedPiece
                    };
                    button.onClick.AddListener(() =>
                    {
                        AudioService.Instance.PlaySfx(Sfx.Button);
                        UnityEngine.Object.Destroy(overlay.gameObject);
                        PostcardScreen.Show(view);
                    });
                }
                else
                {
                    var lockIcon = UIFactory.IconTag(cellRoot, IconId.Lock, 30, Palette.Hex("9C9384"));
                    UIFactory.Anchor(lockIcon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(30, 30));
                }
            }

            var close = UIFactory.Button(card, "Close", Palette.Success, new Vector2(240, 58),
                () => UnityEngine.Object.Destroy(overlay.gameObject), IconId.Back, 22);
            UIFactory.Anchor(close.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 24), new Vector2(240, 58));
        }

        static List<Postcard> BuildList()
        {
            var save = SaveService.Instance;
            var list = new List<Postcard>();

            foreach (var theme in Themes.All)
            {
                list.Add(new Postcard
                {
                    Id = "island_" + theme.Id,
                    Title = theme.DisplayName,
                    Unlocked = save.HasPostcard("island_" + theme.Id),
                    Tint = theme.Grass,
                    ThemeId = theme.Id
                });
            }

            var landmarks = new (int level, string title)[]
            {
                (5, "Cottage Row"), (10, "Cove Beach"), (15, "Pearl"), (20, "Lighthouse"), (25, "Tiger Rock"),
                (30, "Fern Gully"), (35, "Cave"), (40, "Dino Skeleton"), (45, "Planet Ring"), (50, "Saturn"),
                (55, "Telescope"), (60, "Observatory"), (65, "Cookie Shop"), (70, "Candy Cane"), (75, "Ice Cream"),
                (80, "Candy Castle"), (85, "Sea Cave"), (90, "Kraken"), (95, "Harbor"), (100, "Pirate Ship")
            };

            foreach (var (level, title) in landmarks)
            {
                var definition = LevelRepository.Instance.ById(level);
                string themeId = definition != null ? definition.IslandId : "cozy";
                string featured = definition != null && definition.Pieces.Length > 0
                    ? definition.Pieces[definition.Pieces.Length - 1]
                    : null;

                list.Add(new Postcard
                {
                    Id = "landmark_" + level,
                    Title = title,
                    Unlocked = save.IsLevelCompleted(level),
                    Tint = Palette.Hex("F6EAD3"),
                    ThemeId = themeId,
                    FeaturedPiece = featured
                });
            }

            for (int i = 1; i <= 10; i++)
            {
                list.Add(new Postcard
                {
                    Id = "daily_" + i,
                    Title = "Daily " + i,
                    Unlocked = save.HasPostcard("daily_" + i),
                    Tint = Palette.Hex("F7D9C4"),
                    ThemeId = Themes.All[(i - 1) % Themes.All.Length].Id
                });
            }

            return list;
        }
    }
}
