public class Solution {
    public int RemoveDuplicates(int[] nums) {
        
        int destinc_index = 1;

        int last_destinct_number = nums[0];

        for(int i = 1;  i < nums.Length; i++){

            if(nums[i] > last_destinct_number){

                nums[destinc_index] = nums[i];
                destinc_index++;
                last_destinct_number = nums[i];


            }

        }
        
        return destinc_index;


    }
}