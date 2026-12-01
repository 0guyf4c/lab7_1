char[] text = "Привет!!! Как дела??? 123... Хорошо.".ToCharArray();
int maxLength = 0;
int currentLength = 0;
        foreach (char c in text)
        {
            if (!char.IsLetter(c))
            {
                currentLength++;
                if (currentLength > maxLength)
                {
                    maxLength = currentLength;
                }
            }
            else
            {
                currentLength = 0;
            }
        }
Console.WriteLine("Длина максимальной серии символов, отличных от букв: " + maxLength);