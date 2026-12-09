using System;
using UnityEngine;

namespace WordIsland
{
    public enum AdPlacement
    {
        Hint,
        Shuffle,
        ExtraLetter,
        RevealWord,
        DoubleCoins,
        DailyKey,
        Midgame
    }

    /// <summary>Seam between game code and the CrazyGames SDK.</summary>
    public interface IAdProvider
    {
        bool Available { get; }
        void RequestRewarded(AdPlacement placement, Action<bool> result);
        void ShowMidgame(Action finished);
        void SetBannerVisible(bool visible);
    }

    /// <summary>
    /// Ad entry point. The mock provider shows a short overlay so reward flows are testable today;
    /// CrazyGamesAdProvider (WebGL) implements the same contract for the live build.
    /// </summary>
    public class AdService
    {
        public static AdService Instance { get; private set; }

        public IAdProvider Provider { get; set; }
        public bool Enabled = true;

        public static AdService Create()
        {
            var service = new AdService();
#if UNITY_WEBGL && !UNITY_EDITOR
            service.Provider = new CrazyGamesAdProvider();
#else
            service.Provider = new MockAdProvider();
#endif
            Instance = service;
            return service;
        }

        public void ShowRewarded(AdPlacement placement, Action<bool> result)
        {
            Analytics.AdRequest(placement);
            if (!Enabled || Provider == null || !Provider.Available)
            {
                result?.Invoke(false);
                return;
            }
            Provider.RequestRewarded(placement, granted =>
            {
                if (granted) Analytics.AdComplete(placement);
                else Analytics.AdError(placement, "no_fill");
                result?.Invoke(granted);
            });
        }

        public void ShowMidgame(Action finished)
        {
            if (!Enabled || Provider == null || !Provider.Available)
            {
                finished?.Invoke();
                return;
            }
            Analytics.AdRequest(AdPlacement.Midgame);
            Provider.ShowMidgame(() =>
            {
                Analytics.AdComplete(AdPlacement.Midgame);
                finished?.Invoke();
            });
        }

        public void SetBanner(bool visible)
        {
            if (Provider != null) Provider.SetBannerVisible(visible);
        }
    }

    /// <summary>Editor/standalone stand-in: a short labelled overlay, then the reward.</summary>
    public class MockAdProvider : IAdProvider
    {
        public bool Available => true;

        public void RequestRewarded(AdPlacement placement, Action<bool> result)
        {
            if (GameBootstrap.I == null)
            {
                result?.Invoke(false);
                return;
            }

            var root = UIFactory.Solid(GameBootstrap.I.ScreenRoot, "MockAd", new Color(0.08f, 0.07f, 0.06f, 0.86f), true);
            UIFactory.Stretch(root.rectTransform);
            root.transform.SetAsLastSibling();

            var label = UIFactory.Text(root.transform, "Rewarded ad placeholder", 30, Palette.UiCream, true);
            UIFactory.Anchor(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(700, 60));

            var sub = UIFactory.Text(root.transform, placement + " · granting in 1.5 s", 22, Palette.Sand);
            UIFactory.Anchor(sub.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(700, 40));

            Tw.Delay(1.5f, () =>
            {
                if (root != null) UnityEngine.Object.Destroy(root.gameObject);
                result?.Invoke(true);
            });
        }

        public void ShowMidgame(Action finished)
        {
            if (GameBootstrap.I == null)
            {
                finished?.Invoke();
                return;
            }
            var root = UIFactory.Solid(GameBootstrap.I.ScreenRoot, "MockMidgame", new Color(0.08f, 0.07f, 0.06f, 0.9f), true);
            UIFactory.Stretch(root.rectTransform);
            root.transform.SetAsLastSibling();

            var label = UIFactory.Text(root.transform, "Midgame ad placeholder", 28, Palette.UiCream, true);
            UIFactory.Anchor(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700, 50));

            Tw.Delay(1.2f, () =>
            {
                if (root != null) UnityEngine.Object.Destroy(root.gameObject);
                finished?.Invoke();
            });
        }

        public void SetBannerVisible(bool visible) { }
    }

}
