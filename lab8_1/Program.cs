Console.Write("Введите дату последнего звонка (дд.мм.гггг): ");
string dateInput = Console.ReadLine();
Console.Write("Введите время последнего звонка (чч:мм): ");
string timeInput = Console.ReadLine();
string fullInput = dateInput + " " + timeInput;
    if (DateTime.TryParse(fullInput, out DateTime lastCall))
        {
            DateTime expiration = lastCall.AddYears(1);
            Console.WriteLine();
            Console.WriteLine("Дата и время окончания действия пакета: " + expiration.ToString("дд.мм.гггг чч:мм"));
            int dayOfWeek = (int)expiration.DayOfWeek;
            if (dayOfWeek == 0) dayOfWeek = 7;
            Console.WriteLine("День недели: " + dayOfWeek + " (" + expiration.ToString("дддд") + ")");
        }
    else
        {
            Console.WriteLine("Ошибка: неверный формат даты или времени!");
        }