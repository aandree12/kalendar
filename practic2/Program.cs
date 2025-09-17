using System;
using System.Runtime.InteropServices;

class Program
{
    static void Main()
    {
        int startDay, day;
        // Ввод начального дня недели
        Console.WriteLine("Введите номер дня недели, с которого начинается месяц (1-пн, ...7-вс)");
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out startDay) && startDay >= 1 && startDay <= 7)
                break;
            Console.WriteLine("Ошибка! Введите число от 1 до 7:");
        }
        // Ввод дня месяца
        Console.WriteLine("Введите день месяца:");
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out day) && day >= 1 && day <= 31)
                break;
            Console.WriteLine("Ошибка! Введите число от 1 до 31:");
        }

        int dayOfWeek = (startDay + day - 2) % 7 + 1;
        Console.WriteLine(dayOfWeek);
        bool isHoliday = (dayOfWeek == 6 || dayOfWeek == 7) || (day >= 1 && day <= 5) || (day >= 8 && day <= 10);

        Console.WriteLine("---Проверяем выходной ли день ---");
        Console.WriteLine(isHoliday ? "Выходной день" : "Рабочий день");
    }
}