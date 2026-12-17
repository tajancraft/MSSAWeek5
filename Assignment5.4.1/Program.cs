/*
Write a program in C# Sharp to display the individual digits of a given number using recursion.
Test Data :
Input any number : 1234
Expected Output :
The digits in the number 1234 are : 1 2 3 4
*/


Console.Write("Input any number : ");

if (!int.TryParse(Console.ReadLine(), out int number) || number < 0)
{
    Console.WriteLine("Please enter a non-negative whole number.");
    return;
}

Console.Write($"The digits in the number {number} are : ");
DisplayDigits(number);

static void DisplayDigits(int number)
{
    if (number >= 10)
    {
        DisplayDigits(number / 10);
    }
    Console.Write($"{number % 10} ");

}