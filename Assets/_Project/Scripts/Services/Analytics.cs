using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Event log from GDD 16.2. There is no portal analytics endpoint to call at launch,
    /// so events are buffered and logged; swapping in a real sink is a one-line change.
    /// </summary>
    public static class Analytics
    {
        public const bool Verbose = true;

        static void Send(string name, string details = "")
        {
            if (Verbose) Debug.Log("[Analytics] " + name + (string.IsNullOrEmpty(details) ? string.Empty : " " + details));
        }

        public static void SessionStart() => Send("session_start", "platform=" + Application.platform + " locale=" + Settings.Language);
        public static void LevelStart(string island, int level) => Send("level_start", "island=" + island + " level=" + level);
        public static void WordComplete(int level, string word, int length, float time) => Send("word_complete", "level=" + level + " word=" + word + " len=" + length + " t=" + time.ToString("0.0"));
        public static void BonusWord(int level, string word, int length) => Send("bonus_word", "level=" + level + " word=" + word + " len=" + length);
        public static void LevelComplete(string island, int level, int stars, float time, int assists) => Send("level_complete", "island=" + island + " level=" + level + " stars=" + stars + " t=" + time.ToString("0.0") + " assists=" + assists);
        public static void HintUsed(int level, string source) => Send("hint_used", "level=" + level + " source=" + source);
        public static void AdRequest(AdPlacement placement) => Send("ad_request", "placement=" + placement);
        public static void AdComplete(AdPlacement placement) => Send("ad_complete", "placement=" + placement);
        public static void AdError(AdPlacement placement, string code) => Send("ad_error", "placement=" + placement + " code=" + code);
        public static void DailyStart(int streak) => Send("daily_word_start", "streak=" + streak);
        public static void DailyComplete(int streak, int reward) => Send("daily_word_complete", "streak=" + streak + " reward=" + reward);
        public static void IslandComplete(string island, float time) => Send("island_complete", "island=" + island + " t=" + time.ToString("0.0"));
        public static void PostcardUnlock(string id) => Send("postcard_unlock", "postcard=" + id);
        public static void SettingsChange(string key, string value) => Send("settings_change", key + "=" + value);
    }
}
