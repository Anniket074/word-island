using System;
using TMPro;
using UnityEngine;

namespace WordIsland
{
    public static class DailyScreen
    {
        static TextMeshProUGUI _status;

        public static void Show()
        {
            var game = ScreenFlow.Game;
            var overlay = UIFactory.Solid(game.ScreenRoot, "DailyOverlay", new Color(0.09f, 0.08f, 0.07f, 0.55f), true);
            UIFactory.Stretch(overlay.rectTransform);
            overlay.transform.SetAsLastSibling();

            var card = UIFactory.Card(overlay.transform, "DailyCard", Palette.UiCream, 24);
            UIFactory.Anchor(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(480, 580));

            var title = UIFactory.Text(card, "Daily Word", 40, Palette.Ink, true);
            UIFactory.Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -42), new Vector2(400, 46));

            var date = UIFactory.Text(card, DateTime.Now.ToString("dddd, d MMMM"), 22, Palette.WoodDark);
            UIFactory.Anchor(date.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -92), new Vector2(400, 26));

            var streakIcon = UIFactory.IconTag(card, IconId.Calendar, 30, Palette.Accent);
            UIFactory.Anchor(streakIcon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-110, -146), new Vector2(30, 30));
            var streak = UIFactory.Text(card, DailyService.StreakSummary(), 24, Palette.Ink, true, TextAlignmentOptions.Left);
            UIFactory.Anchor(streak.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 1f), new Vector2(-86, -144), new Vector2(300, 30));

            var next = UIFactory.Text(card, DailyService.NextStreakReward(), 20, Palette.Success);
            UIFactory.Anchor(next.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -188), new Vector2(400, 26));

            _status = UIFactory.Text(card, DailyService.CompletedToday ? "Come back tomorrow for a new word." : "Today's word is waiting.", 20, Palette.WoodDark);
            UIFactory.Anchor(_status.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -228), new Vector2(420, 26));

            var play = UIFactory.Button(card, DailyService.CompletedToday ? "Play again" : "Play today's word",
                Palette.Success, new Vector2(360, 76), () =>
                {
                    AudioService.Instance.PlaySfx(Sfx.Button);
                    UnityEngine.Object.Destroy(overlay.gameObject);
                    DailyService.StartDaily();
                }, IconId.Play, 26);
            UIFactory.Anchor(play.Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -288), new Vector2(360, 76));

            var key = UIFactory.Button(card, "Watch ad for a second try", Palette.UiCream, new Vector2(360, 58), () =>
            {
                AdService.Instance.ShowRewarded(AdPlacement.DailyKey, granted =>
                {
                    if (granted)
                    {
                        AudioService.Instance.PlaySfx(Sfx.Treasure);
                        if (_status != null) _status.text = "Extra attempt unlocked.";
                    }
                });
            }, IconId.Video, 20);
            UIFactory.Anchor(key.Root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -396), new Vector2(360, 58));

            var close = UIFactory.Button(card, "Close", Palette.UiCream, new Vector2(200, 56),
                () => UnityEngine.Object.Destroy(overlay.gameObject), IconId.Back, 22);
            UIFactory.Anchor(close.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 26), new Vector2(200, 56));
        }
    }
}
