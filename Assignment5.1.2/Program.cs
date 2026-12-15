/*
Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.

Test Data :

Enter a number: 1234

Expected Output :

The sum of the digits of the number 1234 is : 10
 */


Console.Write("Enter a number: ");
int number = int.Parse(Console.ReadLine());
Console.WriteLine();

SumOfDigits(number);

void SumOfDigits(int num)
{
    int sum = 0;
    num = Math.Abs(num); // Ensure the number is positive for digit extraction
    while (num != 0)
    {
        sum += num % 10; // Add the last digit to sum
        num /= 10; // Remove the last digit
    }
    Console.WriteLine($"The sum of the digits of the number is : {sum}");
}