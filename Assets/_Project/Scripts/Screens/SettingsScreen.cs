using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WordIsland
{
    public static class SettingsScreen
    {
        public static void Show() => Show(null);

        public static void Show(System.Action onClose)
        {
            var game = ScreenFlow.Game;
            var overlay = UIFactory.Solid(game.ScreenRoot, "SettingsOverlay", new Color(0.09f, 0.08f, 0.07f, 0.55f), true);
            UIFactory.Stretch(overlay.rectTransform);
            overlay.transform.SetAsLastSibling();

            var card = UIFactory.Card(overlay.transform, "SettingsCard", Palette.UiCream, 22);
            UIFactory.Anchor(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520, 660));

            var title = UIFactory.Text(card, "Settings", 38, Palette.Ink, true);
            UIFactory.Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -38), new Vector2(400, 44));

            var musicLabel = UIFactory.Text(card, "Music", 22, Palette.Ink, false, TextAlignmentOptions.Left);
            UIFactory.Anchor(musicLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40, -92), new Vector2(140, 28));

            var music = UIFactory.Slider(card, Settings.MusicVolume, new Vector2(400, 40), value =>
            {
                Settings.MusicVolume = value;
                AudioService.Instance.ApplyVolumes();
                if (SaveService.Instance != null) SaveService.Instance.PushSettings();
                Analytics.SettingsChange("music", value.ToString("0.00"));
            });
            UIFactory.Anchor(music.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40, -128), new Vector2(440, 40));

            var sfxLabel = UIFactory.Text(card, "Sound effects", 22, Palette.Ink, false, TextAlignmentOptions.Left);
            UIFactory.Anchor(sfxLabel.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40, -180), new Vector2(300, 28));

            var sfx = UIFactory.Slider(card, Settings.SfxVolume, new Vector2(400, 40), value =>
            {
                Settings.SfxVolume = value;
                AudioService.Instance.ApplyVolumes();
                AudioService.Instance.PlaySfx(Sfx.Button);
                if (SaveService.Instance != null) SaveService.Instance.PushSettings();
            });
            UIFactory.Anchor(sfx.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40, -216), new Vector2(440, 40));

            var mute = UIFactory.Toggle(card, "Sound", !Settings.Muted, new Vector2(440, 58), on =>
            {
                Settings.Muted = !on;
                AudioService.Instance.ApplyVolumes();
                if (SaveService.Instance != null) SaveService.Instance.PushSettings();
            });
            UIFactory.Anchor(mute.Root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40, -272), new Vector2(440, 58));

            var motion = UIFactory.Toggle(card, "Full motion", !Settings.ReducedMotion, new Vector2(440, 58), on =>
            {
                Settings.ReducedMotion = !on;
                if (SaveService.Instance != null) SaveService.Instance.PushSettings();
            });
            UIFactory.Anchor(motion.Root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40, -340), new Vector2(440, 58));

            var tutorial = UIFactory.Toggle(card, "Tutorial hints", Settings.ShowTutorial, new Vector2(440, 58), on =>
            {
                Settings.ShowTutorial = on;
                if (SaveService.Instance != null) SaveService.Instance.PushSettings();
            });
            UIFactory.Anchor(tutorial.Root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40, -408), new Vector2(440, 58));

            var reset = UIFactory.Button(card, "Reset progress", Palette.Hex("E7B7B7"), new Vector2(440, 56), () => { }, IconId.Close, 22);
            UIFactory.Anchor(reset.Root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40, -476), new Vector2(440, 56));
            bool armed = false;
            reset.Button.onClick.AddListener(() =>
            {
                if (!armed)
                {
                    armed = true;
                    UIFactory.SetLabel(reset, "Tap again to erase");
                    return;
                }
                SaveService.Instance.ResetAll();
                Object.Destroy(overlay.gameObject);
                ScreenFlow.ShowTitle();
            });

            var close = UIFactory.Button(card, "Close", Palette.Success, new Vector2(440, 64),
                () =>
                {
                    AudioService.Instance.PlaySfx(Sfx.Button);
                    Object.Destroy(overlay.gameObject);
                    onClose?.Invoke();
                }, IconId.Check, 26);
            UIFactory.Anchor(close.Root, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(40, 34), new Vector2(440, 64));

            var credits = UIFactory.Text(card, "Word Island · Danzer Game Co.", 16, Palette.WoodDark);
            UIFactory.Anchor(credits.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 8), new Vector2(400, 20));
        }
    }
}
