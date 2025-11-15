using System;
using System.Linq; 
using System.Threading.Tasks; 

namespace ConsoleApp22
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            int[] numbers = new int[18];

            Console.WriteLine("Початковий масив:");
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(0, 90);
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine(" ");
            Console.WriteLine("-------------------------------------");

            //1
            Task task0 = Task.Run(() =>
            {
                Console.WriteLine("Т0 початок" );
                foreach (int number in numbers)
                {
                    int a = number * number;
                    Console.WriteLine($"Поток 0: {number} * {number} = {a}");
                    //затримка
                    Task.Delay(10).Wait();
                }
                Console.WriteLine("Т0 конец");
            });

            // 2
            Task task1 = Task.Run(() =>
            {
                Console.WriteLine("Т1 початок");
                foreach (int number in numbers)
                {
                    if (number > 50)
                    {
                        Console.WriteLine($"Поток 1: число > 50: {number}");
                    }
                    // затримка
                    Task.Delay(10).Wait();
                }
                Console.WriteLine("Т1 конец");
            });

            Task.WaitAll(task0, task1);

            Console.WriteLine("-------------------------------------");
            Console.WriteLine("Осн. ПОТОК: 2 завершили роботу.");
            Console.ReadKey(); 
        }
    }
}