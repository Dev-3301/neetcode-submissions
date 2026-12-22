public class Solution {
    public int[] ReplaceElements(int[] arr) {
        int j = arr.Length - 1;
        int max = arr[j];
        arr[j] = -1;
        // backward pass: replace values backward based on max up till that point;
        for(int i = j - 1; i >= 0; i--){
            if(arr[i] > max){
                int temp = arr[i];
                arr[i] = max;
                max = temp;
            }else{
                arr[i] = max;
            }
        }
        return arr;
    }
}