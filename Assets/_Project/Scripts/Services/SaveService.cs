using System;
using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Local save with a version field and a backup copy, plus a seam for cloud saves.
    /// SaveData is intentionally small: a few kilobytes of JSON.
    /// </summary>
    public class SaveService
    {
        const string Key = "wordisland.save.v2";
        const string BackupKey = "wordisland.save.v2.backup";

        public SaveData Data { get; private set; }
        public event Action Saved;

        public static SaveService Instance { get; private set; }

        public static SaveService Create()
        {
            Instance = new SaveService();
            Instance.Load();
            return Instance;
        }

        public void Load()
        {
            string json = PlayerPrefs.GetString(Key, string.Empty);
            if (string.IsNullOrEmpty(json))
            {
                var backup = PlayerPrefs.GetString(BackupKey, string.Empty);
                if (!string.IsNullOrEmpty(backup)) json = backup;
            }

            Data = null;
            if (!string.IsNullOrEmpty(json))
            {
                try { Data = JsonUtility.FromJson<SaveData>(json); }
                catch (Exception e) { Debug.LogWarning("[Save] Corrupt save, starting fresh: " + e.Message); }
            }

            if (Data == null) Data = NewSave();
            if (Data.levels == null) Data.levels = new System.Collections.Generic.List<LevelRecord>();
            if (Data.postcards == null) Data.postcards = new System.Collections.Generic.List<string>();
            if (Data.frames == null) Data.frames = new System.Collections.Generic.List<string>();
            if (Data.settings == null) Data.settings = new SettingsData();
            if (Data.stats == null) Data.stats = new StatsData();
            if (string.IsNullOrEmpty(Data.createdAt)) Data.createdAt = DateTime.UtcNow.ToString("o");

            ApplySettings();
        }

        static SaveData NewSave()
        {
            var data = new SaveData
            {
                version = 1,
                coins = 100,
                createdAt = DateTime.UtcNow.ToString("o"),
                updatedAt = DateTime.UtcNow.ToString("o")
            };
            return data;
        }

        public void Save()
        {
            if (Data == null) return;
            Data.updatedAt = DateTime.UtcNow.ToString("o");
            string json = JsonUtility.ToJson(Data);
            string previous = PlayerPrefs.GetString(Key, string.Empty);
            if (!string.IsNullOrEmpty(previous) && previous != json)
                PlayerPrefs.SetString(BackupKey, previous);
            PlayerPrefs.SetString(Key, json);
            PlayerPrefs.Save();
            CrazyGamesSdk.SaveCloud(json);
            Saved?.Invoke();
        }

        void ApplySettings()
        {
            Settings.MusicVolume = Data.settings.music;
            Settings.SfxVolume = Data.settings.sfx;
            Settings.Muted = Data.settings.muted;
            Settings.ReducedMotion = Data.settings.reducedMotion;
            Settings.TextScale = Mathf.Clamp(Data.settings.textScale <= 0f ? 1f : Data.settings.textScale, 1f, 1.3f);
            Settings.Language = string.IsNullOrEmpty(Data.settings.language) ? "en" : Data.settings.language;
            Settings.ShowTutorial = Data.settings.tutorial;
            Settings.Apply();
        }

        public void PushSettings()
        {
            Data.settings.music = Settings.MusicVolume;
            Data.settings.sfx = Settings.SfxVolume;
            Data.settings.muted = Settings.Muted;
            Data.settings.reducedMotion = Settings.ReducedMotion;
            Data.settings.textScale = Settings.TextScale;
            Data.settings.language = Settings.Language;
            Data.settings.tutorial = Settings.ShowTutorial;
            ApplySettings();
            Save();
        }

        // ---- economy -------------------------------------------------------

        public int Coins => Data.coins;
        public int Stars => Data.TotalStars;
        public bool HasPostcard(string id) => Data != null && Data.HasPostcard(id);

        public void AddCoins(int amount)
        {
            if (amount == 0) return;
            Data.coins = Mathf.Max(0, Data.coins + amount);
            Save();
        }

        public bool SpendCoins(int amount)
        {
            if (amount <= 0) return true;
            if (Data.coins < amount) return false;
            Data.coins -= amount;
            Save();
            return true;
        }

        // ---- progression ---------------------------------------------------

        public int StarsFor(int levelId)
        {
            var record = Data.GetLevel(levelId);
            return record != null ? record.stars : 0;
        }

        public bool IsLevelCompleted(int levelId)
        {
            var record = Data.GetLevel(levelId);
            return record != null && record.completed;
        }

        /// <summary>Applies a level result, keeping the best stars and best time.</summary>
        public void RecordLevelResult(int levelId, int stars, float time, int coinsEarned)
        {
            var record = Data.EnsureLevel(levelId);
            bool firstClear = !record.completed;

            if (stars > record.stars) record.stars = stars;
            if (record.bestTime <= 0f || time < record.bestTime) record.bestTime = time;
            if (!record.completed)
            {
                record.completed = true;
                Data.stats.levelsCompleted++;
            }

            Data.coins = Mathf.Max(0, Data.coins + coinsEarned);
            Data.stats.totalTime += Mathf.RoundToInt(time);
            if (firstClear) Data.stats.levelsCompleted = Mathf.Max(Data.stats.levelsCompleted, 1);
            Save();
        }

        public int CompletedLevels
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Data.levels.Count; i++)
                    if (Data.levels[i].completed) count++;
                return count;
            }
        }

        public void AddPostcard(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (Data.HasPostcard(id)) return;
            Data.AddPostcard(id);
            Save();
        }

        // ---- cloud seam ----------------------------------------------------

        public string Serialize() => Data != null ? JsonUtility.ToJson(Data) : "{}";

        /// <summary>Max-merge, as specified in the GDD: best stars, most coins, union of postcards.</summary>
        public void MergeCloud(string cloudJson)
        {
            if (string.IsNullOrEmpty(cloudJson)) return;
            SaveData cloud = null;
            try { cloud = JsonUtility.FromJson<SaveData>(cloudJson); }
            catch { return; }
            if (cloud == null) return;

            if (cloud.coins > Data.coins) Data.coins = cloud.coins;

            foreach (var remote in cloud.levels)
            {
                if (remote == null) continue;
                var local = Data.EnsureLevel(remote.id);
                if (remote.stars > local.stars) local.stars = remote.stars;
                if (remote.completed) local.completed = true;
                if (local.bestTime <= 0f || (remote.bestTime > 0f && remote.bestTime < local.bestTime))
                    local.bestTime = remote.bestTime;
            }

            foreach (var card in cloud.postcards)
                Data.AddPostcard(card);

            if (cloud.frames != null)
            {
                if (Data.frames == null) Data.frames = new System.Collections.Generic.List<string>();
                foreach (var frame in cloud.frames)
                    if (!Data.frames.Contains(frame)) Data.frames.Add(frame);
            }

            if (cloud.loginStreak > Data.loginStreak) Data.loginStreak = cloud.loginStreak;
            if (string.CompareOrdinal(cloud.lastLoginDate, Data.lastLoginDate) > 0)
                Data.lastLoginDate = cloud.lastLoginDate;

            if (cloud.dailyStreak > Data.dailyStreak) Data.dailyStreak = cloud.dailyStreak;
            if (string.CompareOrdinal(cloud.lastDailyDate, Data.lastDailyDate) > 0)
            {
                Data.lastDailyDate = cloud.lastDailyDate;
                Data.lastDailyCompleted = cloud.lastDailyCompleted;
            }

            Data.stats.levelsCompleted = Mathf.Max(Data.stats.levelsCompleted, cloud.stats.levelsCompleted);
            Data.stats.totalWords = Mathf.Max(Data.stats.totalWords, cloud.stats.totalWords);
            Data.stats.totalBonusWords = Mathf.Max(Data.stats.totalBonusWords, cloud.stats.totalBonusWords);
            Data.stats.totalHints = Mathf.Max(Data.stats.totalHints, cloud.stats.totalHints);
            Save();
        }

        public void ResetAll()
        {
            Data = NewSave();
            ApplySettings();
            Save();
        }
    }
}
