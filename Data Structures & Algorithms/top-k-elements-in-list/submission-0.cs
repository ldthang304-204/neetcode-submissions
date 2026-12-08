public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var dict = new Dictionary<int, int>();
        //Build dictionary
        for (int i = 0; i < nums.Length; i++) {
            if (dict.TryAdd(nums[i], 1)) continue;
            dict[nums[i]] = dict[nums[i]] + 1;
        }

        return dict.OrderByDescending(kvp => kvp.Value).Take(k).Select(kvp => kvp.Key).ToArray();
    }
}
