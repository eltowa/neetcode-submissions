public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var dic = new Dictionary<int, int>();

        foreach(var n in nums){
            dic[n] = dic.TryGetValue(n, out var c)? c + 1: 1;
        }

       return dic
            .OrderByDescending(kv => kv.Value)
            .Take(k)
            .Select(kv => kv.Key)
            .ToArray();
        
    }
}
