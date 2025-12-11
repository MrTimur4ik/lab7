


int[,] matrix = {
            {1, 2, 3, 4},
            {5, 6, 7, 8},
            {9, 10, 11, 12}
        };

Console.WriteLine("матрица");

for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int b = 0; b < matrix.GetLength(1); b++)
    {
        Console.Write(matrix[i, b] + "   ");
    }
    Console.WriteLine();
}

Console.WriteLine("Четные элементы");


for (int i = 0; i < matrix.GetLength(0); i++)
{
    for (int b = 0; b < matrix.GetLength(1); b++)
    {
        if (matrix[i, b] % 2 == 0) 
        {
            Console.Write(matrix[i, b] + " ");
        }
    }
}