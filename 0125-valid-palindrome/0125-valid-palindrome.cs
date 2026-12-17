public class Solution {
    public bool IsPalindrome(string s) {
        
        var sb = new StringBuilder();
        foreach (char c in s)
        if (char.IsLetterOrDigit(c)) sb.Append(char.ToLower(c));
        string cleaned = sb.ToString();

        int j = cleaned.Length-1;

        for(int i = 0; i < j; i++){

            if(cleaned[i]!=cleaned[j]) return false;
            j--;

        }

        return true;
    }
}