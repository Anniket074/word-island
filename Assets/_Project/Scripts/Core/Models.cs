using System;
using System.Collections.Generic;

namespace WordIsland
{
    [Serializable]
    public class LevelRecord
    {
        public int id;
        public int stars;
        public float bestTime;
        public bool completed;
    }

    [Serializable]
    public class SettingsData
    {
        public float music = 0.7f;
        public float sfx = 0.9f;
        public bool muted;
        public bool reducedMotion;
        public float textScale = 1f;
        public string language = "en";
        public bool tutorial = true;
    }

    [Serializable]
    public class StatsData
    {
        public int totalWords;
        public int totalBonusWords;
        public int totalHints;
        public int totalTime;
        public int levelsCompleted;
    }

    /// <summary>Persisted player state. Mirrors GDD section 16.1 with per-level records.</summary>
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public int coins = 100;
        public List<LevelRecord> levels = new List<LevelRecord>();
        public List<string> postcards = new List<string>();
        public int dailyStreak;
        public string lastDailyDate = string.Empty;
        public bool lastDailyCompleted;
        public int loginStreak;
        public string lastLoginDate = string.Empty;
        public System.Collections.Generic.List<string> frames = new System.Collections.Generic.List<string>();
        public SettingsData settings = new SettingsData();
        public StatsData stats = new StatsData();
        public string createdAt = string.Empty;
        public string updatedAt = string.Empty;

        public LevelRecord GetLevel(int id)
        {
            for (int i = 0; i < levels.Count; i++)
                if (levels[i].id == id) return levels[i];
            return null;
        }

        public LevelRecord EnsureLevel(int id)
        {
            var record = GetLevel(id);
            if (record != null) return record;
            record = new LevelRecord { id = id, stars = 0, bestTime = 0f, completed = false };
            levels.Add(record);
            return record;
        }

        public int TotalStars
        {
            get
            {
                int total = 0;
                for (int i = 0; i < levels.Count; i++) total += levels[i].stars;
                return total;
            }
        }

        public bool HasPostcard(string id) => postcards.Contains(id);

        public void AddPostcard(string id)
        {
            if (!string.IsNullOrEmpty(id) && !postcards.Contains(id)) postcards.Add(id);
        }
    }
}
