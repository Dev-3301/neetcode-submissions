public class Solution {
    public bool IsPalindrome(string s) {
        int i = 0;
        int j = s.Length-1;

        while(i <= j){
            if(!char.IsLetterOrDigit(s[j])){
                j--;
                continue;
            }

            if(!char.IsLetterOrDigit(s[i])){
                i++;
                continue;
            }


            if(char.ToLower(s[i]) == char.ToLower(s[j])){
                i++;
                j--;
                continue;
            }else{
                return false;
            }

        }
        return true;
    }
}
