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

            Console.WriteLine("Задача А. Нечётные числа:");

            int limit = 15;

            for (int number = 1; number <= limit; number += 2)
            {
                Console.WriteLine(number);
            }
            Console.WriteLine();

            Console.WriteLine("Задача Г. Пропуск кратных 3 и остановка на кратном 7:");

            for (int number = 1; number <= 50; number++)
            {
                if (number % 3 == 0)
                {
                    continue;
                }

                if (number % 7 == 0)
                {
                    Console.WriteLine($"Остановились на {number}");
                    break;
                }

                Console.WriteLine(number);
            }
            Console.WriteLine();

            Console.WriteLine("Индивидуальный вариант:");

            Console.Write("Введите свою фамилию: ");
            string surname = Console.ReadLine()!.Trim();

            if (string.IsNullOrEmpty(surname))
            {
                Console.WriteLine("Фамилия не введена. Завершение работы.");
                return;
            }

            Random rnd = new(surname.Sum(c => c) + DateTime.Now.DayOfYear);

            var assigned = Enumerable.Range(1, 10)
                .OrderBy(_ => rnd.Next())
                .Take(2)
                .OrderBy(x => x)
                .ToList();

            Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
            Console.WriteLine();

            RunVariant(assigned[0]);
            RunVariant(assigned[1]);

            Console.WriteLine("Дополнительное задание. Тренировочный план:");
            TrainingPlan();
        }

        static void RunVariant(int number)
        {
            switch (number)
            {
                case 1:
                    Variant1();
                    break;
                case 2:
                    Variant2();
                    break;
                case 3:
                    Variant3();
                    break;
                case 4:
                    Variant4();
                    break;
                case 5:
                    Variant5();
                    break;
                case 6:
                    Variant6();
                    break;
                case 7:
                    Variant7();
                    break;
                case 8:
                    Variant8();
                    break;
                case 9:
                    Variant9();
                    break;
                case 10:
                    Variant10();
                    break;
            }
        }

        static void Variant1()
        {
            Console.WriteLine("Вариант 1. Числа, кратные трём:");

            int limit = 20;

            for (int number = 1; number <= limit; number++)
            {
                if (number % 3 == 0)
                {
                    Console.WriteLine(number);
                }
            }

            Console.WriteLine();
        }

        static void Variant2()
        {
            Console.WriteLine("Вариант 2. Обратный отсчёт с шагом:");

            int start = 100;
            int step = 20;

            for (int number = start; number >= 0; number -= step)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine();
        }

        static void Variant3()
        {
            Console.WriteLine("Вариант 3. Таблица кубов:");

            int limit = 5;

            for (int number = 1; number <= limit; number++)
            {
                Console.WriteLine($"{number} -> {number * number * number}");
            }

            Console.WriteLine();
        }

        static void Variant4()
        {
            Console.WriteLine("Вариант 4. Треугольник из звёздочек:");

            int rows = 4;

            for (int row = 1; row <= rows; row++)
            {
                for (int star = 1; star <= row; star++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }

            Console.WriteLine();
        }

        static void Variant5()
        {
            Console.WriteLine("Вариант 5. Первое число, кратное 3 и 5:");

            for (int number = 1; number <= 100; number++)
            {
                if (number % 3 == 0 && number % 5 == 0)
                {
                    Console.WriteLine($"Найдено: {number}");
                    break;
                }
            }

            Console.WriteLine();
        }

        static void Variant6()
        {
            Console.WriteLine("Вариант 6. Числа от 1 до 30 без кратных четырём:");

            for (int number = 1; number <= 30; number++)
            {
                if (number % 4 == 0)
                {
                    continue;
                }

                Console.Write(number + " ");
            }

            Console.WriteLine();
            Console.WriteLine();
        }

        static void Variant7()
        {
            Console.WriteLine("Вариант 7. Таблица сложения:");

            for (int a = 1; a <= 5; a++)
            {
                for (int b = 1; b <= 5; b++)
                {
                    Console.Write($"{a}+{b}={a + b}  ");
                }

                Console.WriteLine();
            }

            Console.WriteLine();
        }

        static void Variant8()
        {
            Console.WriteLine("Вариант 8. Чётные числа в обратном порядке:");

            for (int number = 100; number >= 2; number -= 2)
            {
                Console.Write(number + " ");
            }

            Console.WriteLine();
            Console.WriteLine();
        }

        static void Variant9()
        {
            Console.WriteLine("Вариант 9. Сумма без кратных пяти:");

            int limit = 20;
            int sum = 0;

            for (int number = 1; number <= limit; number++)
            {
                if (number % 5 == 0)
                {
                    continue;
                }

                sum += number;
            }

            Console.WriteLine($"Сумма: {sum}");
            Console.WriteLine();
        }

        static void Variant10()
        {
            Console.WriteLine("Вариант 10. Пары чисел с суммой 6:");

            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    if (i + j == 6)
                    {
                        Console.WriteLine($"{i} + {j} = 6");
                        break;
                    }
                }
            }

            Console.WriteLine();
        }

        static void TrainingPlan()
        {
            Console.Write("Сколько недель тренировок: ");
            int weeks = int.Parse(Console.ReadLine() ?? "");

            int trainingDays = 0;
            bool enough = false;

            for (int week = 1; week <= weeks && !enough; week++)
            {
                for (int day = 1; day <= 7; day++)
                {
                    if (day == 7)
                    {
                        continue;
                    }

                    trainingDays++;

                    if (trainingDays == 20)
                    {
                        Console.WriteLine($"20 тренировок набрано: неделя {week}, день {day}");
                        enough = true;
                        break;
                    }
                }
            }

            if (!enough)
            {
                Console.WriteLine($"Набрано тренировок: {trainingDays}");
            }
        }
    }
}
