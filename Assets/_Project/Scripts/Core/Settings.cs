using UnityEngine;

namespace WordIsland
{
    /// <summary>Player preferences. Persisted by SaveService.</summary>
    public static class Settings
    {
        public static float MusicVolume = 0.7f;
        public static float SfxVolume = 0.9f;
        public static bool Muted;
        public static bool ReducedMotion;
        public static float TextScale = 1f;
        public static string Language = "en";
        public static bool ShowTutorial = true;
        /// <summary>Set when the CrazyGames platform asks for muted audio.</summary>
        public static bool PlatformMuted;

        public static bool IsSilent => Muted || PlatformMuted;

        public static float MotionScale => ReducedMotion ? 0f : 1f;

        public static void Apply()
        {
            AudioListener.volume = IsSilent ? 0f : 1f;
            Time.timeScale = 1f;
        }
    }
}
