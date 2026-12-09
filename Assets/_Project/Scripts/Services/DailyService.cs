using System;
using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Daily Word: one puzzle per local calendar day, deterministic per date,
    /// with the streak rewards from GDD 5.5.
    /// </summary>
    public static class DailyService
    {
        public static string TodayKey => DateTime.Now.ToString("yyyy-MM-dd");

        public static bool CompletedToday
        {
            get
            {
                var data = SaveService.Instance.Data;
                return data.lastDailyDate == TodayKey && data.lastDailyCompleted;
            }
        }

        public static int Streak => SaveService.Instance.Data.dailyStreak;

        public static int TodaysLevelId
        {
            get
            {
                int day = DateTime.Now.DayOfYear;
                var repo = LevelRepository.Instance;
                if (repo == null || repo.Levels.Count == 0) return 1;
                return (day * 7 + 13) % repo.Levels.Count + 1;
            }
        }

        public static bool IsActive { get; private set; }

        public static void StartDaily()
        {
            IsActive = true;
            Analytics.DailyStart(Streak);
            ScreenFlow.ShowLevel(TodaysLevelId);
        }

        public static int RewardForStreak(int streak)
        {
            int reward = StarRules.CoinDaily;
            if (streak == 7) reward += 150;
            else if (streak == 3) reward += 50;
            return reward;
        }

        public static int CompleteDaily()
        {
            var data = SaveService.Instance.Data;
            string today = TodayKey;
            int reward = 0;

            if (data.lastDailyDate == today && data.lastDailyCompleted) return 0;

            if (data.lastDailyDate == today)
            {
                // already counted the streak for today; just pay out
            }
            else
            {
                string yesterday = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                data.dailyStreak = data.lastDailyDate == yesterday ? data.dailyStreak + 1 : 1;
            }

            data.lastDailyDate = today;
            data.lastDailyCompleted = true;
            reward = RewardForStreak(data.dailyStreak);

            SaveService.Instance.AddCoins(reward);
            SaveService.Instance.AddPostcard("daily_" + ((data.dailyStreak - 1) % 10 + 1));
            SaveService.Instance.Save();

            Analytics.DailyComplete(data.dailyStreak, reward);
            IsActive = false;
            return reward;
        }

        public static void Cancel()
        {
            IsActive = false;
        }

        public static string StreakSummary()
        {
            int streak = Streak;
            if (streak <= 0) return "Start a streak today";
            return streak + " day streak";
        }

        public static string NextStreakReward()
        {
            int streak = Streak;
            if (streak < 3) return "3 days: +50 coins";
            if (streak < 7) return "7 days: +150 coins";
            return "30 days: island decoration";
        }
    }
}
