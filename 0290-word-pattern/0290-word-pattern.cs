public class Solution {
    public bool WordPattern(string pattern, string s) {
        
        string[] ArrayS = s.Split(' ');

        if(pattern.Length != ArrayS.Length) return false;

        Dictionary<char, string> CTW = new Dictionary<char, string>();
        Dictionary<string, char> WTC = new Dictionary<string, char>();

        for(int i = 0; i < pattern.Length; i++){

            char a = pattern[i];
            string b = ArrayS[i];

            if(CTW.TryGetValue(a, out string Output) && Output != b) return false;
            if(WTC.TryGetValue(b, out char Output1) && Output1 != a) return false;

            CTW[a] = b;
            WTC[b] = a;

        }

        return true;



    }
}