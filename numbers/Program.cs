using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nВыберите задание:");
            Console.WriteLine("1 - Квадраты чисел от 10 до 20");
            Console.WriteLine("2 - Сумма чисел от 1 до n");
            Console.WriteLine("3 - Числа от 20 до 50, делящиеся на 3, но не на 5");
            Console.WriteLine("4 - Вывод всех цифр числа");
            Console.WriteLine("0 - Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Squares10to20();
                    break;
                case "2":
                    SumToN();
                    break;
                case "3":
                    DivisibleNumbers();
                    break;
                case "4":
                    PrintDigits();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Некорректный выбор. Попробуйте снова.");
                    break;
            }
        }
    }

    static void Squares10to20()
    {
        Console.WriteLine("\nКвадраты чисел от 10 до 20:");
        for (int i = 10; i <= 20; i++)
        {
            Console.WriteLine($"{i}^2 = {i * i}");
        }
    }

    static void SumToN()
    {
        Console.Write("\nВведите число n: ");
        int n = int.Parse(Console.ReadLine());
        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += i;
        }
        Console.WriteLine($"Сумма чисел от 1 до {n} = {sum}");
    }

    static void DivisibleNumbers()
    {
        Console.WriteLine("\nЧисла от 20 до 50, делящиеся на 3, но не на 5:");
        for (int i = 20; i <= 50; i++)
        {
            if (i % 3 == 0 && i % 5 != 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
    }

    static void PrintDigits()
    {
        Console.Write("\nВведите число: ");
        string input = Console.ReadLine();

        Console.WriteLine("Цифры числа:");
        foreach (char c in input)
        {
            if (char.IsDigit(c))
            {
                Console.WriteLine(c);
            }
        }
    }
}