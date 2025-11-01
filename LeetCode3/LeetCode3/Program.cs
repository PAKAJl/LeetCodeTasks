
Console.WriteLine(Solution.LengthOfLongestSubstring("aab"));
public static class Solution {
    public static int LengthOfLongestSubstring(string s)
    {
        int maxChatCount = 0;
        string currentWord = "";
        foreach (char c in s)
        {
            while (currentWord.Contains(c))
            {
                currentWord = currentWord.Remove(0,1);
            }
            currentWord += c;
            maxChatCount =  Math.Max(maxChatCount, currentWord.Length);
        }
        return maxChatCount;
    }
}