//Console.Write("Введите фио полководца:");
//string fio = Console.ReadLine()!;
//Console.Write("Введите число битв:");
//int cb = int.Parse(Console.ReadLine()!);
//Console.Write("Введите число побед:");
//int cv = int.Parse(Console.ReadLine()!);
//MilitaryCommander militaryCommander = new MilitaryCommander(fio, cb, cv);
//Console.WriteLine(militaryCommander);

//Console.Write("Введите фио полководца:");
//fio = Console.ReadLine()!;
//Console.Write("Введите число битв:");
//cb = int.Parse(Console.ReadLine()!);
//Console.Write("Введите число побед:");
//cv = int.Parse(Console.ReadLine()!);
//Console.Write("Введите число побед с меньшими силами:");
//int cvl = int.Parse(Console.ReadLine()!);
//SuperMillitary superMillitary = new SuperMillitary(fio, cb, cv, cvl);
//Console.WriteLine(superMillitary);

//class MilitaryCommander
//{
//    public string? FIO { get; set; }
//    private int numberOfBattles;
//    public int NumberOfBattles
//    {
//        get { return numberOfBattles; }
//        set
//        {
//            if (value >= 0) numberOfBattles = value;
//        }
//    }
//    private int numberOfVictories;
//    public int NumberOfVictories
//    {
//        get { return numberOfVictories; }
//        set
//        {
//            if (value >= 0) numberOfVictories = value;
//        }
//    }
//    public MilitaryCommander(string fio, int _numberOfBattles,
//        int _numberOfVictories)
//    {
//        FIO = fio;
//        NumberOfBattles = _numberOfBattles;
//        NumberOfVictories = _numberOfVictories;
//    }
//    protected virtual double Effect()
//    {
//        return (double)(NumberOfVictories * NumberOfVictories) / NumberOfBattles;
//    }

//    public override string? ToString()
//    {
//        return $"Фамилия:{FIO}, количество битв:{NumberOfBattles}," +
//            $" количество побед: {NumberOfVictories}, эффективность {Effect}";
//    }
//}

//class SuperMillitary : MilitaryCommander
//{
//    private int numberOfVictoriesLess;
//    public int NumberOfVictoriesLess
//    {
//        get { return numberOfVictoriesLess; }
//        set
//        {
//            if (value >= 0) numberOfVictoriesLess = value;
//        }
//    }
//    public SuperMillitary(string fio, int _numberOfBattles,
//        int _numberOfVictories, int _numberOfVictoriesLess) :
//        base(fio, _numberOfBattles, _numberOfVictories)
//    {
//        NumberOfVictoriesLess = _numberOfVictoriesLess;
//    }

//    public override string? ToString()
//    {
//        return $"Фамилия:{FIO}, количество битв:{NumberOfBattles}," +
//            $" количество побед: {NumberOfVictories}, эффективность {Effect}";
//    }

//    //protected override double Effect()
//    //{
//    //    return (double)(NumberOfVictoriesLess * NumberOfVictoriesLess) / NumberOfVictories + base.Effect();
//    //}
//    //protected override double ProductQuality()
//    //{
//    //    return base.ProductQuality
//    //}
//}