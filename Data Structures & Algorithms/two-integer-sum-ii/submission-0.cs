public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int r  = numbers.Length - 1;
        int l = 0;
        while(l<r){
            var sum = numbers[l] + numbers[r];
            if(sum > target) r--;
            else if(sum < target) l ++;
            else return new int[]{l+1, r+1};
        }
     return Array.Empty<int>();
    }
}
