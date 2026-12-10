public class Solution {
    public bool IsAnagram(string s, string t) {
        
        if (s.Length != t.Length) {
            return false;
        }
    
        int[] count = new int[26];

        
        foreach (char letter in s) {
            int index = letter - 'a';  
            count[index] = count[index] + 1;
        }

        foreach (char letter in t) {
            int index = letter - 'a';
            count[index] = count[index] - 1;
        }

        for (int i = 0; i < 26; i++) {
            if (count[i] != 0) {
                return false;
            }
        }

        return true;
    }
}