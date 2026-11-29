public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
     var map = new Dictionary<string, List<string>>();
        Span<int> counts = stackalloc int[26];
        foreach (var s in strs)
        {
            counts.Clear();
            foreach (var ch in s)
                counts[ch - 'a']++;

            var key = BuildKey(counts);
            if (!map.TryGetValue(key, out var group))
            {
                group = [];
                map[key] = group;
            }
            group.Add(s);
        }

        return map.Values.Select(g => g).ToList();
    }

    private static string BuildKey(ReadOnlySpan<int> counts)
    {
        var sb = new StringBuilder(26 * 2);
        for (int i = 0; i < counts.Length; i++)
        {
            sb.Append('#');
            sb.Append(counts[i]);
        }
        return sb.ToString();
    }
}
