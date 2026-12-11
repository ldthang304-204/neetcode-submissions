public class Solution {

    public string Encode(IList<string> strs) {
        var sb = new StringBuilder();
        for (int i = 0; i < strs.Count(); i++) {
            sb.Append(strs[i].Length.ToString() + "#" + strs[i]);
        }
        Console.WriteLine(sb.ToString());
        return sb.ToString();
    }

    public List<string> Decode(string s) {
        if (string.IsNullOrEmpty(s)) return new List<string>();
    var result = new List<string>();

    for (int i = 0; i < s.Length; i++)
    {
        int hashIndex = s.IndexOf('#', i);
        if (hashIndex == -1) break;

        string value = s.Substring(i, hashIndex - i);
        int num = int.Parse(value);

        int wordStart = hashIndex + 1;
        result.Add(s.Substring(wordStart, num));

        // After i++ at loop end, i becomes wordStart + num (next token start)
        i = wordStart + num - 1;
    }

    return result;
    }
}
