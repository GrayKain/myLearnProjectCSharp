using System;
using System.Xml;
using ConsoleApp1;

namespace ConsoleApp1
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.Write(DateTime.Now);
            Console.WriteLine("######### Main program #########");
            //lesson_002.authorization();
            //lesson_002.myCalculator();
            //lesson_001.Zarplata();
            string s = "Hello, World!";
            foreach (char c in s)
                Console.Write("{0} ", c);

            BinaryConverter();


        }

    }
}

