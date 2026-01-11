using System;
using System.Xml;

namespace ConsoleApp1
{
    internal class lesson_001
    {
        public static void Zarplata()
        {
            Console.WriteLine("Укажите доход в месяц:");
            double x = Convert.ToDouble(Console.ReadLine());
            double yearZ = x * 12;
            double weekZ = x / 4;
            double dayZ = x / 21;
            double hourZ = x / 168;
            double minutesZ = hourZ / 60;
            double secondsZ = minutesZ / 60;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Доход в месяц:" + x, ConsoleColor.Green);
            Console.WriteLine("Доход в год:" + yearZ);
            Console.WriteLine("Доход в неделю:" + weekZ);
            Console.WriteLine("Доход в день:" + dayZ);
            Console.WriteLine("Доход в час:" + hourZ);
            Console.WriteLine("Доход в минуту:" + minutesZ);
            Console.WriteLine("Доход в секунду:" + secondsZ);
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void Anketa()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Ваше имя?");
            var name = Console.ReadLine();
            Console.WriteLine("Ваша Фамилия?");
            var family = Console.ReadLine();
            Console.WriteLine("Ваш возраст?");
            var old = Console.ReadLine();
            Console.WriteLine("Ваш год рождения?");
            var year = Console.ReadLine();
            Console.WriteLine("Рост?");
            var longx = Console.ReadLine();
            Console.WriteLine("Вес?");
            var weidth = Console.ReadLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Вы указали имя:" + name + ". Фамилию:" + family + ". Возраст:" + old + ". Год рождения:" + year + ". Рост:" + longx + ". А также вес:" + weidth);
            Console.ForegroundColor = ConsoleColor.White;
        }
        public static void Summator(double numberOne, double NumberTwo)
        {
            Console.WriteLine(numberOne + NumberTwo);
        }
        public static void ax2bxc()
        {
            Console.WriteLine("Укажите x для 6x^2+15x+20:");
            double x = Convert.ToDouble(Console.ReadLine());
            double result = 6 * (x * x) + 15 * x + 20;
            Console.WriteLine("Результат выполнения функции: " + result);
        }
        public static void rechargeVar()
        {
            Console.WriteLine("Укажите первую переменную:");
            double x = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Укажите вторую переменную:");
            double y = Convert.ToDouble(Console.ReadLine());
            double z = x;
            x = y;
            y = z;
            Console.WriteLine("Переменные поменялись местами. Теперь x = " + x + ". А y теперь равен: " + y);
        }
        public static void chet_nechet()
        {
            Console.WriteLine("Укажите число, которое нужно проверить на чётность:");
            double x = Convert.ToDouble(Console.ReadLine());
            double y = x % 2;
            if (y == 0)
            {
                Console.WriteLine("Число чётное!");
            }
            else
            {
                Console.WriteLine("Число не чётное!");
            }
        }
        static void Print(string msg, int x, int y)
        {
            // Установим позицию курсора на экране
            Console.SetCursorPosition(x, y);
            Console.Write(msg);
        }

        static void Print(string msg, ConsoleColor foregroundcolor)
        {
            // Установим цвет символов
            Console.ForegroundColor = foregroundcolor;
            Console.WriteLine(msg);
            Console.ForegroundColor = ConsoleColor.White;
        }

    }
}
