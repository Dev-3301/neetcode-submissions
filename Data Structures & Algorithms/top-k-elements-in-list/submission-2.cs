public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> intFreq = new();

        for(int i = 0; i < nums.Length; i++){
            if(!intFreq.ContainsKey(nums[i])){
                intFreq[nums[i]] = 1;
            }else{
                intFreq[nums[i]] += 1;
            }
        }

        var sorted = intFreq.OrderByDescending(pair => pair.Value).ToArray();
        int[] outputList = new int[k];

        for(int i = 0; i < k; i++){
            outputList[i] = sorted[i].Key;
        }

        return outputList;
    }
}
