public class Solution {
    public int[] SortArray(int[] nums) {
        if(nums.Length <= 1){
            return nums;
        }

        int mid = nums.Length / 2;
        int[] nums1 = nums[..mid];
        int[] nums2 = nums[mid..];

        int m = nums1.Length;
        int n = nums2.Length;

        nums1 = SortArray(nums1);
        nums2 = SortArray(nums2);

        return Merge(nums1, m, nums2, n);
    }

    public int[] Merge(int[] nums1, int m, int[] nums2, int n){
        int i = 0;
        int j = 0;
        int k = 0;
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