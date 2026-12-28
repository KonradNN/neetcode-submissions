public class Solution {

    public string Encode(IList<string> strs) {
       StringBuilder sb = new StringBuilder();
       foreach(var word in strs){
         sb.Append(word.Length).Append('£').Append(word);
       }
       return sb.ToString(); 
    }

    public List<string> Decode(string s) {
        var list = new List<string>();

        int i = 0;

        while(i < s.Length){
            var j = s.IndexOf('£', i);
            var len = int.Parse(s.AsSpan(i,j-i));
            list.Add(s.Substring(j+1, len));
            i = j + 1 + len;
        }

        return list;
   }
}
