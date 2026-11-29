public class Solution {
    public bool hasDuplicate(int[] nums) {
         var dic = new HashSet<int>(nums.Length);
        foreach (int n in nums){
            if(!dic.Add(n))
                return true;
        }
        return false;
    }
}