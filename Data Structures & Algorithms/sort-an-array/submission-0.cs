public class Solution {
    public int[] SortArray(int[] nums) {
        if(nums.Length <= 1){
            return nums;
        }

        int mid = nums.Length / 2;

        int[] left = nums[..mid];
        int[] right = nums[mid..];

        left = SortArray(left);
        right = SortArray(right);
        
        return Merge(left, right);
    }
    public int[] Merge(int[] a, int[] b) {
        int i = 0;
        int j = 0;
        int k = 0;
        int m = a.Length;
        int n = b.Length;
        int[] c = new int[m + n];

        // Implement the remaining logic yourself
        while(i < m && j < n){
            if(a[i] < b[j]){
                c[k++] = a[i++];
            }else{
                c[k++] = b[j++];
            }
        }
        for(; i < m; i++){
            c[k++] = a[i];
        }
        for(; j < n; j++){
            c[k++] = b[j];
        }
        return c;
    }
}