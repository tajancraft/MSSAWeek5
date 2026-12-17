/*
 Write a C# Sharp program to find the sum of the right diagonals of a matrix.
Test Data :
Input the size of the square matrix : 2
Input elements in the first matrix :
element - [0],[0] : 1
element - [0],[1] : 2
element - [1],[0] : 3
element - [1],[1] : 4
Expected Output :
The matrix is :
1 2
3 4
Addition of the right Diagonal elements is :5
*/

Console.WriteLine("Input the size of the square matrix :");
if (!int.TryParse(Console.ReadLine(), out int size) || size < 0)
{
    Console.WriteLine("Please enter a non-negative whole number.");
    return;
}

int[,] squareMatrix = new int[size,size];

Console.WriteLine("Input elements in the first matrix :");
for (int i = 0; i < size; i++)
{
    for (int j = 0; j < size; j++)
    {
        Console.Write($"element - [{i}][{j}] :");
        squareMatrix[i, j] = int.Parse(Console.ReadLine());
    }
}

DisplayMatrix(squareMatrix);
SumOfRightDiagonals(squareMatrix);

void DisplayMatrix(int[,] matrix)
{
    Console.WriteLine("The matrix is :");
    for (int i = 0; i < size; i++)
    {
        for (int j = 0; j < size; j++)
        {
            Console.Write($"{matrix[i,j]} ");
        }
        Console.WriteLine();
    }

}

void SumOfRightDiagonals(int[,] matrix)
{
    // 00 11 22 33 44 55 66 77 88 99 and so on.
    int sumOfDiagonals = 0;
    for (int i = 0; i < size; i++)
    {
        sumOfDiagonals += matrix[i, i];
    }
    Console.WriteLine($"Addition of the right Diagonal elements is : {sumOfDiagonals}");
}
