Console.WriteLine("Введите стоимость:");
double p = double.Parse(Console.ReadLine()!);
Console.WriteLine("Введите количество:");
double k = double.Parse(Console.ReadLine()!);
Cost cost = new Cost(p, k);
cost.Print();
class Cost
{
    private double price;
    public double Price
    {
        private get { return price; }
        set { if (value > 0) price = value; }
    }
    private double kolichestvo;
    public double Kolichestvo
    {
        private get { return kolichestvo; }
        set { if (value > 0) kolichestvo = value; }
    }
    public Cost(double _p, double _k)
    {
        Price = _p;
        Kolichestvo = _k;
    }
    private double ObCost()
    {
        return price * kolichestvo;
    }

    public void Print()
    {
        Console.WriteLine($"Цена товара {price} руб , количество {kolichestvo}, общая стоимость {ObCost()} руб");
    }
}
