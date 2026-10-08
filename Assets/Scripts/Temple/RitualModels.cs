using System;

namespace AITemple
{
    [Serializable]
    public class RitualRecord
    {
        public string offering;
        public string prayer;
        public string verdict;
        public int survivalChance;
        public string title;
        public string blessing;
        public string timestampUtc;
    }

    [Serializable]
    public class RitualHistory
    {
        public RitualRecord[] records = Array.Empty<RitualRecord>();
    }

    [Serializable]
    public class RitualRequest
    {
        public string offering;
        public string prayer;
        public RitualRecord[] history;
    }

    [Serializable]
    public class RitualJudgment
    {
        public string verdict;
        public int survivalChance;
        public string title;
        public string blessing;
    }
}
