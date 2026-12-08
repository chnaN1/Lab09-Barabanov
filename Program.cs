using System;
using System.Linq;

namespace Lab09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Шаг 1. От while к for:");

            for (int exercise = 5; exercise >= 1; exercise--)
            {
                Console.WriteLine($"Упражнение {exercise}");
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 2. Шаг цикла:");

            for (int cabinet = 5; cabinet <= 50; cabinet += 5)
            {
                Console.WriteLine($"Кабинет {cabinet}");
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 3. Вложенные циклы:");

            for (int week = 1; week <= 3; week++)
            {
                Console.WriteLine($"Неделя {week}");

                for (int day = 1; day <= 5; day++)
                {
                    Console.WriteLine($"  День {day}");
                }

                Console.WriteLine("^_^");
            }
            Console.WriteLine();

            Console.WriteLine("Шаг 4. break и continue:");

            int skipped = 0;
            int foundTicket = 0;

            for (int ticket = 1; ticket <= 20; ticket++)
            {
                if (ticket % 3 == 0)
                {
                    skipped++;
                    continue;
                }

                if (ticket % 7 == 0)
                {
                    foundTicket = ticket;
                    break;
                }
            }

            Console.WriteLine($"Пропущено билетов: {skipped}");
            Console.WriteLine($"Найден билет: {foundTicket}");
            Console.WriteLine();

            Console.WriteLine("Шаг 5. Бесконечный for:");

            int counter = 0;

            for (; ; )
            {
                counter++;

                if (counter == 3)
                {
                    Console.WriteLine($"Вышли на шаге {counter}");
                    break;
                }
            }
            Console.WriteLine();
        }
    }
}
