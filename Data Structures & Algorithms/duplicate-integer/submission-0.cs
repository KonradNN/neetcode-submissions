public class Solution {
    public bool hasDuplicate(int[] nums) {
        foreach(int x in nums){
            int dup=0;
            for(int i=0; i<nums.Length; i++){
                if(nums[i] == x){
                    dup += 1;
                }
            }
            if(dup > 1)
            {return true; }
        }
        return false;
    }
}