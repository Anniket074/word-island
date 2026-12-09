using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WordIsland
{
    public static class MapScreen
    {
        static string _selectedIslandId;
        static GameObject _gridRoot;
        static GameObject _cardRow;
        static GameObject _root;

        public static void Show()
        {
            _root = ScreenFlow.NewScreen("Screen_Map");
            AdService.Instance.SetBanner(true);

            var frontier = LevelRepository.Instance.ById(Progression.FrontierLevel());
            _selectedIslandId = frontier != null ? frontier.IslandId : "cozy";
            if (!Progression.IslandUnlocked(Themes.ById(_selectedIslandId))) _selectedIslandId = "cozy";

            BuildTopBar();
            BuildIslandCards();
            BuildGrid();
        }

        static void BuildTopBar()
        {
            var back = UIFactory.IconButton(_root.transform, IconId.Back, new Vector2(56, 56),
                () => { AudioService.Instance.PlaySfx(Sfx.Button); ScreenFlow.ShowTitle(); });
            UIFactory.Anchor(back.Root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20, -20), new Vector2(56, 56));

            var coins = UIFactory.Card(_root.transform, "Coins", Palette.UiCream, 14);
            UIFactory.Anchor(coins, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(90, -20), new Vector2(150, 56));
            var coinIcon = UIFactory.IconTag(coins, IconId.Coin, 28, Palette.Accent);
            UIFactory.Anchor(coinIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(30, 0), new Vector2(28, 28));
            var coinLabel = UIFactory.Text(coins, SaveService.Instance.Coins.ToString(), 22, Palette.Ink, true,
                TextAlignmentOptions.Left);
            UIFactory.Stretch(coinLabel.rectTransform, 54, 0, 8, 0);

            var stars = UIFactory.Card(_root.transform, "Stars", Palette.UiCream, 14);
            UIFactory.Anchor(stars, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20, -20), new Vector2(180, 56));
            var starIcon = UIFactory.IconTag(stars, IconId.Star, 28, Palette.Accent);
            UIFactory.Anchor(starIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(30, 0), new Vector2(28, 28));
            var starLabel = UIFactory.Text(stars, Progression.Stars + " / " + Progression.TotalStars, 20, Palette.Ink, true,
                TextAlignmentOptions.Left);
            UIFactory.Stretch(starLabel.rectTransform, 54, 0, 8, 0);

            var daily = UIFactory.IconButton(_root.transform, IconId.Calendar, new Vector2(56, 56), DailyScreen.Show);
            UIFactory.Anchor(daily.Root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-212, -20), new Vector2(56, 56));

            var cards = UIFactory.IconButton(_root.transform, IconId.Postcard, new Vector2(56, 56), CollectionScreen.Show);
            UIFactory.Anchor(cards.Root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-276, -20), new Vector2(56, 56));

            var settings = UIFactory.IconButton(_root.transform, IconId.Gear, new Vector2(56, 56), SettingsScreen.Show);
            UIFactory.Anchor(settings.Root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-340, -20), new Vector2(56, 56));

            var gifts = UIFactory.IconButton(_root.transform, IconId.Gift, new Vector2(56, 56), LoginScreen.Show);
            UIFactory.Anchor(gifts.Root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-404, -20), new Vector2(56, 56));
            if (LoginService.CanClaimToday) UIFactory.AddBadge(gifts.Root, Palette.Error);
        }

        static void BuildIslandCards()
        {
            _cardRow = new GameObject("IslandCards");
            var row = UIFactory.Stretch(UIFactory.Node(_root.transform, "IslandCards"));
            _cardRow = row.gameObject;

            var themes = Themes.All;
            float cardW = 208f;
            float gap = 12f;
            float totalW = themes.Length * cardW + (themes.Length - 1) * gap;
            float startX = -totalW * 0.5f + cardW * 0.5f;

            for (int i = 0; i < themes.Length; i++)
            {
                var theme = themes[i];
                bool unlocked = Progression.IslandUnlocked(theme);
                bool selected = theme.Id == _selectedIslandId;

                Color fill = !unlocked ? Palette.Hex("D8CFC0") : selected ? Palette.UiCream : Palette.Hex("F3E9D8");
                var card = UIFactory.Card(row, "Island_" + theme.Id, fill, 16, selected ? Palette.Accent : Palette.Ink);
                UIFactory.Anchor(card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(startX + i * (cardW + gap), -104), new Vector2(cardW, 116));

                var name = UIFactory.Text(card, theme.DisplayName, 24, unlocked ? Palette.Ink : Palette.Hex("9C9384"), true);
                UIFactory.Anchor(name.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -14), new Vector2(cardW - 20, 34));

                if (unlocked)
                {
                    int stars = Progression.StarsIn(theme.Id);
                    int max = Progression.MaxStarsIn(theme.Id);
                    var starIcon = UIFactory.IconTag(card, IconId.Star, 20, Palette.Accent);
                    UIFactory.Anchor(starIcon.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-46, 22), new Vector2(20, 20));
                    var starText = UIFactory.Text(card, stars + " / " + max, 20, Palette.WoodDark, true, TextAlignmentOptions.Left);
                    UIFactory.Anchor(starText.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(-30, 20), new Vector2(100, 24));
                }
                else
                {
                    var lockIcon = UIFactory.IconTag(card, IconId.Lock, 22, Palette.Hex("9C9384"));
                    UIFactory.Anchor(lockIcon.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-52, 22), new Vector2(22, 22));
                    var req = UIFactory.Text(card, theme.UnlockStars + " stars", 18, Palette.Hex("9C9384"), false, TextAlignmentOptions.Left);
                    UIFactory.Anchor(req.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(-34, 20), new Vector2(90, 22));
                }

                var themeRef = theme;
                var btn = card.gameObject.AddComponent<Button>();
                btn.transition = Selectable.Transition.None;
                var hitbox = UIFactory.Image(card, "Hit", null, new Color(0, 0, 0, 0), true);
                UIFactory.Stretch(hitbox.rectTransform);
                btn.targetGraphic = hitbox;
                btn.interactable = unlocked;
                btn.onClick.AddListener(() =>
                {
                    if (!Progression.IslandUnlocked(themeRef)) return;
                    _selectedIslandId = themeRef.Id;
                    AudioService.Instance.PlaySfx(Sfx.Button);
                    Show();
                });
            }
        }

        static void BuildGrid()
        {
            var theme = Themes.ById(_selectedIslandId);
            var levels = LevelRepository.Instance.ByIsland(_selectedIslandId);

            if (_gridRoot != null) Object.Destroy(_gridRoot);
            var grid = UIFactory.Stretch(UIFactory.Node(_root.transform, "LevelGrid"));
            _gridRoot = grid.gameObject;

            var title = UIFactory.Text(grid, theme.DisplayName + "  ·  " + levels.Count + " levels", 24, Palette.Ink, true);
            UIFactory.Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -244), new Vector2(600, 32));

            const float node = 72f;
            const float gap = 14f;
            const int columns = 5;
            int rows = Mathf.CeilToInt(levels.Count / (float)columns);
            float totalW = columns * node + (columns - 1) * gap;
            float startX = -totalW * 0.5f + node * 0.5f;
            float startY = -300f;

            for (int i = 0; i < levels.Count; i++)
            {
                var level = levels[i];
                int row = i / columns;
                int col = i % columns;

                bool unlocked = Progression.LevelUnlocked(level);
                bool completed = SaveService.Instance.IsLevelCompleted(level.Id);
                int stars = SaveService.Instance.StarsFor(level.Id);

                Color fill = !unlocked ? Palette.Hex("D8CFC0") : completed ? Palette.Success : Palette.UiCream;
                var cell = UIFactory.Card(grid, "Level_" + level.Id, fill, 14, Palette.Ink, true, 2.5f);
                UIFactory.Anchor(cell, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(startX + col * (node + gap), startY - row * (node + gap)), new Vector2(node, node));

                string label = unlocked ? level.Id.ToString() : string.Empty;
                var number = UIFactory.Text(cell, label, 30, unlocked ? Palette.Ink : Palette.Hex("9C9384"), true);
                UIFactory.Stretch(number.rectTransform, 0, 8, 0, 0);

                if (!unlocked)
                {
                    var lockIcon = UIFactory.IconTag(cell, IconId.Lock, 26, Palette.Hex("9C9384"));
                    UIFactory.Anchor(lockIcon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(26, 26));
                }
                else if (completed)
                {
                    for (int s = 0; s < 3; s++)
                    {
                        var star = UIFactory.IconTag(cell, IconId.Star, 12, s < stars ? Palette.Accent : new Color(1f, 1f, 1f, 0.35f));
                        UIFactory.Anchor(star.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                            new Vector2(-16 + s * 16, 8), new Vector2(13, 13));
                    }
                }

                if (unlocked)
                {
                    var btn = cell.gameObject.AddComponent<Button>();
                    btn.transition = Selectable.Transition.None;
                    var hitbox = UIFactory.Image(cell, "Hit", null, new Color(0, 0, 0, 0), true);
                    UIFactory.Stretch(hitbox.rectTransform);
                    btn.targetGraphic = hitbox;
                    int id = level.Id;
                    btn.onClick.AddListener(() =>
                    {
                        AudioService.Instance.PlaySfx(Sfx.Button);
                        ScreenFlow.ShowLevel(id);
                    });
                }
            }

            if (rows > 4)
            {
                var note = UIFactory.Text(grid, "Use the island cards to jump between islands.", 16, Palette.WoodDark);
                UIFactory.Anchor(note.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 14), new Vector2(600, 22));
            }
        }
    }
}
