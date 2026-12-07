class Solution {

    public static int solve( int[] nums, int target,int s, int e){

        //base case 
        if(s>e){
            return -1;
        }

        //first case
        int mid = s+(e-s)/2;

        if(nums[mid] == target){
            return mid;
        }
        if(nums[mid] < target){
            s= mid+1;
        }
         if(nums[mid] > target){
            e= mid-1;
        }

        // rc
      return  solve( nums,target,s,e);

    }

    public int search(int[] nums, int target) {
        int s=0;
        int e= nums.length-1;

     return    solve( nums,target,s,e);
        
    }
}