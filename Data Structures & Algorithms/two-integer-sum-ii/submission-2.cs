public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int low = 0;
        int high = numbers.Length-1;

        while(low < high){
            int sum = numbers[low] + numbers[high];

            if(sum == target)
                return [low + 1, high + 1];

            if(sum > target)
                high--;
            else
                low++;
            
        }
        return [];
    }
}
