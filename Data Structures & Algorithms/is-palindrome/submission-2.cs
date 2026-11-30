public class Solution
{
    public bool IsPalindrome(string s)
    {
        int l = 0;
        int r = s.Length - 1;
        s = s.ToLower();

        while (l < r)
        {
            // Skip non-alphanumeric characters from the left.
            while (!char.IsLetterOrDigit(s[l]) && l<r)
                l++;

            // Skip non-alphanumeric characters from the right.
            while (!char.IsLetterOrDigit(s[r]) && r > l)
                r--;

            // Compare characters ignoring case.
            if (s[l] != s[r])
                return false;

            // Move both pointers inward.
            l++;
            r--;
        }

        return true;
    }
}