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

        private static void RunTask1()
        {

        }

        private static void RunTask2()
        {

        }

        private static void RunTask3()
        {
            Book book = new Book("Война и мир", "Лев Николаевич Толстой",
                1954);

            Console.WriteLine(book);

            var res = new { book.Title, book.Author };

            Console.WriteLine(res.Title, res.Author);

            Console.WriteLine("\n---\n");

            Random random = new Random();
            var res1 = new[]
            {
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100)},
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100)},
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100)},
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100)},
                new { X = random.Next(-100, 100), Y = random.Next(-100, 100)}
            };

            foreach (var point in res1)
            {
                Console.WriteLine($"X = {point.X}, Y = {point.Y}");
            }
        }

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

        private static void RunTask5()
        {

        }

        private static void PrintMenu()
        {

        }
    }
        
}
    

