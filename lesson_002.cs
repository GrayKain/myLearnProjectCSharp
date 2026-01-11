using System;


namespace ConsoleApp1
{
    internal class lesson_002
    {
        public static bool authorization()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Функция authorization");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Введите Имя пользователя и пароль:");
            string inputLogin = Console.ReadLine() ?? "";
            string? inputPassword = Console.ReadLine();

            try
            {
                string filePath = @"D:\learn Project\geekbrains\ConsoleApp1\otherFiles\LoginAndPass.txt";

                using (StreamReader reader = new StreamReader(filePath))
                {
                    string storedLogin = "user";
                    string? storedPassword = reader.ReadLine();
                    if (inputLogin == storedLogin && inputPassword == storedPassword)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Успех");
                        return true;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Неверный логин или пароль");
                        Console.ForegroundColor = ConsoleColor.White;
                        return false;
                    }
                }
            }
            catch
            {
                Console.WriteLine("Файл с учетными данными не найден!");
                return false;
            }
        }
        public static void myCalculator()
        {
            int firstNumber;
            int secondNumber;
            string inputOperand;
            int result = 0;

            while (true)
            {
                Console.WriteLine("Введите первое число:");
                string firstInputNumber = Console.ReadLine() ?? "0";

                if (int.TryParse(firstInputNumber, out firstNumber))
                {
                    Console.WriteLine($"Первое число: {firstNumber}");
                    break;
                }

                Console.WriteLine("Нужно указывать число");
            }

            do
            {
                Console.WriteLine("Введите операцию:");
                inputOperand = Console.ReadLine() ?? "";
            }
            while (inputOperand != "+" && inputOperand != "-" && inputOperand != "*" && inputOperand != "/");

            while (true)
            {
                Console.WriteLine("Введите второе число:");
                string secondInputNumber = Console.ReadLine() ?? "0";

                if (int.TryParse(secondInputNumber, out secondNumber))
                {
                    Console.WriteLine($"Второе число: {secondNumber}");
                    break;
                }

                Console.WriteLine("Нужно указывать число");
            }
            switch (inputOperand)
            {
                case "+":
                    result = firstNumber + secondNumber; break;
                case "-":
                    result = firstNumber - secondNumber; break;
                case "*":
                    result = firstNumber * secondNumber; break;
                case "/":
                    if (secondNumber != 0)
                    {
                        result = firstNumber / secondNumber;
                    }
                    else
                    {
                        Console.WriteLine("Делить на ноль нельзя");
                    }
                    break;
            }
            Console.WriteLine($"Результат вычисления: {firstNumber} {inputOperand} {secondNumber} = {result}");

        }

        public static void BinaryConverter()
        {
            int acceptedNumber;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Функция \"Преобразования в бинарное число\"");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Введите десятичное число:");
            
            while (true)
            {
                Console.WriteLine("Введите первое число:");
                string inputNumber = Console.ReadLine() ?? "0";

                if (int.TryParse(inputNumber, out acceptedNumber))
                {
                    Console.WriteLine($"Введено число: {inputNumber}");
                    break;
                }

                Console.WriteLine("Нужно указывать число");
            }

            static void convert(int a)
            {
                Console.Write(a);


                //if (a < b) Loop(a + 1, b);
            }

            convert(acceptedNumber);


        }



    }
}

