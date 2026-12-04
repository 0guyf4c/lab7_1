Console.Write("Введите число m: ");
int m = int.Parse(Console.ReadLine());
int[] n = { 200, 400, 600, 800, 1000 };
Console.WriteLine("Остатки от деления чётных сотен на m:");
foreach (int number in n)
{
    Console.WriteLine($"{number} % {m} = {number % m}");
}