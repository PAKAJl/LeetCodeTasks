Solution.IsPalindrome(-121);
public static class Solution {
    public static bool IsPalindrome(int x) {
        char[] reversedNumberArr = x.ToString().ToCharArray();
        reversedNumberArr =  reversedNumberArr.Reverse().ToArray();
        string reversedNumber = new string(reversedNumberArr);
        if (reversedNumber == x.ToString())
        {
            return true;
        }
        return false;
    }
}