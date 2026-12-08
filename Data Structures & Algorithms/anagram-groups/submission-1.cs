
public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var dict = new Dictionary<string, List<string>>();
        foreach(var str in strs) {
            //Add to dictionary if the key not exist
            string sortedStr = SortString(str);
            if (dict.TryAdd(sortedStr, new List<string> { str })) continue;
            
            //If add fail (key existed in dictionary) => Anagram
            dict[sortedStr].Add(str);
        }
        return dict.Values.ToList();
    }

    //Helper method to sort a string by alphabet
    private string SortString(string s) {
        var charArr = s.ToCharArray();
        Array.Sort(charArr);
        return new string(charArr);
    }
}
