public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
         var n = numbers.Length;
        for (var i = 0; i < n - 1; i++)
        {
            var complement = target - numbers[i];
            var left = i + 1;
            var right = n - 1;

            while (left <= right)
            {
                var mid = left + (right - left) / 2;
                if (numbers[mid] == complement)
                {
                    return new[] { i + 1, mid + 1 }; // 1-indexed
                }
                else if (numbers[mid] < complement)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
        }

        // Should never reach here per problem guarantee
        return Array.Empty<int>();
    }
}
