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

    public int[] MergeSort(int[] nums1, int[] nums2){
        int i = 0;
        int j = 0;
        int k = 0;
        int m = nums1.Length;
        int n = nums2.Length;

        int[] c = new int[m + n];

        while(i < m && j < n){
            if(nums1[i] < nums2[j]){
                c[k++] = nums1[i++];
            }else{
                c[k++] = nums2[j++];
            }
        }

        for(; i < m; i++){
            c[k++] = nums1[i];
        }

        for(; j < n; j++){
            c[k++] = nums2[j];
        }

        return c;
    }
}