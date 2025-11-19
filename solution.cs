public class Solution {
    public IList<string> SummaryRanges(int[] nums) {
        List<string> list = new List<string>();
        if(nums.Length == 0){
            return(list);
        }
        int[] range = {nums[0], nums[0]};
        for(int i = 1; i < nums.Length; i++){
            if(nums[i] == range[1] + 1){
                range[1] = nums[i];
            }
            else{
                if(range[0] == range[1]){
                    list.Add("" + range[0]);
                }
                else{
                    list.Add("" + range[0] + "->" + range[1]);
                }
               
               range[0] = nums[i];
               range[1] = nums[i];
            }
        }
        if (range[0] == range[1]) list.Add("" + range[0]);
        else list.Add(range[0] + "->" + range[1]);

        return(list);
    }
}
