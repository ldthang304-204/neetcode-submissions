public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        string prefix = strs[0];
        while (prefix.Length >= 0) {
            bool isCommonPrefix = true;
            for (int i = 0; i < strs.Length; i++) {
                //Note: Use StartWith instead of Contains to ensure the prefix of the string is checked
                if (!strs[i].StartsWith(prefix)) {
                    isCommonPrefix = false;
                    break;
                }
            }
            if (isCommonPrefix) return prefix;
            prefix = prefix.Remove(prefix.Length - 1, 1);
        }
        return prefix;
    }
}