public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> groups = new ();

        for(int i = 0; i < strs.Length; i++){
            string currStr = strs[i];
            int[] charMap = new int[26];
            string strFreq = "";

            for(int j = 0; j < currStr.Length; j++){
                int indexToUpdate = currStr[j] - 'a';
                charMap[indexToUpdate] += 1;
            }

            strFreq = string.Join(',', charMap);

            if(!groups.ContainsKey(strFreq)){
                groups[strFreq] = new List<string>();
            }

            groups[strFreq].Add(currStr);
        }

        return groups.Values.ToList();
    }
}
