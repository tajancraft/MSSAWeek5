/*
Given a non-empty array of integers nums, 
every element appears twice except for one. 
Find that single one.
Example 1:

Input: nums = [2,2,1]

Output: 1

Example 2:

Input: nums = [4,1,2,1,2]

Output: 4

Example 3:

Input: nums = [1]

Output: 1
*/

int[] myArr = InitiateArray();
HashSet<int> uniqueElements = new HashSet<int>();
HashSet<int> singles = new HashSet<int>();

foreach (int num in myArr)
{
    if (uniqueElements.Add(num))
        singles.Add(num);
    else
        singles.Remove(num);
}

Console.WriteLine($"The unique elements found in the array are : ");
Console.WriteLine(string.Join(", ", singles));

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