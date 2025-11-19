class Solution {
    public List<String> summaryRanges(int[] nums) {
        List<String> list = new ArrayList<>();
        if(nums.length == 0){
            return(list);
        }
        int[] range = {nums[0], nums[0]};
        for(int i = 1; i < nums.length; i++){
            if(nums[i] == range[1] + 1){
                range[1] = nums[i];
            }
            else{
                if(range[0] == range[1]){
                    list.add("" + range[0]);
                }
                else{
                    list.add("" + range[0] + "->" + range[1]);
                }
               
               range[0] = nums[i];
               range[1] = nums[i];
            }
        }
        if (range[0] == range[1]) list.add("" + range[0]);
        else list.add(range[0] + "->" + range[1]);

        return(list);
    }
}
