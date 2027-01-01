public class Solution {
    public int LengthOfLongestSubstring(string s) {
        var best = 0;
        var left = 0;
        var seen = new HashSet<char>();
        for(int i=0; i<s.Length;i++){
            var newLetter = s[i];

            while(seen.Contains(newLetter)){
                seen.Remove(s[left]);
                left++;
            }

            seen.Add(newLetter);

            best = Math.Max(best, i-left+1);
        }
        return best;
    }
}
