using System;
namespace HelloApp {

    class Calculator
    {

        static void Main()
        {
            Console.WriteLine("Простой калькулятор");
            Console.WriteLine("Введите числа A и B и операцию между ними.");
            Console.Write("A:");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Операция (+,-,*,/): ");
            string opeRator = Console.ReadLine();
            Console.Write("B:");
            double b = double.Parse(Console.ReadLine());
            double result;
            switch (opeRator)
            {
                case "+": result = a + b; break;
                case "-": result = a - b; break;
                case "*": result = a * b; break;
                case "/": result = a / b; break;
                default: result = 0; break;
            }
            Console.WriteLine("Результат: " + result);
        }
    }
}