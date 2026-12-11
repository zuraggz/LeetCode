public class Solution {
    public bool IsIsomorphic(string s, string t) {
        var sToT = new Dictionary<char, char>();
        var tToS = new Dictionary<char, char>();
        for (int i = 0; i < s.Length; i++) {
            char a = s[i], b = t[i];
            if (sToT.TryGetValue(a, out char mapped) && mapped != b) return false;
            if (tToS.TryGetValue(b, out char back) && back != a) return false;
            sToT[a] = b;
            tToS[b] = a;
        }
        return true;
    }
}