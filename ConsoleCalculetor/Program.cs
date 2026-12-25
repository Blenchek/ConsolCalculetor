using System;

class Program
{
    static void Main()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n === Calculator ===");
            Console.WriteLine("1.Сложение");
            Console.WriteLine("2.Вычитание");
            Console.WriteLine("3.Умножение");
            Console.WriteLine("4.Деление");
            Console.WriteLine("0.Выход");
            Console.Write("Выберите действие: ");

            string input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Ошибка! Введите номер пункта.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Введите первое число: ");

                    if (!double.TryParse(Console.ReadLine(), out double firstNumber))
                    {
                        Console.WriteLine("Ошибка! Введите корректное число.");
                        break;
                    }

                    Console.Write("Введите второе число: ");

                    if (!double.TryParse(Console.ReadLine(), out double secondNumber))
                    {
                        Console.WriteLine("Ошибка! Введите корректное число.");
                        break;
                    }

                    double sum = Addition(firstNumber, secondNumber);

                    Console.WriteLine($"Результат: { sum}");
                    break;

                case 2:
                    Console.Write("Введите первое число: ");

                    if (!double.TryParse(Console.ReadLine(), out double subfirstNumber))
                    {
                        Console.WriteLine("Ошибка! Введите корректное число.");
                        break;
                    }

                    Console.Write("Введите второе число: ");

                    if (!double.TryParse(Console.ReadLine(), out double subsecondNumber))
                    {
                        Console.WriteLine("Ошибка! Введите корректное число.");
                        break;
                    }

                    double difference = Subtraction(subfirstNumber, subsecondNumber);

                    Console.WriteLine($"Результат: { difference}");
                    break;

                case 3:
                    Console.Write("Введите первое число: ");

                    if (!double.TryParse(Console.ReadLine(), out double multFirstNumber))
                    {
                        Console.WriteLine("Ошибка! Введите корректное число.");
                        break;
                    }

                    Console.Write("Введите второе число: ");

                    if (!double.TryParse(Console.ReadLine(), out double multSecondNumber))
                    {
                        Console.WriteLine("Ошибка! Введите корректное число.");
                        break;
                    }

                    double product = Multiplication(multFirstNumber, multSecondNumber);

                    Console.WriteLine($"Результат: { product}");
                    break;

                case 4:
                    Console.Write("Введите первое число: ");

                    if (!double.TryParse(Console.ReadLine(), out double divFirstNumber))
                    {
                        Console.WriteLine("Ошибка! Введите корректное число.");
                        break;
                    }

                    Console.Write("Введите второе число: ");

                    if (!double.TryParse(Console.ReadLine(), out double divSecondNumber))
                    {
                        Console.WriteLine("Ошибка! Введите корректное число.");
                        break;
                    }

                    if (divSecondNumber == 0)
                    {
                        Console.WriteLine("Ошибка! На ноль делить нельзя.");
                        break;
                    }

                    double quotient = Division(divFirstNumber, divSecondNumber);

                    Console.WriteLine($"Результат: { quotient}");
                    break;

                case 0:
                    isRunning = false;
                    Console.WriteLine("Программа завершена.");
                    break;

                default:
                    Console.WriteLine("Ошибка! Такого пункта меню нет.");
                    break;
            }
        }
    }
    static double Addition(double firstNumber, double secondNumber)
    {
        return firstNumber + secondNumber;
    }
    static double Subtraction (double firstNumber, double secondNumber)
    {
        return firstNumber - secondNumber;
    }
    static double Multiplication(double firstNumber, double secondNumber)
    {
        return firstNumber * secondNumber;
    }
    static double Division(double firstNumber, double secondNumber)
    {
        return firstNumber / secondNumber;
    }
}