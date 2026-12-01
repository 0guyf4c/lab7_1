Console.WriteLine("Четырёхзначные счастливые номера:");
for (int number = 1000; number <= 9999; number++)
        {
            int firstTwo = number / 100;
            int lastTwo = number % 100;
            if (SumOfDigits(firstTwo) == SumOfDigits(lastTwo))
            {
                Console.WriteLine(number);
            }
        }
static int SumOfDigits(int num)
    {
        return num / 10 + num % 10;
    }
