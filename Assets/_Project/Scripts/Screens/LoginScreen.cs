using System;
using TMPro;
using UnityEngine;

namespace WordIsland
{
    /// <summary>Seven-day login calendar. Day seven grants a postcard frame.</summary>
    public static class LoginScreen
    {
        public static void Show()
        {
            var game = ScreenFlow.Game;
            var overlay = UIFactory.Solid(game.ScreenRoot, "LoginOverlay", new Color(0.09f, 0.08f, 0.07f, 0.55f), true);
            UIFactory.Stretch(overlay.rectTransform);
            overlay.transform.SetAsLastSibling();

            var card = UIFactory.Card(overlay.transform, "LoginCard", Palette.UiCream, 24);
            UIFactory.Anchor(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(740, 520));

            var title = UIFactory.Text(card, "Daily Gifts", 40, Palette.Ink, true);
            UIFactory.Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -40), new Vector2(400, 46));

            var subtitle = UIFactory.Text(card, LoginService.RemainingText(), 20, Palette.WoodDark);
            UIFactory.Anchor(subtitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -84), new Vector2(600, 26));

            const float tile = 86f;
            const float gap = 8f;
            float totalWidth = LoginService.Days * tile + (LoginService.Days - 1) * gap;
            float startX = -totalWidth * 0.5f + tile * 0.5f;

            for (int day = 1; day <= LoginService.Days; day++)
            {
                int state = LoginService.StateForDay(day);
                bool isFrame = day == LoginService.Days;
                Color fill = state == 2 ? Palette.Accent : state == 1 ? Palette.Success : Palette.Hex("E6DCC8");
                Color text = state == 0 ? Palette.Hex("9C9384") : Palette.Ink;

                var cell = UIFactory.Card(card, "Day_" + day, fill, 14, Palette.Ink, true, 2.5f);
                UIFactory.Anchor(cell, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(startX + (day - 1) * (tile + gap), 44), new Vector2(tile, 116));

                var dayLabel = UIFactory.Text(cell, "Day " + day, 17, text, true);
                UIFactory.Anchor(dayLabel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -10), new Vector2(tile - 10, 22));

                var icon = UIFactory.IconTag(cell,
                    state == 1 ? IconId.Check : isFrame ? IconId.Frame : IconId.Coin, 30,
                    state == 1 ? Palette.Ink : isFrame ? Palette.Hex("F27FA5") : Palette.Accent);
                UIFactory.Anchor(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 6), new Vector2(30, 30));

                var amount = UIFactory.Text(cell,
                    isFrame ? "+frame" : "+" + LoginService.Rewards[day - 1],
                    16, text, true);
                UIFactory.Anchor(amount.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 12), new Vector2(tile - 8, 20));
            }

            if (LoginService.CanClaimToday)
            {
                int day = LoginService.NextDay;
                string label = day == LoginService.Days
                    ? "Claim day " + day + " (frame + 150 coins)"
                    : "Claim day " + day + " (+" + LoginService.Rewards[day - 1] + " coins)";

                var claim = UIFactory.Button(card, label, Palette.Success, new Vector2(470, 68), () =>
                {
                    int coins = LoginService.Claim();
                    if (coins > 0)
                    {
                        AudioService.Instance.PlaySfx(Sfx.Coin);
                        AudioService.Instance.PlaySfx(Sfx.Treasure);
                    }
                    UnityEngine.Object.Destroy(overlay.gameObject);
                    Show();
                }, IconId.Gift, 24);
                UIFactory.Anchor(claim.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 92), new Vector2(470, 68));
            }
            else
            {
                var done = UIFactory.Text(card, "Claimed today — come back tomorrow.", 22, Palette.Success, true);
                UIFactory.Anchor(done.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 100), new Vector2(520, 30));
            }

            var close = UIFactory.Button(card, "Close", Palette.UiCream, new Vector2(220, 56), () =>
            {
                UnityEngine.Object.Destroy(overlay.gameObject);
                ScreenFlow.RefreshCurrent();
            }, IconId.Back, 22);
            UIFactory.Anchor(close.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 22), new Vector2(220, 56));
        }
    }
}
