public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> numsDict = new Dictionary<int, int>();

        for(int i = 0; i < nums.Length; i++){
            int lookingFor = target - nums[i];
            if(!numsDict.ContainsKey(lookingFor)){
                numsDict.Add(nums[i],i);
            }else{
                return [numsDict[lookingFor], i];
            }
        }
        return [0,0];
    }
}
