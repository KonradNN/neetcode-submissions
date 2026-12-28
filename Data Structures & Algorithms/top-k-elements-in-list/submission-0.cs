public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var numDictionarySum = new Dictionary<int, int>();

        foreach(var num in nums){
            if(numDictionarySum.ContainsKey(num)){
                numDictionarySum[num] += 1;
            } else
            {
                numDictionarySum[num] = 1;
            }
        }

        return numDictionarySum.OrderByDescending(x => x.Value).Select(x => x.Key).Take(k).ToArray();
    }
}
