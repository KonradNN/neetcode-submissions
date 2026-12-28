public class Solution {
    public bool IsPalindrome(string s) {
        var characters = s.ToCharArray();

        var i = 0;
        var j = characters.Length - 1;


        while(i < j){
            if(!char.IsLetterOrDigit(characters[i])){
                i++;
            }
            else if(!char.IsLetterOrDigit(characters[j])){
                j--;
            }
            else {
                if(char.ToLower(characters[i]) != char.ToLower(characters[j])){
                    return false;
                }

                i++;
                j--;
            }

           
        }
        return true;
    }
}
