using System.Collections.Generic;
using UnityEngine;

namespace WordIsland
{
    /// <summary>Dictionary used for bonus-word detection. Loaded once from Resources.</summary>
    public class WordDictionary
    {
        readonly HashSet<string> _words = new HashSet<string>();
        public static WordDictionary Instance { get; private set; }

        public int Count => _words.Count;

        public static WordDictionary Load()
        {
            var dict = new WordDictionary();
            var main = Resources.Load<TextAsset>("Data/words");
            if (main != null) dict.AddText(main.text);

            var extra = Resources.Load<TextAsset>("Data/words_extra");
            if (extra != null) dict.AddText(extra.text);

            Instance = dict;
            Debug.Log("[Dictionary] Loaded " + dict.Count + " words.");
            return dict;
        }

        void AddText(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            var lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string w = lines[i].Trim().ToLowerInvariant();
                if (w.Length >= 2) _words.Add(w);
            }
        }

        public bool Contains(string word)
        {
            if (string.IsNullOrEmpty(word)) return false;
            return _words.Contains(word.ToLowerInvariant());
        }
    }
}
