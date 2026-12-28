public class Solution {
    public int[] TwoSum(int[] numbers, int target) {

      var i = 0;
      var j = numbers.Length - 1;


      while(i < j){

        var amount = numbers[i] + numbers[j];

        if(amount == target){
            return [i+1, j+1];
        } else if(amount > target){
            j--;
        } else {
            i++;
        }

      }

      return [0,0];

    }
}
