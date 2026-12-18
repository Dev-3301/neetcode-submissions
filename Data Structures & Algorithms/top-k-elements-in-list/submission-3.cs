public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> freq = new();

        for(int i = 0; i < nums.Length; i++){
            if(!freq.ContainsKey(nums[i])){
                freq[nums[i]] = 1;
            }else{
                freq[nums[i]]++;
            }
        }

        List<int>[] bucket = new List<int>[nums.Length + 1];

        foreach(var (num,count) in freq){
            if(bucket[count] == null){
                bucket[count] = new List<int>();
            }
            bucket[count].Add(num);
        }
        
        int[] outputList = new int[k];
        int l = 0;
        for(int i = bucket.Length - 1; i >= 0; i--){
            if(bucket[i] == null){
                continue;
            }
            for(int j = 0; j < bucket[i].Count; j++){
                outputList[l] = bucket[i][j];
                l++;
                if(l == k){
                    return outputList;
                }
            }
        }
        return outputList;
    }
}
