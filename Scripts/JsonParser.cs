using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq; // Install Newtonsoft.Json via Unity Package Manager

public static class JsonParser
{
    // Converts nested dictionary into flat parent-child map
    public static Dictionary<string, List<string>> ParseRelations(JObject relations)
    {
        var map = new Dictionary<string, List<string>>();
        foreach (var kvp in relations)
        {
            string parent = kvp.Key;
            map[parent] = new List<string>();

            JObject children = kvp.Value as JObject;
            if (children != null)
            {
                foreach (var childKvp in children)
                {
                    map[parent].Add(childKvp.Key);
                }

                // Recursively parse children
                foreach (var childKvp in children)
                {
                    if (childKvp.Value is JObject nested)
                    {
                        var nestedMap = ParseRelations(new JObject { { childKvp.Key, nested } });
                        foreach (var n in nestedMap)
                            map[n.Key] = n.Value;
                    }
                }
            }
        }
        return map;
    }

    public static List<KeywordData> ParseKeywords(JArray keywords)
    {
        var list = new List<KeywordData>();
        foreach (var k in keywords)
        {
            list.Add(new KeywordData
            {
                term = k["term"].ToString(),
                definition = k["definition"].ToString(),
                example = k["example"].ToString()
            });
        }
        return list;
    }
}
