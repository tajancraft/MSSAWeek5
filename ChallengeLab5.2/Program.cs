/*
Given an array nums containing n distinct numbers in the range [0, n], 
return the only number in the range that is missing from the array.

Example 1:

Input: nums = [3,0,1]

Output: 2

Explanation: n = 3 since there are 3 numbers, so all numbers are in the range [0,3]. 
2 is the missing number in the range since it does not appear in nums.

Example 2:

Input: nums = [0,1]

Output: 2

Explanation: n = 2 since there are 2 numbers, so all numbers are in the range [0,2]. 
2 is the missing number in the range since it does not appear in nums.

Example 3:

Input: nums = [9,6,4,2,3,5,7,0,1]

Output: 8

Explanation: n = 9 since there are 9 numbers, so all numbers are in the range [0,9]. 
8 is the missing number in the range since it does not appear in nums.
 */

using System.ComponentModel;

(int[] nums, int size) = InitiateRandomArrayWithNumbersMinusOne();

Console.WriteLine(string.Join(", ", nums));

FindMissingNumber(nums, size);


void FindMissingNumber(int[] nums, int size)
{
    // find the sum of 0 to n and sum of numbers in nums and compare.
    int expectedSum = (size * (size + 1)) / 2;

    //int actualSum = nums.Sum();
    int actualSum = 0;
    foreach (int num in nums)
    {
        actualSum += num;
    }

    Console.WriteLine($"Output : {expectedSum - actualSum}");
    
}


(int[], int) InitiateRandomArrayWithNumbersMinusOne()
{
    Console.Write("Input the number of elements to be stored in the array : ");
    int n = int.Parse(Console.ReadLine());
    int missingNum = Random.Shared.Next(0, n);
    int[] arr = new int[n];

    // To check the progress. and make sure final answer is correct.
    Console.WriteLine($"Missing number is : {missingNum}");
    
    // create array with numbers 0 to n except one missing random number.
    int index = 0;
    for (int i = 0; i <= n; i++)
    {
        if (i == missingNum) continue;
        arr[index++] = i;
    }

    // shuffle
    for (int i = arr.Length - 1; i > 0; i--)
    {
        int randIndex = Random.Shared.Next(0, i + 1);
        // tuple to swap numbers.
        (arr[i], arr[randIndex]) = (arr[randIndex], arr[i]);
    }
    Console.WriteLine();
    return (arr, n);
}