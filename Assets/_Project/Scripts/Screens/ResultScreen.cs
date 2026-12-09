using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WordIsland
{
    public static class ResultScreen
    {
        public static void Show(LevelDefinition level, int stars, int coins, int bonusWords, bool firstClear,
            System.Action onMap, System.Action onRetry, System.Action onNext, string note = null)
        {
            var game = ScreenFlow.Game;
            var screen = ScreenFlow.NewScreen("Screen_Result");
            var overlay = UIFactory.Solid(screen.transform, "ResultOverlay", new Color(0.09f, 0.08f, 0.07f, 0.5f), true);
            UIFactory.Stretch(overlay.rectTransform);

            bool islandDone = LevelController.IslandCompleted(level);
            var card = UIFactory.Card(overlay.transform, "ResultCard", Palette.UiCream, 24);
            UIFactory.Anchor(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560, 610));

            var heading = UIFactory.Text(card, islandDone ? "Island complete!" : "Level complete!", 42, Palette.Ink, true);
            UIFactory.Anchor(heading.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -40), new Vector2(500, 52));

            var subtitle = UIFactory.Text(card,
                islandDone ? Themes.ById(level.IslandId).DisplayName + " postcard unlocked" : "Level " + level.Id + " · " + Themes.ById(level.IslandId).DisplayName,
                20, Palette.WoodDark);
            UIFactory.Anchor(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -92), new Vector2(500, 28));

            // Stars
            for (int i = 0; i < 3; i++)
            {
                bool filled = i < stars;
                var star = UIFactory.IconTag(card, IconId.Star, 76, filled ? Palette.Accent : Palette.Hex("D8CFC0"));
                UIFactory.Anchor(star.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                    new Vector2(-96 + i * 96, -186), new Vector2(76, 76));
                star.rectTransform.localScale = Vector3.zero;
                float delay = 0.12f * i;
                var starRef = star;
                if (filled)
                {
                    Tw.Delay(delay, () =>
                    {
                        if (starRef != null)
                        {
                            AudioService.Instance.PlaySfx(Sfx.Star);
                            starRef.rectTransform.localScale = Vector3.one;
                            Tw.ScalePop(starRef.rectTransform, 1.25f, 0.3f);
                        }
                    });
                }
                else
                {
                    Tw.Delay(delay, () => { if (starRef != null) starRef.rectTransform.localScale = Vector3.one; });
                }
            }

            var coinIcon = UIFactory.IconTag(card, IconId.Coin, 34, Palette.Accent);
            UIFactory.Anchor(coinIcon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-52, -272), new Vector2(34, 34));
            var coinText = UIFactory.Text(card, "+" + coins + (firstClear ? "  (first clear)" : ""), 26, Palette.Ink, true,
                TextAlignmentOptions.Left);
            UIFactory.Anchor(coinText.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 1f), new Vector2(-28, -270), new Vector2(300, 34));

            if (bonusWords > 0)
            {
                var bonus = UIFactory.Text(card, bonusWords + " bonus word" + (bonusWords == 1 ? "" : "s"), 20, Palette.Success);
                UIFactory.Anchor(bonus.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -308), new Vector2(400, 26));
            }

            if (!string.IsNullOrEmpty(note))
            {
                var noteLabel = UIFactory.Text(card, note, 20, Palette.Cyan);
                UIFactory.Anchor(noteLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, bonusWords > 0 ? -332 : -308), new Vector2(440, 26));
            }

            var doubleBtn = UIFactory.Button(card, "Double coins", Palette.Accent, new Vector2(360, 62), () => { }, IconId.Video, 24);
            UIFactory.Anchor(doubleBtn.Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -350), new Vector2(360, 62));
            bool doubled = false;
            doubleBtn.Button.onClick.AddListener(() =>
            {
                if (doubled) return;
                AdService.Instance.ShowRewarded(AdPlacement.DoubleCoins, granted =>
                {
                    if (!granted) return;
                    doubled = true;
                    SaveService.Instance.AddCoins(coins);
                    SaveService.Instance.Save();
                    UIFactory.SetLabel(doubleBtn, "+" + coins + " coins");
                    doubleBtn.Fill.color = Palette.Success;
                    doubleBtn.Button.interactable = false;
                    AudioService.Instance.PlaySfx(Sfx.Coin);
                });
            });

            var next = UIFactory.Button(card, "Next", Palette.Success, new Vector2(230, 72),
                () => { AudioService.Instance.PlaySfx(Sfx.Button); onNext?.Invoke(); }, IconId.Arrow, 30);
            UIFactory.Anchor(next.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(4, 104), new Vector2(230, 72));

            var replay = UIFactory.Button(card, "Replay", Palette.UiCream, new Vector2(180, 60),
                () => { AudioService.Instance.PlaySfx(Sfx.Button); onRetry?.Invoke(); }, IconId.Shuffle, 22);
            UIFactory.Anchor(replay.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-150, 26), new Vector2(180, 60));

            var map = UIFactory.Button(card, "Map", Palette.UiCream, new Vector2(180, 60),
                () => { AudioService.Instance.PlaySfx(Sfx.Button); onMap?.Invoke(); }, IconId.Home, 22);
            UIFactory.Anchor(map.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(150, 26), new Vector2(180, 60));

            AudioService.Instance.Duck(0.6f, 1.4f);
        }
    }
}
