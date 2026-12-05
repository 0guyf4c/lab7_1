Console.Write("Введите наименование товара: ");
string name = Console.ReadLine()!;
Console.Write("Введите цену: ");
double price = double.Parse(Console.ReadLine()!);
Console.Write("Введите количество: ");
int quantity = int.Parse(Console.ReadLine()!);
Product product = new Product(name, price, quantity);
Console.WriteLine(product);

Console.Write("Введите наименование товара: ");
name = Console.ReadLine()!;
Console.Write("Введите цену: ");
price = double.Parse(Console.ReadLine()!);
Console.Write("Введите количество: ");
quantity = int.Parse(Console.ReadLine()!);
Console.Write("Введите год выпуска: ");
int year = int.Parse(Console.ReadLine()!);
DatedProduct datedProduct = new DatedProduct(name, price, quantity, year);
Console.WriteLine(datedProduct);

class Product
{
    public string? Name { get; set; }

    private double price;
    public double Price
    {
        get { return price; }
        set
        {
            if (value >= 0) price = value;
        }
    }

    private int quantity;
    public int Quantity
    {
        get { return quantity; }
        set
        {
            if (value >= 0) quantity = value;
        }
    }

    public Product(string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    protected virtual double Q()
    {
        return Price / Quantity;
    }

    public override string? ToString()
    {
        return $"Наименование товара: {Name}, цена товара: {Price}, " +
            $"количество товара: {Quantity}, Q = {Q():F2}";
    }
}

class DatedProduct : Product
{
    private int year;
    public int Year
    {
        get { return year; }
        set
        {
            if (value > 0 && value <= DateTime.Now.Year) year = value;
        }
    }

    public DatedProduct(string name, double price, int quantity, int year) :
        base(name, price, quantity)
    {
        Year = year;
    }

    protected override double Q()
    {
        return base.Q() + 0.5 * (DateTime.Now.Year - Year);
    }

    public override string? ToString()
    {
        return $"Наименование товара: {Name}, цена товара: {Price}, " +
            $"количество товара: {Quantity}, год выпуска товара: {Year}, Qp = {Q():F2}";
    }
}
