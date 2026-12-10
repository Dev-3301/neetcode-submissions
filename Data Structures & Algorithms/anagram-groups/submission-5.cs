public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> groups = new();

        for(int i = 0; i < strs.Length; i++){
            string currStr = strs[i];
            int[] charMap = new int[26];
            string freqKey = "";

            for(int j = 0; j < currStr.Length; j++){
                int indexToUpdate = currStr[j] - 'a';
                charMap[indexToUpdate] += 1;
            }

            freqKey = string.Join(",",charMap);

            if(!groups.ContainsKey(freqKey)){
                groups[freqKey] = new List<string>();
            }

            groups[freqKey].Add(currStr);
        }

        return groups.Values.ToList();
    }
}
