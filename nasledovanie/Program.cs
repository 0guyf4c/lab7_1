using System.Reflection;
using System.Threading.Channels;

Person person = new Person("Tom");
Console.WriteLine(person.Name);
person.Print();
Employee employee = new Employee("Sam", "Samsung", 25);
Console.WriteLine(employee.Company);
employee.Print();
class Person
{
    private string _name = " ";
    protected int age;
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    public void Print()
    {
        Console.WriteLine(Name);
    }
}
class Employee: Person
{
    public string Company {  get; set; }
    public Employee (string _n, string _c, int _a):base(_n)
    {
        Company = _с;
        age = _a
    }
    public double Salary()
    {
        return age * 2000;
    }
}
