/*
Given a string s consisting of words and spaces, 
return the length of the last word in the string. 
A word is a maximal substring consisting of non-space characters only.

Example 1:

Input: s = "Hello World"
Output: 5
Explanation: The last word is "World" with length 5.
Example 2:

Input: s = " fly me to the moon "
Output: 4
Explanation: The last word is "moon" with length 4.
*/
using System;

Console.WriteLine("Write a string to test: ");
string s = Console.ReadLine();
(int lastWordLength, string lastWord) = LengthOfLastWord(s);
Console.WriteLine($"Output: {lastWordLength}");
Console.WriteLine($"The last word is \"{lastWord}\" with length: {lastWordLength}");

// using tuple to return both string and int values
(int length, string lastWord) LengthOfLastWord(string s)
{
    int length = 0;
    int i = s.Length - 1;
    // Skip trailing spaces
    while (i >= 0 && s[i] == ' ')
    {
        i--;
    }
    // Count the length of the last word
    while (i >= 0 && s[i] != ' ')
    {
        length++;
        i--;
    }
    string lastWord = s.Substring(i + 1, length);
    return (length, lastWord);
}