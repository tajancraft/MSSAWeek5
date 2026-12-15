/*
Write a program in C# Sharp to check whether a given string is Palindrome or not 
using recursion.
Test Data :
Input a string : RADAR
Expected Output :
The string is Palindrome.
*/

Console.Write("Input a string : ");
string myString = Console.ReadLine();
IsPalindrome(myString.ToUpper());

void IsPalindrome(string str)
{
    if (str.Length <= 1)
    {
        Console.WriteLine("The string is Palindrome.");
        return;
    }
    if (str[0] != str[str.Length - 1])
    {
        Console.WriteLine("The string is not Palindrome.");
        return;
    }
    IsPalindrome(str.Substring(1, str.Length - 2));
}