/*
Write a program in C# Sharp to print the first n natural number using recursion.
Test Data :
How many numbers to print : 10
Expected Output :
1 2 3 4 5 6 7 8 9 10
*/

Console.Write("How many numbers to print : ");
int n = int.Parse(Console.ReadLine());
DisplayAscendingNaturalNumber(n);

// Recursion calls itself to print the first n natural numbers
void DisplayAscendingNaturalNumber(int n)
{
    if (n <= 0)
    {
        return;
    }
    // Recursive call before printing the number to ensure numbers are printed in ascending order
    DisplayAscendingNaturalNumber(n - 1);
    Console.Write(n + " ");
}