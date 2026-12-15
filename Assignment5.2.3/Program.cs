/*
Write a program in C# Sharp to print numbers from n to 1 using recursion.
Test Data :
How many numbers to print : 10
Expected Output :
10 9 8 7 6 5 4 3 2 1
*/

Console.Write("How many numbers to print : ");
int n = int.Parse(Console.ReadLine());
DisplayDescendingNaturalNumber(n);

// Recursion calls itself to print numbers from n to 1
void DisplayDescendingNaturalNumber(int n)
{
    if (n <= 0)
    {
        return;
    }
    // Print the number before making the recursive call to ensure numbers are printed in descending order
    Console.Write(n + " ");
    DisplayDescendingNaturalNumber(n - 1);
}