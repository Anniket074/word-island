using System.Linq;
using UnityEngine;

namespace WordIsland
{
    /// <summary>Island and level unlock rules, in one place.</summary>
    public static class Progression
    {
        public const int TotalStars = 300;

        public static int Stars => SaveService.Instance != null ? SaveService.Instance.Stars : 0;

        public static bool IslandUnlocked(IslandTheme theme)
        {
            if (theme == null) return false;
            return Stars >= theme.UnlockStars;
        }

        public static LevelDefinition FirstLevelOf(string islandId)
        {
            var levels = LevelRepository.Instance.ByIsland(islandId);
            return levels.Count > 0 ? levels[0] : null;
        }

        public static int StarsIn(string islandId)
        {
            int total = 0;
            foreach (var level in LevelRepository.Instance.ByIsland(islandId))
                total += SaveService.Instance.StarsFor(level.Id);
            return total;
        }

        public static int MaxStarsIn(string islandId) => LevelRepository.Instance.ByIsland(islandId).Count * 3;

        public static bool LevelUnlocked(LevelDefinition level)
        {
            if (level == null) return false;
            var theme = Themes.ById(level.IslandId);
            if (!IslandUnlocked(theme)) return false;

            var save = SaveService.Instance;
            if (save.IsLevelCompleted(level.Id)) return true;

            var first = FirstLevelOf(level.IslandId);
            if (first != null && first.Id == level.Id) return true;

            return save.IsLevelCompleted(level.Id - 1);
        }

        /// <summary>Highest playable level so the map can focus on the player's frontier.</summary>
        public static int FrontierLevel()
        {
            var repo = LevelRepository.Instance;
            int frontier = 1;
            foreach (var level in repo.Levels)
            {
                if (LevelUnlocked(level)) frontier = Mathf.Max(frontier, level.Id);
            }
            return frontier;
        }

        public static IslandTheme IslandForLevel(int levelId)
        {
            var level = LevelRepository.Instance.ById(levelId);
            return level != null ? Themes.ById(level.IslandId) : Themes.Cozy;
        }
    }

    /// <summary>Owns which screen is visible. One scene, one camera, no additive loads.</summary>
    public static class ScreenFlow
    {
        static GameBootstrap _game;
        static GameObject _current;
        static GameObject _island;

        public static GameBootstrap Game => _game;
        public static GameObject CurrentScreen => _current;

        public static void Boot(GameBootstrap game)
        {
            _game = game;

            // CrazyGames wants a game to land directly in gameplay. Start the
            // player's frontier level immediately; the title and map stay
            // reachable from the pause menu / map button.
            int frontier = Progression.FrontierLevel();
            ShowLevel(frontier > 0 ? frontier : 1);
        }

        public static GameObject NewScreen(string name)
        {
            ClearScreen();
            var rt = UIFactory.Stretch(UIFactory.Node(_game.ScreenRoot, name));
            _current = rt.gameObject;
            return _current;
        }

        public static void ClearScreen()
        {
            if (_current != null) Object.Destroy(_current);
            _current = null;
        }

        public static GameObject EnsureIsland(IslandTheme theme)
        {
            if (_island != null) return _island;
            _island = IslandBuilder.Create(theme, _game.WorldRoot);
            _game.RefreshSky(theme);
            return _island;
        }

        public static void DestroyIsland()
        {
            if (_island != null) Object.Destroy(_island);
            _island = null;
        }

        public static void ShowTitle()
        {
            LevelController.Stop();
            PostcardScreen.Dismiss();
            DestroyIsland();
            _game.SetBoardActive(false);
            CrazyGamesSdk.GameplayStop();
            _game.SetFraming(new Vector3(0f, 0.5f, 0f), 6.4f);
            var theme = Themes.Cozy;
            var island = EnsureIsland(theme);

            // A few pieces so the title island reads as a place, not a stage.
            Pieces.Spawn("BLD_Cottage_A", theme, island.transform, IslandBuilder.Anchors[0]);
            Pieces.Spawn("FOL_Tree_Round", theme, island.transform, IslandBuilder.Anchors[2]);
            Pieces.Spawn("FOL_Tree_Pine", theme, island.transform, IslandBuilder.Anchors[4]);
            Pieces.Spawn("BLD_Lighthouse", theme, island.transform, IslandBuilder.Anchors[5]);
            Pieces.Spawn("FOL_Bush_A", theme, island.transform, IslandBuilder.Anchors[3]);

            _game.RefreshSky(theme);
            AudioService.Instance.PlayMusic(theme);
            TitleScreen.Show();
        }

