
Console.WriteLine("x\t\ty");
Console.WriteLine("-------------------");
for (double x = 1.0; x <= 3.0; x += 0.2)
    {
            double y = 3 * Math.Sin(Math.Sqrt(x)) + 0.25 * x - 3;
            Console.WriteLine($"{x:F1}\t\t{y:F4}");
    }

