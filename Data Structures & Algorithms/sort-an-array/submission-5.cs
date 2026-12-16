public class Solution {
    public int[] SortArray(int[] nums) {
        if(nums.Length == 1){
            return nums;
        }
        
        int mid = nums.Length / 2;

        int[] left = nums[..mid];
        int[] right = nums[mid..];

        left = SortArray(left);
        right = SortArray(right);

        return MergeSort(left, right);
    }

    public int[] MergeSort(int[] num1, int[] num2){
        int i = 0;
        int j = 0;

        int m = num1.Length;
        int n = num2.Length;

        int[] c = new int[m + n];
        int k = 0;

        while(i < m && j < n){
            if(num1[i] < num2[j]){
                c[k++] = num1[i++];
            }else{
                c[k++] = num2[j++];
            }
        }

        for(; i < m; i++){
            c[k++] = num1[i];
        }

        for(; j < n; j++){
            c[k++] = num2[j];
        }

        return c;
    }
}