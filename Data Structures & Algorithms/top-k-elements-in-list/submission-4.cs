public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int, int> numsFreq = new();

        for(int i = 0; i < nums.Length; i++){
            if(!numsFreq.ContainsKey(nums[i])){
                numsFreq[nums[i]] = 1;
            }else{
                numsFreq[nums[i]]++;
            }
        }

        List<int>[] bucket = new List<int>[nums.Length + 1];

        int[] outputList = new int[k];
        int counter = 0;

        foreach(var (key, value) in numsFreq){
            if(bucket[value] == null){
                bucket[value] = new List<int>();
            }
            bucket[value].Add(key);
        }

        for(int i = bucket.Length-1; i >= 0; i--){
            if(bucket[i] == null){
                continue;
            }
            for(int j = 0; j < bucket[i].Count; j++){
                outputList[counter] = bucket[i][j];
                counter++;
                if(counter == k){
                    return outputList;
                }
            }
        }
        return outputList;
    }
}
