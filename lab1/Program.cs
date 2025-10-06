using System;

namespace Lab1  // або заміни на свою назву проєкту, якщо інша (наприклад TimeCalculator)
{
    public class Program
    {
        // Публічний метод, який тестуватиметься
        public static int GetFullMinutes(int seconds)
        {
            // Ділення на 60, щоб знайти повні хвилини
            int minutes = seconds / 60;
            return minutes;
        }

        // Головний метод, який запускається при виконанні програми
        static void Main(string[] args)
        {
            Console.WriteLine("Введіть кількість секунд від початку доби:");
            int seconds = int.Parse(Console.ReadLine());

            int result = GetFullMinutes(seconds);

            Console.WriteLine($"Кількість повних хвилин: {result}");
        }
    }
}
