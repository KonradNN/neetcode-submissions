public class Solution {
    public int[] ProductExceptSelf(int[] nums) {

          int n = nums.Length;
    var total = new int[n];

    total[0] = 1;
    for (int i = 1; i < n; i++)
        total[i] = total[i - 1] * nums[i - 1];       // left products

    int right = 1;
    for (int i = n - 1; i >= 0; i--) {
        total[i] *= right;                           // multiply in right product
        right *= nums[i];                            // grow it for the next one
    }

    return total;
    }
}
