public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }

        int[] charMap = new int[26];

        for(int i = 0; i < s.Length; i++){
            int placeToUpdate = s[i] - 'a';
            charMap[placeToUpdate] += 1;
            int placeToRemove = t[i] - 'a';
            charMap[placeToRemove] -= 1;
        }

        for(int i = 0; i < charMap.Length; i++){
            if(charMap[i] > 0 || charMap[i] < 0){
                return false;
            }
        }
        return true;
    }
}
