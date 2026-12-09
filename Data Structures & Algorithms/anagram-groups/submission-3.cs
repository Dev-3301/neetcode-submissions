public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> groups = new();

        for(int i = 0; i < strs.Length; i++){
            string strToKey = strs[i];
            string freqKey = "";
            int[] charMap = new int[26];

            for(int j = 0; j < strToKey.Length; j++){
                int placeToUpdate = strToKey[j] - 'a';
                charMap[placeToUpdate]++;
            }

            freqKey = string.Join(",", charMap);

            if (!groups.ContainsKey(freqKey)) {
                groups[freqKey] = new List<string>();
            }

            groups[freqKey].Add(strToKey);
            
        }

        return groups.Values.ToList();
    }
}
