public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        List<List<int>> output = new();

        for(int i = 0; i < nums.Length - 2; i++){
            if(i > 0 && nums[i] == nums[i-1]){
                continue;
            }

            int target = -nums[i];
            int left = i + 1;
            int right = nums.Length -1;

            while(left < right){
                if(nums[left] + nums[right] == target){
                    output.Add(new List<int>{
                        nums[i],
                        nums[left++],
                        nums[right--]
                    });

                    while(left < right && nums[left] == nums[left-1]){
                        left++;
                    }
                    while(left < right && nums[right] == nums[right+1]){
                        right--;
                    }
                }else if(nums[left] + nums[right] > target){
                    right--;
                }else{
                    left++;
                }
            }
        }
        return output;
    }
}
