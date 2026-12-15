/*
You have a long flowerbed in which some of the plots are planted, 
and some are not. However, flowers cannot be planted in adjacent plots.

Given an integer array flowerbed containing 0's and 1's, 
where 0 means empty and 1 means not empty, and an integer n, 
return true if n new flowers can be planted in the flowerbed 
without violating the no-adjacent-flowers rule and false otherwise.

Example 1:

Input: flowerbed = [1,0,0,0,1], n = 1

Output: true

Example 2:

Input: flowerbed = [1,0,0,0,1], n = 2

Output: false
 */


int newFlowers1 = 1;
int[] flowerBed1 = new int[] { 1, 0, 0, 0, 1 };

int newFlowers2 = 2;
int[] flowerBed2 = new int[] { 1, 0, 0, 0, 1 };

bool result1 = CanPlaceFlowers(flowerBed1, newFlowers1);
bool result2 = CanPlaceFlowers(flowerBed2, newFlowers2);

Console.WriteLine($"Result 1: {result1}");
Console.WriteLine($"Result 2: {result2}");


bool CanPlaceFlowers(int[] flowerbed, int n)
{
    if (n == 0) return true;

    int count = 0;
    for (int i = 0; i < flowerbed.Length; i++)
    {
        if (flowerbed[i] != 0) continue;

        bool leftEmpty = (i == 0) || flowerbed[i - 1] == 0;
        bool rightEmpty = (i == flowerbed.Length - 1) || flowerbed[i + 1] == 0;

        if (leftEmpty && rightEmpty)
        {
            flowerbed[i] = 1;   // plant here
            count++;
            if (count >= n) return true;   // early exit
        }
    }

    return false;
}