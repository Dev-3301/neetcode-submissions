public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> freq = new();

        for(int i = 0; i < nums.Length; i++){
            if(!freq.ContainsKey(nums[i])){
                freq[nums[i]] = 0;
            }

            freq[nums[i]]++;
        }

        var sorted = freq.OrderByDescending(pair => pair.Value).ToArray();
        int[] outputList = new int[k];

        for(int i = 0; i < k; i++){
            outputList[i] = sorted[i].Key;
        }

        return outputList;
    }
}
