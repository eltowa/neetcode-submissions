public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
  const int offset = 10_000;
        const int size = 20_001;
        var counts = new int[size];

        int minVal = int.MaxValue;
        int maxVal = int.MinValue;
        foreach (var n in nums)
        {
            int idx = n + offset;
            counts[idx]++;
            if (n < minVal) minVal = n;
            if (n > maxVal) maxVal = n;
        }

        var buckets = new List<int>?[nums.Length + 1];
        var max_freq = 0;
        for (int val = minVal; val <= maxVal; val++)
        {
            int c = counts[val + offset];
            if (c == 0) continue;
            if (c > max_freq) max_freq = c;
            buckets[c] ??= [];
            buckets[c]!.Add(val);
        }

        var result = new List<int>(k);
        for (int c = max_freq; c >= 0 && result.Count < k; c--)
        {
            var bucket = buckets[c];
            if (bucket is null) continue;
            foreach (var num in bucket)
            {
                result.Add(num);
                if (result.Count == k) break;
            }
        }

        return [.. result];
        
    }
}
