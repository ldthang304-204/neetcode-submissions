public class Solution {
    public int[] GetConcatenation(int[] nums) {
        var result = new int[nums.Length * 2];
        //Copy input array into output array
        for (int i = 0; i < result.Length - nums.Length; i++) {
            result[i] = nums[i];
        }
        for (int i = nums.Length; i < result.Length; i++) {
            result[i] = nums[i - nums.Length];
        }
        return result;

    }
}