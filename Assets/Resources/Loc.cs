using System;
using System.Collections.Generic;
using UnityEngine;

public static class Loc
{
    public static event Action OnLanguageChanged;
    private static Dictionary<string, string> table;

    public static string Language => PlayerPrefs.GetString("lang", "ru");

    public static void SetLanguage(string lang)
    {
        PlayerPrefs.SetString("lang", lang);
        PlayerPrefs.Save();
        Load();
        OnLanguageChanged?.Invoke();
    }

    private static void Load()
    {
        table = new Dictionary<string, string>();
        if (Language == "ru") return;                    // русский берём из ассетов

        TextAsset file = Resources.Load<TextAsset>("Localization_" + Language);
        if (file == null) return;
        foreach (string line in file.text.Split('\n'))
        {
            string[] parts = line.TrimEnd('\r').Split('\t');
            if (parts.Length >= 2) table[parts[0]] = parts[1].Replace("\\n", "\n");
        }
    }

    public static string Get(string key, string fallback)
    {
        if (table == null) Load();
        return table.TryGetValue(key, out string v) ? v : fallback;
    }
}