public class Solution {
    public int Trap(int[] height) {
        int water = 0;
        int i = 0;
        int j = height.Length -1;

        int maxLeft=height[i];
        int maxRight=height[j];

        while(i<j){

            if(maxLeft > maxRight){
                j--;
                maxRight=Math.Max(maxRight,height[j]);
                water += maxRight- height[j];
            } else {
                i++;
                maxLeft=Math.Max(height[i],maxLeft);
                water += maxLeft - height[i];
            }

        }
        
        
        return water;
    }
}
