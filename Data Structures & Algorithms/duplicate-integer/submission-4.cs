public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> numsStore = new HashSet<int>();
        for(int i = 0; i < nums.Length; i++){
            if(!numsStore.Add(nums[i])){
                return true;
            }
        }
        return false;
    }
}