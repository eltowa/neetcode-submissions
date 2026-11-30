public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int n = nums.Length;
        var result = new int[n];
        // init value =1 since it was a product
        result[0] =1;
        // enumerate from 1
        for(int i = 1; i< n; i++)
            result[i] = result[i-1] * nums[i-1];
        
        var s = 1;
        for (int i = n -1; i>=0 ; i--){
            result[i] = result [i] * s;
            s = s* nums[i];
        }

        return result;
    }
}
