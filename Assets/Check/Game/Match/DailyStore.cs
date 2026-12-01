using System;
using Check.Core;
using UnityEngine;

namespace Check.Game.Match
{
    /// <summary>Série quotidienne (<see cref="DailyLog"/>) gardée dans PlayerPrefs (JSON).</summary>
    public static class DailyStore
    {
        const string Key = "check.daily";

        public static DailyLog Load()
        {
            try
            {
                string json = PlayerPrefs.GetString(Key, "");
                if (!string.IsNullOrEmpty(json))
                {
                    var log = JsonUtility.FromJson<DailyLog>(json);
                    if (log != null) return log;
                }
            }
            catch (Exception e) { Debug.LogWarning("[Check] Série quotidienne illisible : " + e.Message); }
            return new DailyLog();
        }

        public static void Save(DailyLog log)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(log));
            PlayerPrefs.Save();
        }
    }
}
