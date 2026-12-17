public class Solution {
    public int LongestConsecutive(int[] nums) {
        //Remove duplicate number
        var set = new HashSet<int>(nums);
        int result = 0;
        foreach (int num in set) {
            //If this number is the start of the sequence, count the sequence length
            if (!set.Contains(num - 1)) {
                int count = 0;
                int current = num;
                while (set.Contains(current++)) {
                    count++;
                }
                Console.WriteLine(count);
                if (count > result) result = count;    
            }
        }
        return result;
    }
}
