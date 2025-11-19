class Solution:
    def summaryRanges(self, nums):
        if nums == []:
            return nums
        
        ret = []
        rng = [nums[0], nums[0]]
        for n in nums[1:len(nums)]:
            if n == rng[1] + 1: rng[1] = n
            else:
                if rng[0] == rng[1]: ret.append(str(rng[0]))
                else: ret.append(str(rng[0]) + "->" + str(rng[1]))
                
                rng[0] = n
                rng[1] = n
        if rng[0] == rng[1]: ret.append(str(rng[0]))
        else: ret.append(str(rng[0]) + "->" + str(rng[1]))

        return ret