        public static void ShowMap()
        {
            LevelController.Stop();
            PostcardScreen.Dismiss();
            DestroyIsland();
            _game.SetBoardActive(false);
            CrazyGamesSdk.GameplayStop();
            var theme = Progression.IslandForLevel(Mathf.Max(1, Progression.FrontierLevel()));
            _game.SetFraming(new Vector3(0f, 0.6f, 0f), 6.6f);
            EnsureIsland(theme);
            _game.RefreshSky(theme);
            AudioService.Instance.PlayMusic(theme);
            MapScreen.Show();
        }

        public static void ShowLevel(int levelId)
        {
            LevelController.Stop();
            PostcardScreen.Dismiss();
            ClearScreen();
            DestroyIsland();
            var level = LevelRepository.Instance.ById(levelId);
            if (level == null) { ShowMap(); return; }

            var theme = Themes.ById(level.IslandId);
            _game.SetFraming(new Vector3(0f, -2.05f, 0f), 6.0f);
            AudioService.Instance.PlayMusic(theme);
            AdService.Instance.SetBanner(false);
            LevelController.Begin(levelId);
        }

        public static void ShowNextLevel(int currentLevelId)
        {
            var next = LevelRepository.Instance.Next(currentLevelId);
            if (next != null && Progression.LevelUnlocked(next)) ShowLevel(next.Id);
            else ShowMap();
        }

        /// <summary>Re-renders the current menu after a cloud merge arrives.</summary>
        public static void RefreshCurrent()
        {
            if (LevelController.Current != null) return;
            if (_current != null && _current.name == "Screen_Map") ShowMap();
            else ShowTitle();
        }

        /// <summary>
        /// Store cover composition: a finished island with the logo card and no interactive UI.
        /// Framing adapts to portrait, square and landscape canvases.
        /// </summary>
        public static void ShowCover()
        {
            LevelController.Stop();
            PostcardScreen.Dismiss();
            DestroyIsland();
            _game.SetBoardActive(false);
            var theme = Themes.Cozy;
            _game.RefreshSky(theme);

            int targetWidth = AutoShot.ShotWidth > 0 ? AutoShot.ShotWidth : Screen.width;
            int targetHeight = AutoShot.ShotHeight > 0 ? AutoShot.ShotHeight : Screen.height;
            float aspect = Mathf.Max(0.2f, targetWidth / (float)Mathf.Max(1, targetHeight));
            float ortho = Mathf.Max(6.2f, 12.6f / (2f * aspect));
            float targetY = aspect < 1f ? 1.15f : 0.15f;
            _game.SetFraming(new Vector3(0f, targetY, 0f), ortho);

            var island = EnsureIsland(theme);
            Pieces.Spawn("BLD_Cottage_A", theme, island.transform, IslandBuilder.Anchors[0]);
            Pieces.Spawn("FOL_Tree_Round", theme, island.transform, IslandBuilder.Anchors[2]);
            Pieces.Spawn("BLD_Lighthouse", theme, island.transform, IslandBuilder.Anchors[5]);
            Pieces.Spawn("BLD_Market_Stall", theme, island.transform, IslandBuilder.Anchors[3]);
            Pieces.Spawn("FOL_Tree_Pine", theme, island.transform, IslandBuilder.Anchors[4]);
            Pieces.Spawn("BLD_Bakery", theme, island.transform, IslandBuilder.Anchors[1]);
            Pieces.Spawn("PRP_Barrel", theme, island.transform, IslandBuilder.Anchors[6]);

            var root = NewScreen("Screen_Cover");

            float logoWidth = Mathf.Min(900f, targetWidth * 0.82f);
            var logo = UIFactory.Card(root.transform, "Logo", Palette.UiCream, 30);
            UIFactory.Anchor(logo, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0, -Mathf.Max(40f, targetHeight * 0.07f)), new Vector2(logoWidth, logoWidth * 0.20f));

            var title = UIFactory.Text(logo, "WORD ISLAND", Mathf.Clamp(logoWidth * 0.105f, 40f, 96f), Palette.Ink, true);
            UIFactory.Stretch(title.rectTransform, 12, 10, 12, 10);
        }
    }
}
