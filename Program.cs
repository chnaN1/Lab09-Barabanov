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
        }
    }
}
