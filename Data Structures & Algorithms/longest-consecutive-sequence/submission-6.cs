public class Solution {
    public int LongestConsecutive(int[] nums) {

        var set = new HashSet<int>(nums);
        var current = 0;
        var best = 0;
        var length = 0;

        foreach(var number in set){
            if(!set.Contains(number-1)){
                length=0;
                current = number;
                while(set.Contains(current)){
                    length++;
                    current++;
                }
            }
                best = Math.Max(best,length);
        }

        return best;
    }
}
