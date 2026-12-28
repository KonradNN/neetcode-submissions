public class Solution {
    public int MaxArea(int[] heights) {
        
        var i = 0;
        var j = heights.Length - 1;

        var maxArea = 0;

        while(i < j){
            var area = Math.Min(heights[i],heights[j])*(j-i); 
            if(area > maxArea){
                maxArea = area;
            } 
            if (heights[i] < heights[j]) {
    i++;
} else {
    j--;
}
        }
        return maxArea;
    }
}
