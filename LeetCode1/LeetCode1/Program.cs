int[] TwoSum(int[] nums, int target)
{
    int[] result = new int[2];
    for (int i = 0; i < nums.Length; i++)
    {
        for (int j = 0; j < nums.Length; j++)
        {
            if (nums[i] + nums[j] == target && i != j)
            {
                result[0] = i;
                result[1] = j;
                
            }
        }
    }
    return result;
    
}

int[] TwoSumDictionary(int[] nums, int target)
{
    Dictionary<int, int> dictionary = new Dictionary<int, int>();
    for (int i = 0; i < nums.Length; i++)
    {
        if (dictionary.ContainsValue(target - nums[i]))
        {
            return new int[] { dictionary[dictionary.OrderBy(d => target - d.Value).First().Key], i };
        }
        dictionary.Add(i,nums[i]);
    }
    return new int[] { -1, -1 };
}