public class Solution {
    public int MaxProfit(int[] prices) {
      var lowest = prices[0];
      var bestProfit = 0;

      foreach(var price in prices){
        lowest = Math.Min(lowest, price);
        bestProfit = Math.Max(bestProfit, price-lowest);
      }

      return bestProfit;
    }
}
