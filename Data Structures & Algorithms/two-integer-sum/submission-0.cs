public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int n = nums.Length;
        var dic = new Dictionary<int, int>();
        for(int i = 0; i< n; i++){
            int c = target - nums[i];
            if(dic.ContainsKey(c)){
                return new int[]{dic[c], i};
            }
            dic[nums[i]] = i;
        }

        return new int[]{};
    }
}