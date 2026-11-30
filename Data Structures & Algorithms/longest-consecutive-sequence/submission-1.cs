public class Solution {
    public int LongestConsecutive(int[] nums) {
        var s = new HashSet<int>(nums);
        var l = 0;
        foreach(var n in nums){
            // Check: if the n - 1 exiting
            if(!s.Contains(n -1)){
                var current = n;
                var max = 1;
                while (s.Contains(current + 1))
                {
                    current++;
                    max++;
                }

                l = System.Math.Max(l, max);
            }
        } 
        return l;     
    }
}
