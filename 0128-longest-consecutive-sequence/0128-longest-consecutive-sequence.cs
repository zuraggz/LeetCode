public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> Unique_ints = new HashSet<int>(nums);
        int longest_streak = 0;

        foreach(int num in Unique_ints){

            if(Unique_ints.Contains(num - 1)) continue;

            int current_num = num;
            int current_streak = 1;

            while(Unique_ints.Contains(current_num + 1)){
                current_num++;
                current_streak++;
            }

            if(current_streak > longest_streak) longest_streak = current_streak;
        }

        return longest_streak;
    }
}