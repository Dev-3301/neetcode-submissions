public class Solution {
    public int[] ReplaceElements(int[] arr) {
        int loopStart = 0;
        int j = arr.Length -1;

        // Max = next element than self at each iteration. 
        while(loopStart <= j){
            if(loopStart == j){
                arr[loopStart] = -1;
                return arr;
            }
            
            int max = arr[loopStart + 1];

            for(int i = loopStart + 1; i < arr.Length; i++){
                if(arr[i] > max){
                    max = arr[i];
                }
            }

            arr[loopStart] = max;
            loopStart++;

            Console.WriteLine(string.Join(", ", arr));
        }
        return arr;
    }
}