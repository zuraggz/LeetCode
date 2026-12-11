public class Solution {
    public int[] Intersection(int[] nums1, int[] nums2) {
        
        var results = new HashSet<int>();

        var set = new HashSet<int>();

        foreach(int number in nums1){

            if(!set.Contains(number)){

                set.Add(number);

            }

        }

        foreach(int number in nums2){

            if(set.Contains(number)){

                results.Add(number);

            }

        }

        return results.ToArray();
    }
    }