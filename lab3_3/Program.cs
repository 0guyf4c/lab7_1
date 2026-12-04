Console.Write("Введите x: ");
double x = double.Parse(Console.ReadLine());
double closedForm = Math.Exp(x / 2) * (1 + x / 2 + (x * x) / 4);
Console.WriteLine($"Сумма ряда (закрытая формула): {closedForm}");
double sum = 0;
double term = 1;          
sum += term;
int n = 1;
while (n <= 20)
        {
            term = (n * n + 1) / Factorial(n) * Math.Pow(x / 2.0, n);
            sum += term;
            n++;
        }
        Console.WriteLine($"Сумма ряда (суммирование):     {sum}");
    static double Factorial(int n)
    {
        double result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }

