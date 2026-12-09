using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace WordIsland
{
    /// <summary>Immutable level content, parsed from the shipped level table.</summary>
    public class LevelDefinition
    {
        public int Id;
        public string IslandId;
        public int Number;
        public string[] Targets = Array.Empty<string>();
        public string[] Bonus = Array.Empty<string>();
        public string[] Pieces = Array.Empty<string>();
        public int Tutorial;
        public int Decoys;
        public string Bank = string.Empty;
        public float ParTime;

        public string FirstWord => Targets.Length > 0 ? Targets[0] : string.Empty;

        public int MaxWordLength
        {
            get
            {
                int max = 3;
                for (int i = 0; i < Targets.Length; i++) max = Mathf.Max(max, Targets[i].Length);
                return max;
            }
        }

        public char[] BankLetters => Bank.ToCharArray();
    }

    /// <summary>
    /// Loads the level table and builds each level's letter bank.
    /// Bank rule: the union of the target letters (with multiplicity) plus decoys, capped at 12 tiles.
    /// </summary>
    public class LevelRepository
    {
        public static LevelRepository Instance { get; private set; }

        readonly List<LevelDefinition> _levels = new List<LevelDefinition>();
        public IReadOnlyList<LevelDefinition> Levels => _levels;

        static readonly string[] DecoyPool =
        {
            "e", "r", "s", "t", "a", "n", "l", "o", "i", "d", "u", "c", "m", "p", "h", "b", "g", "f", "y", "w", "k", "v"
        };

        public static LevelRepository Load()
        {
            var repo = new LevelRepository();
            repo.Parse();
            Instance = repo;
            return repo;
        }

        void Parse()
        {
            var asset = Resources.Load<TextAsset>("Data/levels");
            if (asset == null)
            {
                Debug.LogError("[Levels] Resources/Data/levels.txt is missing.");
                return;
            }

            var lines = asset.text.Replace("\r", string.Empty).Split('\n');
            foreach (var raw in lines)
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                var cols = line.Split('\t');
                if (cols.Length < 6) continue;

                var level = new LevelDefinition
                {
                    Id = int.Parse(cols[0]),
                    IslandId = cols[1].Trim(),
                    Targets = SplitList(cols[2]),
                    Bonus = SplitList(cols[3]),
                    Pieces = SplitListRaw(cols[4]),
                    Tutorial = int.Parse(cols[5].Trim())
                };

                level.Number = level.Id;
                level.Decoys = DecoyCountFor(level.Id);
                level.ParTime = ParTimeFor(level.Targets.Length);
                level.Bank = BuildBank(level.Targets, level.Decoys, level.Id);
                level.Pieces = FillPieces(level.IslandId, level.Targets, level.Pieces, level.Id);
                _levels.Add(level);
            }

            _levels.Sort((a, b) => a.Id.CompareTo(b.Id));
            Debug.Log("[Levels] Loaded " + _levels.Count + " levels.");
        }

        static string[] SplitList(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return Array.Empty<string>();
            var parts = value.Split(',');
            var list = new List<string>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i].Trim().ToUpperInvariant();
                if (p.Length > 0) list.Add(p);
            }
            return list.ToArray();
        }

        static string[] SplitListRaw(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return Array.Empty<string>();
            var parts = value.Split(',');
            var list = new List<string>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i].Trim();
                if (p.Length > 0) list.Add(p);
            }
            return list.ToArray();
        }

        static readonly string[] CozyFillers = { "FOL_Tree_Round", "FOL_Bush_A", "ROC_Rock_A", "FOL_Flower_A", "FOL_Grass_A" };
        static readonly string[] DinoFillers = { "FOL_Fern", "FOL_Vine", "ROC_Rock_B", "FOL_Bush_A", "ROC_Rock_A" };
        static readonly string[] SpaceFillers = { "PRP_Oxygen_Tank", "ENV_Path_Stone", "PRP_Crate", "ROC_Rock_B", "PRP_Laser" };
        static readonly string[] CandyFillers = { "PRP_Lollipop", "PRP_Cookie", "PRP_Donut", "PRP_Balloon", "FOL_Flower_A" };
        static readonly string[] PirateFillers = { "PRP_Barrel", "PRP_Crate", "ROC_Rock_A", "PRP_Cannonball", "FOL_Tree_Palm" };

        static string[] FillerPool(string islandId)
        {
            switch (islandId)
            {
                case "dino": return DinoFillers;
                case "space": return SpaceFillers;
                case "candy": return CandyFillers;
                case "pirate": return PirateFillers;
                default: return CozyFillers;
            }
        }

        /// <summary>
        /// Appendix A names one hero piece per level. Multi-word levels get small dressing pieces
        /// for the earlier words so every word still builds something, with the hero piece last.
        /// </summary>
        static string[] FillPieces(string islandId, string[] targets, string[] pieces, int levelId)
        {
            if (pieces.Length >= targets.Length) return pieces;

            var pool = FillerPool(islandId);
            var result = new string[targets.Length];
            int missing = targets.Length - pieces.Length;

            for (int i = 0; i < missing; i++)
            {
                // In the tutorial band every word should pop something recognisable.
                result[i] = levelId <= 5 ? pieces[pieces.Length - 1] : pool[(levelId + i) % pool.Length];
            }
            for (int i = 0; i < pieces.Length; i++)
                result[missing + i] = pieces[i];

            return result;
        }

        /// <summary>Par time from GDD 5.7: words x 20 s + 10 s, rounded to 5 s.</summary>
        public static float ParTimeFor(int wordCount)
        {
            float raw = wordCount * 20f + 10f;
            return Mathf.Round(raw / 5f) * 5f;
        }

        /// <summary>Decoy letters allowed per band, from GDD 5.7.</summary>
        public static int DecoyCountFor(int levelId)
        {
            if (levelId <= 5) return 0;
            if (levelId <= 10) return 1;
            if (levelId <= 20) return 2;
            if (levelId <= 40) return 3;
            if (levelId <= 60) return 3;
            if (levelId <= 80) return 4;
            return 4;
        }

        public static string BuildBank(string[] targets, int decoys, int seed)
        {
            var counts = new int[26];
            int total = 0;
            foreach (var word in targets)
            {
                foreach (char ch in word)
                {
                    int idx = char.ToLowerInvariant(ch) - 'a';
                    if (idx < 0 || idx >= 26) continue;
                    counts[idx]++;
                    total++;
                }
            }

            int room = Mathf.Max(0, 12 - total);
            int add = Mathf.Min(decoys, room);

            var rnd = new System.Random(seed * 7919 + 13);
            int guard = 0;
            while (add > 0 && guard++ < 200)
            {
                string candidate = DecoyPool[rnd.Next(DecoyPool.Length)];
                char ch = candidate[0];
                int idx = ch - 'a';
                if (counts[idx] >= 3) continue;
                counts[idx]++;
                add--;
            }

            var sb = new StringBuilder(14);
            for (int i = 0; i < 26; i++)
                for (int c = 0; c < counts[i]; c++)
                    sb.Append((char)('a' + i));

            return Shuffle(sb.ToString(), new System.Random(seed * 104729 + 7));
        }

        public static string Shuffle(string letters, System.Random rnd)
        {
            var arr = letters.ToCharArray();
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
            return new string(arr);
        }

        public LevelDefinition ById(int id)
        {
            for (int i = 0; i < _levels.Count; i++)
                if (_levels[i].Id == id) return _levels[i];
            return null;
        }

        public List<LevelDefinition> ByIsland(string islandId)
        {
            var list = new List<LevelDefinition>();
            for (int i = 0; i < _levels.Count; i++)
                if (_levels[i].IslandId == islandId) list.Add(_levels[i]);
            return list;
        }

        public LevelDefinition Next(int id)
        {
            int index = _levels.FindIndex(l => l.Id == id);
            if (index < 0 || index + 1 >= _levels.Count) return null;
            return _levels[index + 1];
        }

        /// <summary>Only returns text without side effects; used by the save/init flow.</summary>
        public string DebugSummary()
        {
            var sb = new StringBuilder();
            foreach (var l in _levels) sb.Append(l.Id).Append(' ').Append(l.IslandId).Append(" bank=").Append(l.Bank).Append('\n');
            return sb.ToString();
        }
    }

    /// <summary>Star and coin maths, kept in one place so the numbers can be tested.</summary>
    public static class StarRules
    {
        public const int CoinLevelComplete = 10;
        public const int CoinFirstClear = 20;
        public const int CoinThreeStars = 10;
        public const int CoinBonusWord = 5;
        public const int CoinDaily = 25;

        public const int CostHint = 25;
        public const int CostShuffle = 10;
        public const int CostExtraLetter = 20;

        /// <summary>
        /// Deterministic star table:
        /// 1 star: two or more assists, or slower than 1.5x par.
        /// 2 stars: exactly one assist, or slower than par.
        /// 3 stars: no assists and at or under par.
        /// </summary>
        public static int Compute(int assists, float elapsed, float parTime)
        {
            bool tooSlow = parTime > 0f && elapsed > parTime * 1.5f;
            bool slow = parTime > 0f && elapsed > parTime;

            if (assists >= 2 || tooSlow) return 1;
            if (assists == 1 || slow) return 2;
            return 3;
        }

        public static int CoinsForLevel(int stars, bool firstClear)
        {
            int coins = CoinLevelComplete;
            if (firstClear) coins += CoinFirstClear;
            if (stars >= 3) coins += CoinThreeStars;
            return coins;
        }
    }
}
