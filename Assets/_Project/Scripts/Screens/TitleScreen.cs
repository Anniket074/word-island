using TMPro;
using UnityEngine;

namespace WordIsland
{
    public static class TitleScreen
    {
        public static void Show()
        {
            var game = ScreenFlow.Game;
            var root = ScreenFlow.NewScreen("Screen_Title");
            AdService.Instance.SetBanner(true);

            var logoCard = UIFactory.Card(root.transform, "LogoCard", Palette.UiCream, 26);
            UIFactory.Anchor(logoCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 118), new Vector2(620, 168));

            var title = UIFactory.Text(logoCard, "WORD ISLAND", 70, Palette.Ink, true);
            UIFactory.Stretch(title.rectTransform, 12, 62, 12, 12);

            var tagline = UIFactory.Text(logoCard, "Spell words. Build a world.", 26, Palette.WoodDark);
            UIFactory.Stretch(tagline.rectTransform, 12, 18, 12, 112);

            var play = UIFactory.Button(root.transform, "Play", Palette.Success, new Vector2(320, 92),
                () => { AudioService.Instance.PlaySfx(Sfx.Button); ScreenFlow.ShowMap(); }, IconId.Play, 38);
            UIFactory.Anchor(play.Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -26), new Vector2(320, 92));

            float y = -142f;
            var daily = UIFactory.Button(root.transform, "Daily Word", Palette.UiCream, new Vector2(200, 62),
                () => { AudioService.Instance.PlaySfx(Sfx.Button); DailyScreen.Show(); }, IconId.Calendar, 24);
            UIFactory.Anchor(daily.Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-110, y), new Vector2(200, 62));

            var collection = UIFactory.Button(root.transform, "Postcards", Palette.UiCream, new Vector2(200, 62),
                () => { AudioService.Instance.PlaySfx(Sfx.Button); CollectionScreen.Show(); }, IconId.Postcard, 24);
            UIFactory.Anchor(collection.Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(110, y), new Vector2(200, 62));

            var settings = UIFactory.IconButton(root.transform, IconId.Gear, new Vector2(58, 58), SettingsScreen.Show);
            UIFactory.Anchor(settings.Root, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24, 24), new Vector2(58, 58));

            var gifts = UIFactory.IconButton(root.transform, IconId.Gift, new Vector2(58, 58), LoginScreen.Show);
            UIFactory.Anchor(gifts.Root, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-160, 24), new Vector2(58, 58));
            if (LoginService.CanClaimToday) UIFactory.AddBadge(gifts.Root, Palette.Error);

            var sound = UIFactory.IconButton(root.transform, Settings.Muted ? IconId.SoundOff : IconId.Sound, new Vector2(58, 58), () =>
            {
                Settings.Muted = !Settings.Muted;
                Settings.Apply();
                if (SaveService.Instance != null) SaveService.Instance.PushSettings();
                ScreenFlow.ShowTitle();
            });
            UIFactory.Anchor(sound.Root, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-92, 24), new Vector2(58, 58));

            var version = UIFactory.Text(root.transform, "v0.1 · 100 levels · 5 islands", 16, Palette.Ink);
            UIFactory.Anchor(version.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(24, 20), new Vector2(320, 24));
        }
    }
}
