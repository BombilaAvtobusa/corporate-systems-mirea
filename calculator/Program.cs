using System;

class Program
{
    static double? memory = null;
    
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nВыберите операцию:");
            Console.WriteLine("1. +");
            Console.WriteLine("2. -");
            Console.WriteLine("3. *");
            Console.WriteLine("4. /");
            Console.WriteLine("5. %");
            Console.WriteLine("6. Квадратный корень из x");
            Console.WriteLine("7. 1/x");
            Console.WriteLine("8. x^2");
            Console.WriteLine("9. Memory");
            Console.WriteLine("10. Выход");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": Addition(); break;
                case "2": Subtraction(); break;
                case "3": Multiplication(); break;
                case "4": Division(); break;
                case "5": Leftover(); break;
                case "6": SquareRoot(); break;
                case "7": OnebyX(); break;
                case "8": Power(); break;
                case "9": MemoryOperations(); break;
                case "10": return;
                default: Console.WriteLine("Неверный ввод!"); break;
            }
        }
    }
    
    static double GetNumber(string message)
    {
        double number;
        Console.Write(message);
        while (!double.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Ошибка ввода! Введите число: ");
        }
        return number;
    }
    
    static void Addition()
    {
        double a = GetNumber("Введите первое число: ");
        double b = GetNumber("Введите второе число: ");
        Console.WriteLine($"Результат: {a} + {b} = {a + b}");
    }
    
    static void Subtraction()
    {
        double a = GetNumber("Введите первое число: ");
        double b = GetNumber("Введите второе число: ");
        Console.WriteLine($"Результат: {a} - {b} = {a - b}");
    }
    
    static void Multiplication()
    {
        double a = GetNumber("Введите первое число: ");
        double b = GetNumber("Введите второе число: ");
        Console.WriteLine($"Результат: {a} * {b} = {a * b}");
    }

    static void Leftover()
    {
    double a = GetNumber("Введите делимое: ");
    double b;
    do
    {
        b = GetNumber("Введите делитель (не ноль): ");
    } while (b == 0);
    Console.WriteLine($"Результат: {a} % {b} = {a % b}");
    }
    
    static void Division()
    {
        double a = GetNumber("Введите делимое: ");
        double b;
        do
        {
            b = GetNumber("Введите делитель (не ноль): ");
        } while (b == 0);
        Console.WriteLine($"Результат: {a} / {b} = {a / b}");
    }
    
    static void SquareRoot()
    {
        double num;
        do
        {
            num = GetNumber("Введите неотрицательное число: ");
        } while (num < 0);
        Console.WriteLine($"Результат: корень из {num} = {Math.Sqrt(num)}");
    }

    static void Power()
    {
        double Num = GetNumber("Введите число: ");
        Console.WriteLine($"Результат: {Num}^2 = {Math.Pow(Num, 2)}");
    }
    
    static void OnebyX()
    {
        double num;
        do
        {
            num = GetNumber("Введите число (не ноль): ");
        } while (num == 0);
        Console.WriteLine($"Результат: 1 / {num} = {1 / num}");
    }

    static void MemoryOperations()
    {
        Console.WriteLine("\nОперации с памятью:");
        Console.WriteLine("1. MC");
        Console.WriteLine("2. MS");
        Console.WriteLine("3. M+");
        Console.WriteLine("4. M-");

        string memChoice = Console.ReadLine();

        switch (memChoice)
        {
            case "1": 
                memory = null;
                Console.WriteLine("Память очищена");
                break;
            case "2": 
                memory = GetNumber("Введите значение для сохранения: ");
                Console.WriteLine("Значение сохранено в памяти");
                break;
            case "3": 
                if (memory.HasValue)
                {
                    double value = GetNumber("Введите значение для добавления: ");
                    memory += value;
                    Console.WriteLine("Значение добавлено к памяти");
                }
                else
                {
                    Console.WriteLine("Ошибка: память пуста!");
                }
                break;
            case "4": 
                if (memory.HasValue)
                {
                    double value = GetNumber("Введите значение для вычитания: ");
                    memory -= value;
                    Console.WriteLine("Значение вычтено из памяти");
                }
                else
                {
                    Console.WriteLine("Ошибка: память пуста!");
                }
                break;
            default:
                Console.WriteLine("Неверный выбор!");
                break;
        }
    }
}