public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
       var groups = new Dictionary<string, List<string>>();

       for(int i = 0; i < strs.Length; i++){
            var word = strs[i].ToCharArray();
            Array.Sort(word);

if(groups.ContainsKey(new string(word)))
                        {
                        groups[new string(word)].Add(strs[i]); 
                         
                        } else {
                            groups[new string(word)] = new List<string>();
                            
                        groups[new string(word)].Add(strs[i]);
                        }

           
       }
       return groups.Values.ToList(); 
    }
}
