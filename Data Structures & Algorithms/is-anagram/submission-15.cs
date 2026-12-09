public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }

        int[] sCharMap = new int[26];
        int[] tCharMap = new int[26];
        string sFreq = "";
        string tFreq = "";

        for(int i = 0; i < s.Length; i++){
            int placeToUpdateS = s[i] - 'a';
            int placeToUpdateT = t[i] - 'a';

            sCharMap[placeToUpdateS] += 1;
            tCharMap[placeToUpdateT] += 1;
        }

        sFreq = string.Join(",", sCharMap);
        tFreq = string.Join(",", tCharMap);

        if(sFreq == tFreq)
            return true;

        return false;

    }
}
