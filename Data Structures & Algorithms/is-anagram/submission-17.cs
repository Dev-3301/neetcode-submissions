public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }
        
        int[] charMap = new int[26];

        for(int i = 0; i < s.Length; i++){
            int placeToAdd = s[i] - 'a';
            int placeToRemove = t[i] - 'a';

            charMap[placeToAdd] += 1;
            charMap[placeToRemove] -= 1;
        }

        for(int i = 0; i < 26; i++){
            if(charMap[i] != 0){
                return false;
            }
        }
        return true;
    }
}
