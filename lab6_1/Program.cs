int[,] matrix = new int[4, 5]
    {
        { 1, 2, 3, 4, 5 },
        { 6, 7, 8, 9, 10 },
        { 11, 12, 13, 14, 15 },
        { 16, 17, 18, 19, 20 }
    };
int[] columnSums = new int[5];
    for (int j = 0; j < 5; j++)
    {
    int sum = 0;
    for (int i = 0; i < 4; i++)
        {
            sum += matrix[i, j];
        }
    columnSums[j] = sum;
    }
Console.WriteLine("Суммы столбцов матрицы:");
for (int i = 0; i < columnSums.Length; i++)
    {
        Console.Write(columnSums[i] + " ");
    }