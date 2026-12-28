public class Solution {
    public bool IsAnagram(string s, string t) {
        var ssorted = s.ToArray();
        var tsorted = t.ToArray();

        Array.Sort(ssorted);
        Array.Sort(tsorted);

        if(new string(ssorted) == new string(tsorted)){
            return true;
        }
        else {
            return false;
        }
    }
}
