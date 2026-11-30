public class Solution {
    public int LongestConsecutive(int[] nums) {
        var s = new HashSet<int>(nums);
        var l = 0;
        foreach(var n in nums){
            // Check: if the n - 1 exiting
            if(!s.Contains(n -1)){
                var count = 1;
                while (s.Contains(n + count))
                {
                    count++;
                }

                l = System.Math.Max(l, count);
            }
        } 
        return l;     
    }
}
