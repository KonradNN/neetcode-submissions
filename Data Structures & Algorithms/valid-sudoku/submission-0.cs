public class Solution {
    public bool IsValidSudoku(char[][] board) {

        // rows

        for(int j = 0; j < 9; j++){
        var seen = new HashSet<char>();
        for(int i = 0; i < 9; i++){
            // dup check
            var number = board[j][i];
            if(number != '.'){
                if(seen.Add(number)){

                } else {
                    return false;
                }
            } 
        } 
        }
        // columns
        for(int j = 0; j < 9; j++){
        var seen = new HashSet<char>();
        for(int i = 0; i < 9; i++){
            // dup check
            var number = board[i][j];
            if(number != '.'){
                if(seen.Add(number)){

                } else {
                    return false;
                }
            } 
        } 
        }

        // boxes
        // boxes I dont get it
for (int boxRow = 0; boxRow < 9; boxRow += 3) {
    for (int boxCol = 0; boxCol < 9; boxCol += 3) {
        var seen = new HashSet<char>();          // fresh for each box

        for (int j = boxRow; j < boxRow + 3; j++) {
            for (int i = boxCol; i < boxCol + 3; i++) {
                var number = board[j][i];
                if (number != '.' && !seen.Add(number))
                    return false;
            }
        }
    }
}

        return true;
    }
}
