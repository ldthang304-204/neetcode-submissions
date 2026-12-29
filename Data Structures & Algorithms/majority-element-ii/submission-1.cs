public class Solution {
    public List<int> MajorityElement(int[] nums) {
        var dict = new Dictionary<int, int>();
        for (int i = 0 ; i < nums.Length; i++) {
            if (!dict.ContainsKey(nums[i])) {
                dict[nums[i]] = dict.GetValueOrDefault(nums[i]);
                continue;
            }
            dict[nums[i]] = dict[nums[i]] + 1;
        }
        var result = new List<int>();
        foreach (var (key, value) in dict) {
            if (value >= nums.Length / 3) {
                result.Add(key);
            }
        }
        return result;
    }
}