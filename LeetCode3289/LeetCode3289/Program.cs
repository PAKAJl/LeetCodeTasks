int[] GetSneakyNumbers(int[] nums) {
    int[] result = new int[2];
    int number = 0;
    for(int i = 0; i < nums.Length; i++){
        for(int j = 0; j < nums.Length; j++){
            if (nums[j] == nums[i] && j != i){
                result[number] = nums[i];
                nums[i] = -1;
                number++;
            }
            
        }
    }
    return result;
}
int[] res = GetSneakyNumbers(new int[]{7,1,5,4,3,4,6,0,9,5,8,2} );
for (int i = 0; i < res.Length; i++)
{
    Console.Write(res[i]+ " ");
}
