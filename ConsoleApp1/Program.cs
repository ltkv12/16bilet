using System;

namespace MonthInput
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] months = { "Январь", "Февраль", "Март", "Апрель",
                               "Май", "Июнь", "Июль", "Август",
                               "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };

            int monthNumber = 0;
            bool validInput = false;

            while (!validInput)
            {
                Console.Write("Введите номер месяца (1-12): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out monthNumber))
                {
                    if (monthNumber >= 1 && monthNumber <= 12)
                    {
                        validInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Число должно быть от 1 до 12.\n");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введите целое число!\n");
                }
            }

            Console.WriteLine($"Выбран месяц: {months[monthNumber - 1]}");
            Console.ReadKey();
        }
    }
}