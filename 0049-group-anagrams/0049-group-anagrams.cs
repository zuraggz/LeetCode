public class Solution {
    public IList<IList<string>> GroupAnagrams(string[] strs) {
        
        Dictionary<string, List<string>> hashmap = new Dictionary<string, List<string>>();


        foreach(string word in strs){

            int[] indexed_words = new int[26];


            foreach(char c in word){

                indexed_words[c - 'a']++;

            }

            StringBuilder sb = new StringBuilder();

            for(int i = 0; i < indexed_words.Length; i++){

                sb.Append((char)(indexed_words[i] + 'a'));

            }

            string result = sb.ToString();

            if(hashmap.TryGetValue(result, out List<string> list)){

                list.Add(word);

            }

            else
            {
                hashmap[result] = new List<string> {word};
            }



        }

        return hashmap.Values.ToList<IList<string>>();

    }
}