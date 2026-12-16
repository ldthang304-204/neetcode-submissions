public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var prefix = new int[nums.Length];
        var suffix = new int[nums.Length];
        //Calculate prefix
        for (int i = 0; i < prefix.Length; i++) {
            if (i - 1 < 0) {
                prefix[i] = nums[i] * 1;
                continue;
            }
            prefix[i] = nums[i] * prefix[i - 1];
        }
        
        //Calculate suffix
        for (int i = suffix.Length - 1; i >= 0; i--) {
            if (i + 1 > suffix.Length - 1) {
                suffix[i] = nums[i] * 1;
                continue;
            }
            suffix[i] = nums[i] * suffix[i + 1];
        }

        var result = new int[nums.Length];
        for (int i = 0; i < result.Length; i++) {
            if (i - 1 < 0) {
                result[i] = 1 * suffix[i + 1]; 
                continue;
            }
            if (i + 1 > nums.Length - 1) {
                result[i] = 1 * prefix[i - 1];
                continue;
            }
            result[i] = prefix[i - 1] * suffix[i + 1];
        }
        return result;
    }
}
