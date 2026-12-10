public class Solution {
    public bool IsAnagram(string s, string t) {
        
        Dictionary<char, int> dict = new Dictionary<char, int>();

        if(s.Length!=t.Length) return false;

        foreach(char aso in s){

            if(dict.ContainsKey(aso)){

                dict[aso]+=1;

            }
            else{
                dict[aso] = 1;
            }

        }

        foreach(char aso in t){

            if(dict.ContainsKey(aso)){

                dict[aso]-=1;

                if(dict[aso] == 0){

                    dict.Remove(aso);

                }

            }
            else
            {
                return false;
            }
            

        }

        return dict.Count == 0;

    }
}