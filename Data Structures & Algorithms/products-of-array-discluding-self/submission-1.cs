public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        var result = new int[n];

        int  l = 1, r =1;
        
        for(int i = 0; i< n; i++)
        {
            result[i] = l;
            l *=nums[i];
        }
        
        for (int i = n -1; i>=0 ; i--){
            result[i] = result[i] * r;
            r *= nums[i];
        }

        return result;
    }
}
