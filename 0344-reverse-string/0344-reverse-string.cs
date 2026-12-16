public class Solution {
    public void ReverseString(char[] s) {

        int j = 0;

        for(int i = s.Length-1; i >= j; i--){

            char temp = s[i];
            s[i] = s[j];
            s[j] = temp;

            j++;
        }

    

    }
}