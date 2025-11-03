// You are given two integer arrays nums1 and nums2, sorted in non-decreasing order, and two integers m and n,
// representing the number of elements in nums1 and nums2 respectively.

//Merge nums1 and nums2 into a single array sorted in non-decreasing order.

//The final sorted array should not be returned by the function, but instead be stored inside the array nums1.
//To accommodate this, nums1 has a length of m + n, where the first m elements denote the elements that should be merged,
//and the last n elements are set to 0 and should be ignored. nums2 has a length of n.

using System;
namespace MergeSortedArrays
{
    class Program
    {
        static void Main(string[] args)
        {
            //get input for num1
            Console.WriteLine("Input first array separated by space:");
           int [] nums1 = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();
            Console.Write("Enter number of elements in the first array(m): ");
            int m = int.Parse(Console.ReadLine());

            //get input for num2
            Console.WriteLine("Input second array separated by space:");
            int[] num2 = Console.ReadLine()
                .Split(' ',StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();
            Console.Write("Enter number of elements in the second array(n): ");
            int n = int.Parse(Console.ReadLine());

            //perform the merge
            Merge(nums1,m, num2,n);

            Console.WriteLine("Merged array: [" + string.Join(",", nums1) + "]");
        }
        public static void Merge(int[] nums1, int m, int[] nums2, int n)
        {
            int i = m - 1;   //pointer for last valid element in num1
            int j = n - 1;    //pointer for last valid element in num2
            int k = m + n - 1;  //pointer for end of num1 (combined length)

            //merge from the back to avoid overwriting nums1
            while (i >= 0 && j >= 0)
            {
                if (nums1[i] == nums2[j])
                {
                    nums1[k--] = nums1[i--];
                }
                else
                {
                    nums1[k--] = nums2[j--];
                }
            }
            //copy remaining nums2 elements (if any)
            while (j >= 0)
            {
                nums1[k--] = nums2[j--];
            }
        }
    }
}


