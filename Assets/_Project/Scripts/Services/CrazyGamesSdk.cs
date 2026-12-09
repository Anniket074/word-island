using System;
using CrazyGames;
using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Thin facade over the official CrazyGames Unity SDK (Assets/CrazySDK).
    /// The rest of the game only talks to this class, so the SDK can be swapped
    /// without touching gameplay code. The official package owns the WebGL bridge
    /// and the game-frame/portal environment detection.
    /// </summary>
    public static class CrazyGamesSdk
    {
        public const string SaveKey = "wordisland.save.v2";

        public static bool Initialized { get; private set; }
        public static bool Enabled { get; private set; }
        public static string Environment = "uninitialized";
        public static bool AdblockDetected { get; private set; }
        public static bool PlatformMuted { get; private set; }
        public static bool AdRunning { get; private set; }

        public static event Action Ready;

        static bool _gameplayActive;

        public static void Init()
        {
            if (Initialized) return;

            try
            {
                if (!CrazySDK.IsAvailable)
                {
                    FinishInit("disabled");
                    return;
                }

                CrazySDK.Init(OnSdkReady);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[CrazySDK] init failed: " + e.Message);
                FinishInit("disabled");
            }
        }

        static void OnSdkReady()
        {
            if (Initialized) return;

            Environment = CrazySDK.Environment;
            Enabled = Environment == "crazygames" || Environment == "local";
            Initialized = true;

            try
            {
                CrazySDK.Game.AddSettingsChangeListener(OnSettingsChanged);
                ApplyPlatformMute(CrazySDK.Game.Settings.muteAudio);
                CrazySDK.Ad.HasAdblock(present => AdblockDetected = present);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[CrazySDK] post-init setup: " + e.Message);
            }

            Debug.Log("[CrazyGames] environment=" + Environment + " enabled=" + Enabled);

            // The game can enter a level before the SDK finishes loading. Report
            // that first gameplay start now instead of losing it.
            if (_gameplayActive)
            {
                try { CrazySDK.Game.GameplayStart(); }
                catch (Exception e) { Debug.LogWarning("[CrazySDK] queued gameplay start: " + e.Message); }
            }

            Ready?.Invoke();
        }

        static void FinishInit(string environment)
        {
            Environment = environment;
            Enabled = false;
            Initialized = true;
            Debug.Log("[CrazyGames] environment=" + Environment + " enabled=" + Enabled);
            Ready?.Invoke();
        }

        static void OnSettingsChanged(GameSettings settings)
        {
            ApplyPlatformMute(settings != null && settings.muteAudio);
        }

        static void ApplyPlatformMute(bool muted)
        {
            PlatformMuted = muted;
            Settings.PlatformMuted = muted;
            if (AudioService.Instance != null) AudioService.Instance.ApplyVolumes();
        }

        public static bool RefreshMute()
        {
            if (!Enabled) return PlatformMuted;
            try { ApplyPlatformMute(CrazySDK.Game.Settings.muteAudio); }
            catch (Exception e) { Debug.LogWarning("[CrazySDK] mute: " + e.Message); }
            return PlatformMuted;
        }

        // ---------------------------------------------------------------- ads

        public static void RequestRewarded(string placement, Action<bool> result)
        {
            if (!Enabled || AdRunning)
            {
                result?.Invoke(false);
                return;
            }

            AdRunning = true;
            try
            {
                CrazySDK.Ad.RequestAd(
                    CrazyAdType.Rewarded,
                    () => AdRunning = true,
                    error =>
                    {
                        AdRunning = false;
                        Debug.Log("[CrazySDK] rewarded error: " + error);
                        result?.Invoke(false);
                    },
                    () =>
                    {
                        AdRunning = false;
                        result?.Invoke(true);
                    });
            }
            catch (Exception e)
            {
                AdRunning = false;
                Debug.LogWarning("[CrazySDK] rewarded failed: " + e.Message);
                result?.Invoke(false);
            }
        }

        public static void RequestMidgame(Action finished)
        {
            if (!Enabled || AdRunning)
            {
                finished?.Invoke();
                return;
            }

            AdRunning = true;
            try
            {
                CrazySDK.Ad.RequestAd(
                    CrazyAdType.Midgame,
                    () => AdRunning = true,
                    error =>
                    {
                        AdRunning = false;
                        Debug.Log("[CrazySDK] midgame error: " + error);
                        finished?.Invoke();
                    },
                    () =>
                    {
                        AdRunning = false;
                        finished?.Invoke();
                    });
            }
            catch (Exception e)
            {
                AdRunning = false;
                Debug.LogWarning("[CrazySDK] midgame failed: " + e.Message);
                finished?.Invoke();
            }
        }

        // ---------------------------------------------------------------- game events

        public static void GameplayStart()
        {
            _gameplayActive = true;
            if (!Enabled) return;
            try { CrazySDK.Game.GameplayStart(); }
            catch (Exception e) { Debug.LogWarning("[CrazySDK] gameplay start: " + e.Message); }
        }

        public static void GameplayStop()
        {
            _gameplayActive = false;
            if (!Enabled) return;
            try { CrazySDK.Game.GameplayStop(); }
            catch (Exception e) { Debug.LogWarning("[CrazySDK] gameplay stop: " + e.Message); }
        }

        public static void HappyTime()
        {
            if (!Enabled) return;
            try { CrazySDK.Game.HappyTime(); }
            catch (Exception e) { Debug.LogWarning("[CrazySDK] happy time: " + e.Message); }
        }

        public static void ReportProgress(int completedLevels)
        {
            if (!Enabled) return;
            try { CrazySDK.Game.ReportGameCompletedPercentage(Mathf.Clamp(completedLevels, 0, 100)); }
            catch (Exception e) { Debug.LogWarning("[CrazySDK] progress: " + e.Message); }
        }

        // ---------------------------------------------------------------- cloud data

        public static void LoadCloud(Action<string> done)
        {
            if (!Enabled)
            {
                done?.Invoke(null);
                return;
            }

            string json = null;
            try { json = CrazySDK.Data.GetString(SaveKey, null); }
            catch (Exception e) { Debug.LogWarning("[CrazySDK] cloud load: " + e.Message); }

            done?.Invoke(string.IsNullOrEmpty(json) ? null : json);
        }

        public static void SaveCloud(string json)
        {
            if (!Enabled || string.IsNullOrEmpty(json)) return;
            try { CrazySDK.Data.SetString(SaveKey, json); }
            catch (Exception e) { Debug.LogWarning("[CrazySDK] cloud save: " + e.Message); }
        }
    }

    /// <summary>Ad provider backed by the live SDK.</summary>
    public class CrazyGamesAdProvider : IAdProvider
    {
        public bool Available => CrazyGamesSdk.Enabled;

        public void RequestRewarded(AdPlacement placement, Action<bool> result)
        {
            CrazyGamesSdk.RequestRewarded(placement.ToString(), result);
        }

        public void ShowMidgame(Action finished)
        {
            CrazyGamesSdk.RequestMidgame(finished);
        }

        public void SetBannerVisible(bool visible)
        {
            // Banners are intentionally not requested at launch; the GDD keeps
            // ads out of the play area and the menu banners need portal approval.
        }
    }
}
