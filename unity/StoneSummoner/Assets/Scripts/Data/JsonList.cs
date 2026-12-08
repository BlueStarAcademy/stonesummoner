using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace StoneSummoner.Data
{
    /// <summary>
    /// Tiny helper: Unity JsonUtility cannot parse top-level arrays; we wrap or extract objects.
    /// </summary>
    public static class JsonList
    {
        public static List<T> FromWrappedArray<T>(string json, string arrayField)
        {
            var list = new List<T>();
            if (string.IsNullOrEmpty(json)) return list;

            // Prefer JsonUtility on wrapper type when possible — caller handles that.
            // Fallback: split object blobs inside the named array.
            var key = $"\"{arrayField}\"";
            var idx = json.IndexOf(key, StringComparison.Ordinal);
            if (idx < 0) return list;
            var bracket = json.IndexOf('[', idx);
            if (bracket < 0) return list;
            var depth = 0;
            var start = -1;
            for (var i = bracket + 1; i < json.Length; i++)
            {
                var c = json[i];
                if (c == '{')
                {
                    if (depth == 0) start = i;
                    depth++;
                }
                else if (c == '}')
                {
                    depth--;
                    if (depth == 0 && start >= 0)
                    {
                        var blob = json.Substring(start, i - start + 1);
                        try
                        {
                            var item = JsonUtility.FromJson<T>(blob);
                            if (item != null) list.Add(item);
                        }
                        catch
                        {
                            /* skip bad blob */
                        }
                        start = -1;
                    }
                }
                else if (c == ']' && depth == 0) break;
            }
            return list;
        }
    }
}
