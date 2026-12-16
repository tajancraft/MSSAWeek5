/*
You are climbing a staircase. It takes n steps to reach the top.
Each time you can either climb 1 or 2 steps. 
In how many distinct ways can you climb to the top?


Example 1:

Input: n = 2

Output: 2

Explanation: There are two ways to climb to the top.

1. 1 step + 1 step

2. 2 steps


Example 2:

Input: n = 3

Output: 3

Explanation: There are three ways to climb to the top.

1. 1 step + 1 step + 1 step

2. 1 step + 2 steps

3. 2 steps + 1 step
 */


Console.WriteLine("Enter the number of steps: ");
int n = int.Parse(Console.ReadLine());

Console.WriteLine($"Number of distinct ways to climb {n} steps: {ClimbStairs(n)}");

int ClimbStairs(int n)
{
    
    // distict ways to climb to the top 
    // sum of n -1 and n - 2 for n > 2
    // n = 7, 21 ways
    // 1 + 1 + 1 + 1 + 1 + 1 + 1
    // 1 + 1 + 1 + 1 + 1 + 2
    // 1 + 1 + 1 + 1 + 2 + 1
    // 1 + 1 + 1 + 2 + 1 + 1
    // 1 + 1 + 2 + 1 + 1 + 1
    // 1 + 2 + 1 + 1 + 1 + 1
    // 2 + 1 + 1 + 1 + 1 + 1
    // 1 + 1 + 1 + 2 + 2
    // 1 + 1 + 2 + 2 + 1
    // 1 + 1 + 2 + 1 + 2
    // 1 + 2 + 1 + 1 + 2
    // 1 + 2 + 1 + 2 + 1
    // 1 + 2 + 2 + 1 + 1
    // 2 + 1 + 1 + 1 + 2
    // 2 + 1 + 1 + 2 + 1
    // 2 + 1 + 2 + 1 + 1
    // 2 + 2 + 1 + 1 + 1
    // 1 + 2 + 2 + 2
    // 2 + 1 + 2 + 2
    // 2 + 2 + 1 + 2
    // 2 + 2 + 2 + 1

    int prev1 = 1; 
    int prev2 = 1; 

    for (int i = 2; i <= n; i++)
    {
        int current = prev1 + prev2;
        prev2 = prev1;
        prev1 = current;
    }

    return prev1;
    
}