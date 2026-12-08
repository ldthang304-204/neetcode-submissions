public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;
        var dictS = new Dictionary<char, int>();
        var dictT = new Dictionary<char, int>();
        for (int i = 0; i < s.Length; i++) {
            dictS[s[i]] = dictS.GetValueOrDefault(s[i]) + 1;
            dictT[t[i]] = dictT.GetValueOrDefault(t[i]) + 1;
        }
        foreach (var (key, value) in dictS) {
            if (dictS[key] != dictT.GetValueOrDefault(key)) {
                return false;
            }
        }
        return true;
    }
}
