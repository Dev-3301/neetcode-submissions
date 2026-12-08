public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }

        Dictionary<char, int> freq = new Dictionary<char, int>();

        for(int i = 0; i < s.Length; i++){
            if(freq.ContainsKey(s[i])){
                freq[s[i]] += 1;
            }else{
                freq[s[i]] = 1;
            }

            if(freq.ContainsKey(t[i])){
                freq[t[i]] -= 1;
            }else{
                freq[t[i]] = -1;
            }

        }

        for(int i = 0; i < s.Length; i++){
            if(freq[s[i]] > 0){
                return false;
            }
        }

        return true;
    }
}
