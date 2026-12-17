public class Solution {
    public void MoveZeroes(int[] nums) {
        
        int not_zero = 0;

        for(int i = 0; i < nums.Length; i++){

            if(nums[i] != 0){

                nums[not_zero] = nums[i];
                not_zero++;

            }

        }

        for(int i = not_zero; i < nums.Length; i++){

            nums[i] = 0;

        }

    }
}


