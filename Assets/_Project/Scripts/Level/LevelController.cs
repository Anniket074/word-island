using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WordIsland
{
    /// <summary>
    /// One level: diorama, board, HUD, assists, stars and the result hand-off.
    /// </summary>
    public class LevelController : MonoBehaviour
    {
        public static LevelController Current { get; private set; }

        GameBootstrap _game;
        LevelDefinition _level;
        IslandTheme _theme;
        BoardView _board;
        GameObject _island;
        GameObject _levelRoot;
        Transform _piecesRoot;
        GameObject _hud;

        readonly IslandPlacement _placement = new IslandPlacement();
        Vector3 _heroSpot;
        bool _hasHeroSpot;

        int _assists;
        int _bonusWords;
        int _piecesSpawned;
        float _startTime;
        bool _finished;
        bool _paused;
        bool _extraLetterUsed;

        TextMeshProUGUI _coinsLabel;
        TextMeshProUGUI _levelLabel;
        TextMeshProUGUI _wordCountLabel;
        GameObject _pauseOverlay;
        GameObject _toast;
        readonly List<GameObject> _spawnedPieces = new List<GameObject>();

        public static void Begin(int levelId)
        {
            var repo = LevelRepository.Instance;
            var level = repo != null ? repo.ById(levelId) : null;
            if (level == null)
            {
                Debug.LogError("[Level] Missing level " + levelId);
                return;
            }

            if (Current != null) Destroy(Current.gameObject);

            var go = new GameObject("LevelController");
            var controller = go.AddComponent<LevelController>();
            controller.Start_Internal(level);
        }

        /// <summary>Tears the level down completely. Safe to call when no level is running.</summary>
        public static void Stop()
        {
            if (Current == null) return;
            Destroy(Current.gameObject);
            Current = null;
        }

        void Start_Internal(LevelDefinition level)
        {
            Current = this;
            _game = GameBootstrap.I;
            _level = level;
            _theme = Themes.ById(level.IslandId);
            _assists = 0;
            _bonusWords = 0;
            _piecesSpawned = 0;
            _finished = false;
            _paused = false;
            _extraLetterUsed = false;
            _startTime = Time.time;
            _nextDemo = Time.time + 0.8f;

            _game.RefreshSky(_theme);

            // One root owns everything this level creates, so nothing leaks into the next level.
            _levelRoot = new GameObject("Level_" + _level.Id);
            _levelRoot.transform.SetParent(_game.WorldRoot, false);

            _island = IslandBuilder.Create(_theme, _levelRoot.transform);
            _piecesRoot = new GameObject("Pieces").transform;
            _piecesRoot.SetParent(_island.transform, false);

            ReserveHeroSpot();
            DressIsland();

            _board = BoardView.Create(_level, _game.BoardCam, _levelRoot.transform);
            _board.WordCompleted += OnWordCompleted;
            _board.BonusWordFound += OnBonusWord;
            _board.AllWordsCompleted += OnAllWordsCompleted;
            _board.InvalidWord += OnInvalidWord;
            _board.TilePickedUp += OnTilePicked;

            _game.SetBoardActive(true);
            _board.FitCamera();

            BuildHud();
            Analytics.LevelStart(_level.IslandId, _level.Id);
            CrazyGamesSdk.GameplayStart();

            // QA hooks; inert during normal play (same pattern as -autosolve/-screen).
            string extra = AutoShot.ArgValue("-extra");
            if (!string.IsNullOrEmpty(extra) && int.TryParse(extra, out int extraCount))
            {
                Tw.Delay(0.6f, () =>
                {
                    for (int i = 0; i < extraCount; i++) _board.AddExtraLetter((char)('e' + i % 5));
                });
            }

            if (AutoShot.HasFlag("-bonustest"))
                Tw.Delay(1.2f, () => OnBonusWord("TEST"));

            if (AutoShot.HasFlag("-rowswap"))
            {
                Tw.Delay(0.8f, () =>
                {
                    if (_level.Targets.Length > 1)
                        _board.DebugFillRow(0, _level.Targets[1]);
                });
            }
        }

        void Update()
        {
            if (_board != null) _board.FitCamera();
            if (_coinsLabel != null && SaveService.Instance != null)
                _coinsLabel.text = FormatCoins(SaveService.Instance.Coins);

            if (AutoShot.AutoSolve && _board != null && !_finished && Time.time > _nextAutoSolve)
            {
                _nextAutoSolve = Time.time + 0.85f;
                int row = _board.FirstIncompleteRow();
                if (row >= 0)
                {
                    int guard = 0;
                    while (_board.RevealNextLetter(row) && guard++ < 12) { }
                }
            }

            if (AutoShot.HasFlag("-demo") && _board != null && !_finished && Time.time > _nextDemo)
            {
                _nextDemo = Time.time + 0.42f;
                int row = _board.FirstIncompleteRow();
                if (row >= 0) _board.RevealNextLetterAnimated(row);
            }

            if (Input.GetKeyDown(KeyCode.Escape) && !_finished) TogglePause();
        }

        float _nextAutoSolve = 1.6f;
        float _nextDemo;

        void OnDestroy()
        {
            if (_hud != null) Destroy(_hud);
            if (_levelRoot != null) Destroy(_levelRoot);
            if (Current == this) Current = null;
        }

        static string FormatCoins(int coins)
        {
            if (coins >= 1000000) return (coins / 1000000f).ToString("0.#") + "M";
            if (coins >= 10000) return (coins / 1000f).ToString("0.#") + "K";
            return coins.ToString();
        }

        // ---------------------------------------------------------------- world

        /// <summary>
        /// The last reward is the level's hero piece. It keeps the authored anchor so tall
        /// landmarks stay inside the camera; the solver places everything else around it.
        /// </summary>
        void ReserveHeroSpot()
        {
            _hasHeroSpot = false;
            if (_level.Pieces == null || _level.Pieces.Length == 0) return;

            int heroIndex = Mathf.Max(0, _level.Targets.Length - 1);
            string id = _level.Pieces[Mathf.Min(heroIndex, _level.Pieces.Length - 1)];
            var anchor = IslandBuilder.Anchors[heroIndex % IslandBuilder.Anchors.Length];

            _heroSpot = new Vector3(anchor.x * 0.86f, 0.16f, anchor.z * 0.86f);
            _hasHeroSpot = true;
            _placement.ReserveAt(_heroSpot, Pieces.Footprint(id, _theme, PieceScale));
        }

        void DressIsland()
        {
            string[] pool = DressingPool(_theme.Id);

            for (int i = 0; i < 6; i++)
            {
                string id = pool[i % pool.Length];
                float scale = 0.9f + (i % 3) * 0.08f;
                var pos = _placement.Reserve(Pieces.Footprint(id, _theme, scale), 3.55f);
                var go = Pieces.Spawn(id, _theme, _piecesRoot, pos);
                go.transform.localRotation = Quaternion.Euler(0f, i * 61f, 0f);
                go.transform.localScale = Vector3.one * scale;
            }
        }

        static string[] DressingPool(string islandId)
        {
            switch (islandId)
            {
                case "dino":
                    return new[] { "FOL_Fern", "FOL_Bush_A", "ROC_Rock_B", "FOL_Tree_Palm", "FOL_Grass_A", "PRP_Fossil" };
                case "space":
                    return new[] { "PRP_Oxygen_Tank", "PRP_Crate", "ROC_Rock_B", "PRP_Laser", "ENV_Path_Stone", "PRP_Satellite_Dish" };
                case "candy":
                    return new[] { "PRP_Lollipop", "PRP_Donut", "FOL_Flower_A", "PRP_Balloon", "PRP_Cookie", "PRP_Candy_Cane" };
                case "pirate":
                    return new[] { "PRP_Barrel", "PRP_Crate", "ROC_Rock_A", "FOL_Tree_Palm", "PRP_Cannonball", "PRP_Anchor" };
                default:
                    return new[] { "FOL_Tree_Round", "FOL_Bush_A", "ROC_Rock_A", "FOL_Flower_B", "FOL_Grass_A", "PRP_Barrel" };
            }
        }

        void OnWordCompleted(int rowIndex, string word)
        {
            SaveService.Instance.Data.stats.totalWords++;
            PulseHud();
            SpawnPieceFor(_piecesSpawned);
            Analytics.WordComplete(_level.Id, word, word.Length, Time.time - _startTime);
        }

        void SpawnPieceFor(int index)
        {
            if (_level.Pieces == null || _level.Pieces.Length == 0) return;
            string pieceId = _level.Pieces[Mathf.Min(index, _level.Pieces.Length - 1)];

            Vector3 anchor;
            if (_hasHeroSpot && index >= _level.Targets.Length - 1)
                anchor = _heroSpot;
            else
                anchor = _placement.Reserve(Pieces.Footprint(pieceId, _theme, PieceScale), 2.15f);
            _piecesSpawned++;

            var go = Pieces.Spawn(pieceId, _theme, _piecesRoot, anchor);
            go.transform.localRotation = Quaternion.Euler(0f, index * 23f, 0f);
            go.transform.localScale = Vector3.zero;
            _spawnedPieces.Add(go);

            float duration = Settings.ReducedMotion ? 0.001f : 0.35f;
            StartCoroutine(PopIn(go.transform, duration * 1.15f));
            Fx.Dust(anchor, _theme);
        }

        const float PieceScale = 1.4f;

        IEnumerator PopIn(Transform t, float duration)
        {
            float time = 0f;
            float up = duration * 0.5f;
            Vector3 target = Vector3.one * PieceScale;
            while (time < up && t != null)
            {
                time += Time.unscaledDeltaTime;
                t.localScale = target * Mathf.Lerp(0f, 1.08f, Tw.Apply(Ease.OutQuad, time / up));
                yield return null;
            }
            time = 0f;
            while (time < duration - up && t != null)
            {
                time += Time.unscaledDeltaTime;
                t.localScale = target * Mathf.Lerp(1.08f, 1f, Tw.Apply(Ease.OutBack, time / (duration - up)));
                yield return null;
            }
            if (t != null) t.transform.localScale = target;
        }

        void OnBonusWord(string word)
        {
            _bonusWords++;
            SaveService.Instance.Data.stats.totalBonusWords++;
            // Pay the bonus immediately: the toast promises +5, so the balance has to move now.
            SaveService.Instance.AddCoins(StarRules.CoinBonusWord);
            Toast("+5 coins  ·  " + word, Palette.Accent);
            Analytics.BonusWord(_level.Id, word, word.Length);
        }

        void OnInvalidWord()
        {
            AudioService.Instance.PlaySfx(Sfx.Wrong);
        }

        void OnTilePicked(char letter)
        {
            AudioService.Instance.PlaySfx(Sfx.LetterPick);
        }

        void OnAllWordsCompleted()
        {
            if (_finished) return;
            _finished = true;
            CrazyGamesSdk.GameplayStop();
            StartCoroutine(FinishSequence());
        }

        IEnumerator FinishSequence()
        {
            AudioService.Instance.PlaySfx(Sfx.LevelComplete);
            yield return new WaitForSeconds(0.6f);

            // Camera eases back 5%, as specified for the completion beat.
            float from = _game.Cam.orthographicSize;
            float to = from * 1.05f;
            float time = 0f;
            float duration = Settings.ReducedMotion ? 0.001f : 0.6f;
            while (time < duration)
            {
                time += Time.unscaledDeltaTime;
                _game.Cam.orthographicSize = Mathf.Lerp(from, to, Tw.Apply(Ease.OutCubic, time / duration));
                yield return null;
            }
            _game.Cam.orthographicSize = to;

            Fx.Confetti(_game.WorldRoot);
            yield return new WaitForSeconds(AutoShot.HasFlag("-demo") ? 2.5f : 0.5f);

            float elapsed = Time.time - _startTime;
            int stars = StarRules.Compute(_assists, elapsed, _level.ParTime);
            bool firstClear = !SaveService.Instance.IsLevelCompleted(_level.Id);
            int coins = StarRules.CoinsForLevel(stars, firstClear);

            string note = null;
            if (DailyService.IsActive)
            {
                // CompleteDaily pays the reward and the postcard; the result card only reports it.
                int daily = DailyService.CompleteDaily();
                if (daily > 0) note = "Daily Word  +" + daily + " coins";
            }

            SaveService.Instance.RecordLevelResult(_level.Id, stars, elapsed, coins);
            Analytics.LevelComplete(_level.IslandId, _level.Id, stars, elapsed, _assists);

            if (IslandCompleted(_level))
            {
                SaveService.Instance.AddPostcard("island_" + _level.IslandId);
                Analytics.IslandComplete(_level.IslandId, elapsed);
                CrazyGamesSdk.HappyTime();
            }

            CrazyGamesSdk.ReportProgress(SaveService.Instance.CompletedLevels);

            _board.Locked = true;
            ResultScreen.Show(_level, stars, coins, _bonusWords, firstClear,
                () => ScreenFlow.ShowMap(),
                () => LevelController.Begin(_level.Id),
                () => ScreenFlow.ShowLevel(NextLevelId()), note);

            if (AutoShot.HasFlag("-autonext"))
                Tw.Delay(1.6f, () => ScreenFlow.ShowLevel(NextLevelId()));
        }

        public static bool IslandCompleted(LevelDefinition level)
        {
            var repo = LevelRepository.Instance;
            var save = SaveService.Instance;
            var levels = repo.ByIsland(level.IslandId);
            for (int i = 0; i < levels.Count; i++)
                if (!save.IsLevelCompleted(levels[i].Id)) return false;
            return true;
        }

        int NextLevelId()
        {
            var next = LevelRepository.Instance.Next(_level.Id);
            return next != null ? next.Id : _level.Id;
        }

        // ---------------------------------------------------------------- assists

        void UseHint()
        {
            if (_board.IsComplete || _board.Locked) return;
            var save = SaveService.Instance;

            if (save.Coins >= StarRules.CostHint && save.SpendCoins(StarRules.CostHint))
            {
                GrantHint();
                Analytics.HintUsed(_level.Id, "coin");
                return;
            }

            AdService.Instance.ShowRewarded(AdPlacement.Hint, granted =>
            {
                if (granted) GrantHint();
                else Toast("No ad right now — try again later.", Palette.Error);
            });
        }

        void GrantHint()
        {
            int row = _board.FirstIncompleteRow();
            if (row < 0) return;
            bool revealed = _board.RevealHint(row);
            if (!revealed)
            {
                Toast("No more letters to reveal in this word.", Palette.Warning);
                return;
            }
            _assists++;
            SaveService.Instance.Data.stats.totalHints++;
            SaveService.Instance.Save();
            AudioService.Instance.PlaySfx(Sfx.Hint);
            _board.PulseRow(row);
        }

        void UseShuffle()
        {
            if (_board.IsComplete) return;
            var save = SaveService.Instance;
            if (save.Coins >= StarRules.CostShuffle && save.SpendCoins(StarRules.CostShuffle))
            {
                GrantShuffle();
                return;
            }
            AdService.Instance.ShowRewarded(AdPlacement.Shuffle, granted =>
            {
                if (granted) GrantShuffle();
                else Toast("No ad right now — try again later.", Palette.Error);
            });
        }

        void GrantShuffle()
        {
            _board.ShuffleTray();
            _assists++;
            AudioService.Instance.PlaySfx(Sfx.Shuffle);
        }

        void UseExtraLetter()
        {
            if (_board.IsComplete) return;
            if (_extraLetterUsed)
            {
                Toast("Extra letter already used this level.", Palette.Warning);
                return;
            }
            if (!_board.CanAddExtraLetter)
            {
                Toast("The tray is full.", Palette.Warning);
                return;
            }

            var save = SaveService.Instance;
            if (save.Coins >= StarRules.CostExtraLetter && save.SpendCoins(StarRules.CostExtraLetter))
            {
                GrantExtra();
                return;
            }
            AdService.Instance.ShowRewarded(AdPlacement.ExtraLetter, granted =>
            {
                if (granted) GrantExtra();
                else Toast("No ad right now — try again later.", Palette.Error);
            });
        }

        void GrantExtra()
        {
            if (_extraLetterUsed)
            {
                Toast("Extra letter already used this level.", Palette.Warning);
                return;
            }
            if (!_board.CanAddExtraLetter)
            {
                Toast("The tray is full.", Palette.Warning);
                return;
            }

            int row = _board.FirstIncompleteRow();
            char letter = 'e';
            if (row >= 0)
            {
                var target = _level.Targets[row];
                for (int i = 0; i < target.Length; i++)
                {
                    char candidate = char.ToLowerInvariant(target[i]);
                    if (!_level.Bank.Contains(candidate.ToString()))
                    {
                        letter = candidate;
                        break;
                    }
                }
            }

            if (!_board.AddExtraLetter(letter)) return;
            _extraLetterUsed = true;
            _assists++;
            AudioService.Instance.PlaySfx(Sfx.Pop);
        }

        // ---------------------------------------------------------------- HUD

        void BuildHud()
        {
            _hud = new GameObject("HUD_" + _level.Id);
            var root = UIFactory.Stretch(UIFactory.Node(_game.ScreenRoot, "HUD"));
            _hud = root.gameObject;

            var topLeft = UIFactory.Card(root, "LevelPill", Palette.UiCream, 14);
            UIFactory.Anchor(topLeft, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20, -20), new Vector2(240, 56));
            _levelLabel = UIFactory.Text(topLeft, "Level " + _level.Id + " · " + _theme.DisplayName, 22, Palette.Ink, true);
            UIFactory.Stretch(_levelLabel.rectTransform, 10, 0, 10, 0);

            var coinPill = UIFactory.Card(root, "CoinPill", Palette.UiCream, 14);
            UIFactory.Anchor(coinPill, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20, -20), new Vector2(150, 56));
            var coinIcon = UIFactory.IconTag(coinPill, IconId.Coin, 30, Palette.Accent);
            UIFactory.Anchor(coinIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(28, 0), new Vector2(30, 30));
            _coinsLabel = UIFactory.Text(coinPill, FormatCoins(SaveService.Instance.Coins), 24, Palette.Ink, true, TMPro.TextAlignmentOptions.Left);
            UIFactory.Stretch(_coinsLabel.rectTransform, 52, 0, 8, 0);

            var pause = UIFactory.IconButton(root, IconId.Pause, new Vector2(56, 56), TogglePause);
            UIFactory.Anchor(pause.Root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-182, -20), new Vector2(56, 56));

            var hint = UIFactory.IconButton(root, IconId.Hint, new Vector2(60, 60), UseHint);
            UIFactory.Anchor(hint.Root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20, -96), new Vector2(60, 60));

            var shuffle = UIFactory.IconButton(root, IconId.Shuffle, new Vector2(60, 60), UseShuffle);
            UIFactory.Anchor(shuffle.Root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20, -166), new Vector2(60, 60));

            var extra = UIFactory.IconButton(root, IconId.Plus, new Vector2(60, 60), UseExtraLetter);
            UIFactory.Anchor(extra.Root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20, -236), new Vector2(60, 60));

            _wordCountLabel = UIFactory.Text(root, "", 20, Palette.Ink);
            UIFactory.Anchor(_wordCountLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -30), new Vector2(320, 40));

            TutorialGuide.Create(root, _board, _level);
        }

        void PulseHud()
        {
            int done = _board.CompletedWords;
            if (_wordCountLabel != null)
                _wordCountLabel.text = done + " / " + _board.RowCount;
        }

        void Toast(string message, Color color)
        {
            if (_toast != null) Destroy(_toast);
            var card = UIFactory.Card(_hud.transform, "Toast", Palette.Ink, 12, Palette.Ink, false);
            UIFactory.Anchor(card, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -90), new Vector2(440, 54));
            var text = UIFactory.Text(card, message, 22, color, true);
            UIFactory.Stretch(text.rectTransform, 12, 0, 12, 0);
            _toast = card.gameObject;

            var go = card.gameObject;
            var group = go.AddComponent<CanvasGroup>();
            group.alpha = 1f;
            Tw.Delay(1.3f, () =>
            {
                if (go == null) return;
                var fading = go.GetComponent<CanvasGroup>();
                if (fading != null)
                    Tw.Fade(fading, 0f, 0.35f, () => { if (go != null) Destroy(go); });
            });
        }

        void TogglePause()
        {
            if (_pauseOverlay != null)
            {
                ClosePause();
                AudioService.Instance.PlaySfx(Sfx.Resume);
                return;
            }

            _paused = true;
            Time.timeScale = 0f;
            AudioService.Instance.PlaySfx(Sfx.Pause);
            CrazyGamesSdk.GameplayStop();

            var overlay = UIFactory.Solid(_game.ScreenRoot, "PauseOverlay", new Color(0.1f, 0.09f, 0.08f, 0.55f), true);
            UIFactory.Stretch(overlay.rectTransform);
            _pauseOverlay = overlay.gameObject;

            var card = UIFactory.Card(overlay.transform, "PauseCard", Palette.UiCream, 20);
            UIFactory.Anchor(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360, 470));

            var title = UIFactory.Text(card, "Paused", 40, Palette.Ink, true);
            UIFactory.Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -44), new Vector2(300, 50));

            var resume = UIFactory.Button(card, "Resume", Palette.Success, new Vector2(280, 66), () =>
            {
                ClosePause();
                AudioService.Instance.PlaySfx(Sfx.Resume);
            }, IconId.Play, 28);
            UIFactory.Anchor(resume.Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -110), new Vector2(280, 66));

            var restart = UIFactory.Button(card, "Restart", Palette.UiCream, new Vector2(280, 66), () =>
            {
                int id = _level.Id;
                ClosePause();
                ScreenFlow.ShowLevel(id);
            }, IconId.Shuffle, 26);
            UIFactory.Anchor(restart.Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -186), new Vector2(280, 66));

            var settings = UIFactory.Button(card, "Settings", Palette.UiCream, new Vector2(280, 66),
                () => SettingsScreen.Show(), IconId.Gear, 26);
            UIFactory.Anchor(settings.Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -262), new Vector2(280, 66));

            var quit = UIFactory.Button(card, "Map", Palette.UiCream, new Vector2(280, 66), () =>
            {
                ClosePause();
                ScreenFlow.ShowMap();
            }, IconId.Grid, 24);
            UIFactory.Anchor(quit.Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -338), new Vector2(280, 66));
        }

        void ClosePause()
        {
            if (_pauseOverlay != null) Destroy(_pauseOverlay);
            _pauseOverlay = null;
            _paused = false;
            Time.timeScale = 1f;
            if (!_finished) CrazyGamesSdk.GameplayStart();
        }
    }
}
