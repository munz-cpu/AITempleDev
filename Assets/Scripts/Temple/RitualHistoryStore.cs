using System;
using System.IO;
using UnityEngine;

namespace AITemple
{
    public sealed class RitualHistoryStore
    {
        private readonly string path = Path.Combine(Application.persistentDataPath, "ritual-history.json");
        private const int MaxRecords = 20;

        public RitualRecord[] Load()
        {
            if (!File.Exists(path)) return Array.Empty<RitualRecord>();
            try
            {
                var data = JsonUtility.FromJson<RitualHistory>(File.ReadAllText(path));
                return data?.records ?? Array.Empty<RitualRecord>();
            }
            catch (Exception error)
            {
                Debug.LogWarning($"Could not read ritual history: {error.Message}");
                return Array.Empty<RitualRecord>();
            }
        }

        public void Append(RitualRecord record)
        {
            var old = Load();
            var keep = Math.Min(old.Length, MaxRecords - 1);
            var next = new RitualRecord[keep + 1];
            Array.Copy(old, old.Length - keep, next, 0, keep);
            next[keep] = record;
            File.WriteAllText(path, JsonUtility.ToJson(new RitualHistory { records = next }, true));
        }
    }
}
