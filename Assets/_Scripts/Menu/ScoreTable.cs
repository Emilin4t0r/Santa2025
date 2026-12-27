using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

/// <summary>The best scores, best first. Saved in PlayerPrefs as JSON.</summary>
[Serializable]
public class ScoreTable
{
    const string Key = "scoreboard";
    // Used before scores were saved as JSON: "name;score;name;score;"
    const string LegacyKey = "LeaderBoards";

    [Serializable]
    public class Entry
    {
        public string name;
        public float score;
    }

    [SerializeField] List<Entry> entries = new();

    public IReadOnlyList<Entry> Entries => entries;

    /// <summary>Whether a score is good enough for a table of this size.</summary>
    public bool Accepts(float score, int maxEntries) =>
        entries.Count < maxEntries || score >= entries[^1].score;

    public void Add(string name, float score, int maxEntries)
    {
        // Behind everybody with the same score, because they were first
        int index = entries.FindIndex(e => e.score < score);
        entries.Insert(index < 0 ? entries.Count : index, new Entry { name = name, score = score });
        if (entries.Count > maxEntries) entries.RemoveRange(maxEntries, entries.Count - maxEntries);
    }

    public void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }

    public static ScoreTable Load() =>
        PlayerPrefs.HasKey(Key)
            ? JsonUtility.FromJson<ScoreTable>(PlayerPrefs.GetString(Key)) ?? new ScoreTable()
            : ParseLegacy(PlayerPrefs.GetString(LegacyKey, ""));

    public static ScoreTable ParseLegacy(string text)
    {
        var table = new ScoreTable();
        string[] parts = text.Split(';');
        for (int i = 0; i + 1 < parts.Length; i += 2)
        {
            // Was written with the decimal separator of the system
            if (float.TryParse(parts[i + 1].Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out float score))
                table.Add(parts[i], score, int.MaxValue);
        }
        return table;
    }
}
