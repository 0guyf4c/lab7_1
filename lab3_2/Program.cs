Console.Write("Введите N: ");
int N = int.Parse(Console.ReadLine());
Console.WriteLine("Нечётные числа, кратные 5:");
for (int i = 10; i <= N; i++)
{
    if (i % 2 != 0 && i % 5 == 0)
    {
        Console.WriteLine(i);
    }
}
