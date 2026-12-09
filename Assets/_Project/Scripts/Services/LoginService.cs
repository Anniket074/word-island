using System;
using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Seven-day login calendar from GDD 9.1. Rewards are claimed once per local day;
    /// missing a day restarts the week at day one, and day seven grants a postcard frame.
    /// </summary>
    public static class LoginService
    {
        public static readonly int[] Rewards = { 25, 30, 40, 50, 60, 75, 150 };
        public const int Days = 7;
        public const string FrameReward = "frame_gold";

        static string Today => DateTime.Now.ToString("yyyy-MM-dd");
        static string Yesterday => DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

        public static int Streak
        {
            get
            {
                var data = SaveService.Instance.Data;
                // A missed day clears the week without touching the stored value.
                if (!string.IsNullOrEmpty(data.lastLoginDate) && data.lastLoginDate != Today && data.lastLoginDate != Yesterday)
                    return 0;
                return Mathf.Clamp(data.loginStreak, 0, Days);
            }
        }

        public static bool CanClaimToday => SaveService.Instance.Data.lastLoginDate != Today;

        /// <summary>The day number (1-7) that today's claim would grant.</summary>
        public static int NextDay
        {
            get
            {
                int next = Streak + 1;
                if (next > Days) next = 1;
                return next;
            }
        }

        public static int NextReward => Rewards[NextDay - 1];

        /// <summary>Claims today's gift. Returns the coins granted, or 0 when already claimed.</summary>
        public static int Claim()
        {
            var data = SaveService.Instance.Data;
            if (data.lastLoginDate == Today) return 0;

            int day = NextDay;
            int coins = Rewards[day - 1];

            data.loginStreak = day;
            data.lastLoginDate = Today;

            SaveService.Instance.AddCoins(coins);
            if (day == Days) UnlockFrame();
            SaveService.Instance.Save();

            Analytics.SettingsChange("login_day", day.ToString());
            return coins;
        }

        static void UnlockFrame()
        {
            var data = SaveService.Instance.Data;
            if (data.frames == null) data.frames = new System.Collections.Generic.List<string>();
            if (!data.frames.Contains(FrameReward)) data.frames.Add(FrameReward);
            SaveService.Instance.AddPostcard("frame_gold");
        }

        public static bool HasFrame(string id)
        {
            var data = SaveService.Instance.Data;
            return data.frames != null && data.frames.Contains(id);
        }

        /// <summary>Day state for the calendar UI: 0 = future, 1 = claimed, 2 = today.</summary>
        public static int StateForDay(int day)
        {
            int streak = Streak;
            bool claimable = CanClaimToday;

            if (claimable)
            {
                int today = NextDay;
                if (day < today || (today == 1 && day > 1 && streak == Days)) return 1;
                if (day == today) return 2;
                return 0;
            }

            return day <= streak ? 1 : 0;
        }

        public static string RemainingText()
        {
            if (CanClaimToday) return "Today's gift is ready.";
            return "Come back tomorrow at midnight.";
        }
    }
}
