/*
Given an integer array nums, 
return true if any value appears at least twice in the array, 
and return false if every element is distinct.

Example 1:

Input: nums = [1,2,3,1]

Output: true

Example 2:

Input: nums = [1,2,3,4]

Output: false

Example 3:

Input: nums = [1,1,1,3,3,4,3,2,4,2]

Output: true
 */

int[] nums = InitiateArray();
Console.WriteLine(AppearsTwice(nums));

bool AppearsTwice(int[] nums)
{
    HashSet<int> seen = new HashSet<int>();
    foreach (int num in nums)
    {
        if (!seen.Add(num))
        {
            return true;
        }
    }
    return false;
}

int[] InitiateArray()
{
    Console.Write("Input the number of elements to be stored in the array : ");
    int n = int.Parse(Console.ReadLine());
    int[] arr = new int[n];
    Console.WriteLine($"Input {n} elements in the array :");
    for (int i = 0; i < n; i++)
    {
        Console.Write($"element - {i} : ");
        arr[i] = int.Parse(Console.ReadLine());
    }
    Console.WriteLine();
    return arr;
}