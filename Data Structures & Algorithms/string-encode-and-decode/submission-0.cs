public class Solution
{
    public string Encode(IList<string> strs)
    {
        var builder = new StringBuilder();

        foreach (var s in strs)
            builder.Append(s.Length).Append('#').Append(s);

        return builder.ToString();
    }

    public List<string> Decode(string s)
    {
        var len = s.Length;
        var result = new List<string>();

        var i = 0;
        while (i < len)
        {
            // Find the '#' delimiter marking the end of the length prefix.
            // Example: "5#hello" -> j points to '#'.
            var j = i;
            while (s[j] != '#') j++;

            // Parse the length prefix.
            // Example: "5#hello" -> length = 5.
            int length = int.Parse(s.AsSpan(i, j - i));

            // Skip the '#' delimiter and move to the beginning of the string.
            // Example: i moves from index 0 to index 2 in "5#hello".
            i = j + 1;

            // Extract exactly 'length' characters.
            // Example: length = 5 -> extract "hello".
            result.Add(s.Substring(i, length));

            // Move to the beginning of the next encoded string.
            // Example: after extracting "hello", i moves to the next prefix.
            i += length;
        }

        return result;
    }
}