public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        
        Dictionary<int, int> dict = new Dictionary<int, int>();

        int[] answer = {-1, -1};

        for(int i = 0; i < nums.Length; i++){

            if(dict.ContainsKey(target - nums[i])){

                answer[0] = dict[target - nums[i]];
                answer[1] = i;


                return answer;
            }

            else{

                dict[nums[i]] = i;

            }


        }

        return answer;

    }
}