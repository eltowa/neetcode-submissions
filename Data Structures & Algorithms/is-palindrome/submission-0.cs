public class Solution
{
    public bool IsPalindrome(string s)
    {
        int l = 0;
        int r = s.Length - 1;

        while (l < r)
        {
            // Skip non-alphanumeric characters from the left.
            if (!char.IsLetterOrDigit(s[l]))
            {
                l++;
                continue;
            }

            // Skip non-alphanumeric characters from the right.
            if (!char.IsLetterOrDigit(s[r]))
            {
                r--;
                continue;
            }

            // Compare characters ignoring case.
            if (char.ToLower(s[l]) != char.ToLower(s[r]))
                return false;

            // Move both pointers inward.
            l++;
            r--;
        }

        return true;
    }
}