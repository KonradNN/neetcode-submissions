public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        var results = new List<List<int>>();

        for(var a = 0; a < nums.Length; a++){
            //dont get this
if (a > 0 && nums[a] == nums[a - 1])
    continue;
           var i = a + 1;
           var j = nums.Length - 1;

           while(i < j){
var total = nums[a] + nums[i] + nums[j];
            if(total > 0) {
                j--;
            } else if (total < 0){
                i++;
            } 
            
            else if(i != a || j != a){
            

            if(total == 0){
                results.Add(new List<int>() {nums[a], nums[i], nums[j]});
            }
            i++;
            j--;
            // dont get this
            while (i < j && nums[i] == nums[i - 1])
    i++;
            }

           } 
        }
        return results;
    }
}
