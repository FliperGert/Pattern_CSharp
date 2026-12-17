using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool work = true;

            while (work)
            {
                Console.Clear();
                PrintMenu();

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            RunTask1();
                            break;
                        case "2":
                            RunTask2();
                            break;
                        case "3":
                            RunTask3();
                            break;
                        case "4":
                            RunTask4();
                            break;
                        case "5":
                            RunTask5();
                            break;
                        case "0":
                            work = false;
                            Console.WriteLine("Выход из программы...");
                            break;
                        default:
                            Console.WriteLine("Ошибка: выберите пункт меню от 0 до 5.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка выполнения: {ex.Message}");
                }

                if (work)
                {
                    Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Демонстрация работы Задания 1 (делегаты и калькулятор).
        /// </summary>
        private static void RunTask1()
        {
            Sum sum = new Sum();
            Subtraction sub = new Subtraction();
            Multi multi = new Multi();

            MathOperation opSum = sum.Calculate;
            MathOperation opSub = sub.Calculate;
            MathOperation opMulti = multi.Calculate;

            int a = 12;
            int b = 4;

            Console.WriteLine($"Прямой вызов делегатов для чисел {a} и {b}:");
            Console.WriteLine($"Сложение: {opSum(a, b)}");
            Console.WriteLine($"Вычитание: {opSub(a, b)}");
            Console.WriteLine($"Умножение: {opMulti(a, b)}");

            Console.WriteLine("\n---\n");

            Console.WriteLine("Вызов через метод Calculator.Calculate:");
            Console.WriteLine($"Сложение: {Calculator.Calculate(a, b, opSum)}");
            Console.WriteLine($"Вычитание: {Calculator.Calculate(a, b, opSub)}");
            Console.WriteLine($"Умножение: {Calculator.Calculate(a, b, opMulti)}");
        }

        /// <summary>
        /// Демонстрация работы Задания 2 (расширяющие методы для string и List).
        /// </summary>
        private static void RunTask2()
        {
            string word1 = "шалаш";
            string word2 = "программа";

            Console.WriteLine($"Строка \"{word1}\" палиндром? -> {word1.IsPalindrome()}");
            Console.WriteLine($"Строка \"{word2}\" палиндром? -> {word2.IsPalindrome()}");

            Console.WriteLine("\n---\n");

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 10 };
            Console.WriteLine($"Список: {string.Join(", ", numbers)}");
            Console.WriteLine($"Сумма чётных элементов: {numbers.SumEven()}");
        }

        /// <summary>
        /// Демонстрация работы Задания 3 (анонимные типы).
        /// </summary>
        private static void RunTask3()
        {
            Book book = new Book("Война и мир", "Лев Николаевич Толстой", 1954);

            Console.WriteLine(book);

            var res = new { book.Title, book.Author };

            Console.WriteLine($"{res.Title}, {res.Author}");

            Console.WriteLine("\n---\n");

            Random random = new Random();
            var res1 = new[]
            {
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100) },
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100) },
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100) },
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100) },
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100) }
            };

            foreach (var point in res1)
            {
                Console.WriteLine($"X = {point.X}, Y = {point.Y}");
            }
        }

        /// <summary>
        /// Демонстрация работы Задания 4 (кот, интерфейс IMeowable и подсчёт мяуканий).
        /// </summary>
        private static void RunTask4()
        {
            Cat cat = new Cat("Барсик");
            cat.Meow();
            cat.Meow(3);
            Console.WriteLine("\n---\n");

            Cat cat1 = new Cat("Рыжик");
            Jackdaw jackdaw = new Jackdaw();
            CollectorMeow.AllMeowableDoMeow(new List<IMeowable>() { cat, cat1, jackdaw });
            Console.WriteLine("\n---\n");

            MeowCounter barsicCount = new MeowCounter(cat);
            MeowCounter rishikCount = new MeowCounter(cat1);
            CollectorMeow.AllMeowableDoMeow(new List<IMeowable>() { barsicCount, rishikCount });
            barsicCount.Meow();
            barsicCount.Meow();
            Console.WriteLine($"{cat.Name} - {barsicCount.Count} мяукнул");
            Console.WriteLine($"{cat1.Name} - {rishikCount.Count} мяукнул");
        }

        /// <summary>
        /// Демонстрация работы Задания 5 (дроби, сравнение, клонирование и кэширование).
        /// </summary>
        private static void RunTask5()
        {
            Fraction f1 = new Fraction(1, 3);
            Fraction f2 = new Fraction(2, 3);
            Fraction f3 = new Fraction(3, 4);

            Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
            Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
            Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
            Console.WriteLine($"{f1} / {f2} = {f1 / f2}");

            Fraction exprResult = (f1 + f2) / f3 - 5;
            Console.WriteLine($"({f1} + {f2}) / {f3} - 5 = {exprResult}");

            Console.WriteLine("\n---\n");

            Fraction f1Copy = (Fraction)f1.Clone();
            Console.WriteLine($"Оригинал: {f1}, Клон: {f1Copy}");
            Console.WriteLine($"f1.Equals(f1Copy): {f1.Equals(f1Copy)}");

            Console.WriteLine("\n---\n");

            CachedFraction cached = new CachedFraction(f3);
            Console.WriteLine($"Дробь {cached}, вещественное значение: {cached.GetDoubleValue()}");
            cached.SetNumeration(6);
            Console.WriteLine($"После изменения числителя на 6 ({cached}): {cached.GetDoubleValue()}");
        }

        /// <summary>
        /// Выводит главное меню в консоль.
        /// </summary>
        private static void PrintMenu()
        {
            Console.WriteLine("=== Лабораторная работа №6 ===");
            Console.WriteLine("1. Задание 1 — Калькулятор");
            Console.WriteLine("2. Задание 2 — Расширяющие методы");
            Console.WriteLine("3. Задание 3 — Анонимные типы");
            Console.WriteLine("4. Задание 4 — Кот и мяуканье");
            Console.WriteLine("5. Задание 5 — Дроби");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");
        }
    }
}
