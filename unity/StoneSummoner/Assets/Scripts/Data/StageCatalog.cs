using System;
using System.Collections.Generic;
using UnityEngine;

namespace StoneSummoner.Data
{
    [Serializable]
    public sealed class StageDefDto
    {
        public string id;
        public string name;
        public string area;
        public int map;
        public int stage;
        public int energy;
        public int boardSize;
        public string[] enemies;
        public int enemyLevel;
        public string battleBg;
    }

    [Serializable]
    sealed class StageFile
    {
        public StageDefDto[] stages;
    }

    public static class StageCatalog
    {
        static List<StageDefDto> all;
        static bool loaded;

        public static IReadOnlyList<StageDefDto> All
        {
            get
            {
                Ensure();
                return all;
            }
        }

        public static void Ensure()
        {
            if (loaded) return;
            loaded = true;
            all = new List<StageDefDto>();
            var ta = Resources.Load<TextAsset>("Data/stages");
            if (ta == null)
            {
                Debug.LogWarning("StageCatalog: Resources/Data/stages.json missing");
                return;
            }
            all.AddRange(JsonList.FromWrappedArray<StageDefDto>(ta.text, "stages"));
        }

        public static StageDefDto Get(string id)
        {
            Ensure();
            foreach (var s in all)
                if (s.id == id) return s;
            return all.Count > 0 ? all[0] : null;
        }

        public static List<StageDefDto> ForMap(int map)
        {
            Ensure();
            var list = new List<StageDefDto>();
            foreach (var s in all)
                if (s.map == map) list.Add(s);
            return list;
        }
    }
}
