using System.Text;
using UnityEditor;
using UnityEngine;

namespace WordIsland.EditorTools
{
    /// <summary>
    /// Implements the content checks from GDD Appendix C across all 100 levels.
    /// Run from the menu or from the command line; a batch run exits non-zero on failure.
    /// </summary>
    public static class ContentValidator
    {
        [MenuItem("Word Island/Validate Content")]
        public static void ValidateMenu()
        {
            Run(true);
        }

        public static void ValidateBatch()
        {
            bool ok = Run(true);
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        public static bool Run(bool log)
        {
            var repo = LevelRepository.Load();
            var dict = WordDictionary.Load();
            var report = new StringBuilder();
            int errors = 0;

            if (repo.Levels.Count != 100)
            {
                report.AppendLine("ERROR expected 100 levels, found " + repo.Levels.Count);
                errors++;
            }

            foreach (var level in repo.Levels)
            {
                if (level.Targets.Length == 0) { Fail(report, level, "no target words"); errors++; continue; }
                if (level.Targets.Length != level.Pieces.Length)
                {
                    Fail(report, level, "piece count " + level.Pieces.Length + " != word count " + level.Targets.Length);
                    errors++;
                }

                var seen = new System.Collections.Generic.HashSet<string>();
                foreach (var word in level.Targets)
                {
                    if (!seen.Add(word)) { Fail(report, level, "duplicate target " + word); errors++; }
                    if (!dict.Contains(word.ToLowerInvariant())) { Fail(report, level, "target not in dictionary: " + word); errors++; }
                    if (!CanForm(word, level.Bank)) { Fail(report, level, "target not formable from bank: " + word); errors++; }
                    if (word.Length < 3 || word.Length > 8) { Fail(report, level, "target length out of range: " + word); errors++; }
                }

                if (level.Bank.Length < 3 || level.Bank.Length > 16)
                {
                    Fail(report, level, "bank size " + level.Bank.Length + " outside 3-16");
                    errors++;
                }

                foreach (var piece in level.Pieces)
                {
                    if (!Pieces.Has(piece)) { Fail(report, level, "unknown piece id: " + piece); errors++; }
                }

                if (level.ParTime <= 0f) { Fail(report, level, "par time not set"); errors++; }
                if (ThemeMissing(level.IslandId)) { Fail(report, level, "unknown island: " + level.IslandId); errors++; }

                // Onboarding rules from GDD 5.8 and 6.5, checked on every level so a
                // future content edit cannot quietly break the first five minutes.
                if (level.Id <= 3 && level.Tutorial != level.Id)
                {
                    Fail(report, level, "tutorial step should be " + level.Id);
                    errors++;
                }
                if (level.Id <= 5)
                {
                    if (level.FirstWord.Length > 5)
                    {
                        Fail(report, level, "first word too long for onboarding: " + level.FirstWord);
                        errors++;
                    }
                    if (level.Targets.Length > 3)
                    {
                        Fail(report, level, "onboarding level has too many words");
                        errors++;
                    }
                }
                if (level.Id == 1 && level.Bank.Length > 8)
                {
                    Fail(report, level, "level 1 tray should be 8 tiles or fewer, found " + level.Bank.Length);
                    errors++;
                }

                foreach (var bonus in level.Bonus)
                {
                    if (!CanForm(bonus, level.Bank)) { Fail(report, level, "bonus not formable: " + bonus); errors++; }
                    if (seen.Contains(bonus)) { Fail(report, level, "bonus duplicates a target: " + bonus); errors++; }
                }
            }

            if (log)
            {
                if (errors == 0) Debug.Log("[Validator] All content checks passed for " + repo.Levels.Count + " levels.");
                else Debug.LogError("[Validator] " + errors + " problems:\n" + report);
            }

            return errors == 0;
        }

        static bool ThemeMissing(string islandId)
        {
            foreach (var theme in Themes.All)
                if (theme.Id == islandId) return false;
            return true;
        }

        static void Fail(StringBuilder report, LevelDefinition level, string message)
        {
            report.AppendLine("level " + level.Id + ": " + message);
        }

        /// <summary>True when the word can be spelled from the tray, respecting letter multiplicity.</summary>
        public static bool CanForm(string word, string bank)
        {
            var counts = new int[26];
            foreach (char ch in bank)
            {
                int idx = char.ToLowerInvariant(ch) - 'a';
                if (idx >= 0 && idx < 26) counts[idx]++;
            }
            foreach (char ch in word)
            {
                int idx = char.ToLowerInvariant(ch) - 'a';
                if (idx < 0 || idx >= 26) return false;
                if (--counts[idx] < 0) return false;
            }
            return true;
        }
    }
}
