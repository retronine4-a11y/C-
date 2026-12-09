namespace _01_Intro
{
    class Program
    {
        static void Task1()
        {
            Console.WriteLine("\nIt's easy to win forgiveness for being wrong; \r\nbeing right is what gets you into real trouble.\r\nBjarne Stroustrup");
        }
        static void Task2()
        {
            Console.WriteLine("\nВведіть 5 чисел: ");
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            int c = Convert.ToInt32(Console.ReadLine());
            int d = Convert.ToInt32(Console.ReadLine());
            int e = Convert.ToInt32(Console.ReadLine());
            int sum = a + b + c + d + e;
            int max = Math.Max(Math.Max(Math.Max(a, b), Math.Max(c, d)), e);
            int min = Math.Min(Math.Min(Math.Min(a, b), Math.Min(c, d)), e);
            Console.WriteLine($"Сума: {sum}");
            Console.WriteLine($"Максимум: {max}");
            Console.WriteLine($"Мінімум: {min}");
        }
        static void Task3()
        {
            Console.WriteLine("\nВведіть шестизначне число: ");
            int number = Convert.ToInt32(Console.ReadLine());
            string reverse = new string(number.ToString().ToCharArray().Reverse().ToArray());
            Console.WriteLine($"Число в зворотному порядку: {reverse}");
        }
        static void Task4()
        {
            int a = 0;
            int b = 1;
            Console.WriteLine("\nВведіть числа старт і кінець діпазону: ");
            int startNumber = Convert.ToInt32(Console.ReadLine());
            int endNumber = Convert.ToInt32(Console.ReadLine());
            while (a <= endNumber)
            {
                if (a >= startNumber)
                {
                    Console.WriteLine(a + " ");
                }

                int next = a + b;
                a = b;
                b = next;
            }
        }
        static void Task5()
        {
            int A, B;
            Console.Write("\nВведіть A: ");
            A = int.Parse(Console.ReadLine());
            Console.Write("Введіть B: ");
            B = int.Parse(Console.ReadLine());
            for (int i = A; i <= B; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }
        }
        static void Task6()
        {

            Console.Write("\nВведіть довжину лінії: ");
            int length = int.Parse(Console.ReadLine());
            Console.Write("Введіть символ заповнення: ");
            char symbol = char.Parse(Console.ReadLine());
            Console.WriteLine("Виберіть напрямок лінії:");
            Console.WriteLine("1 - Гoризонтальна");
            Console.WriteLine("2 - Вертикальна");
            Console.Write("Ваш вибір: ");
            int direction = int.Parse(Console.ReadLine());
            if (direction == 1)
            {
                for (int i = 0; i < length; i++)
                {
                    Console.Write(symbol);
                }
            }
            else if (direction == 2)
            {
                for (int i = 0; i < length; i++)
                {
                    Console.WriteLine(symbol);
                }
            }
            else
            {
                Console.WriteLine("Невірний вибір");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Введи число 1-6: ");
                ConsoleKeyInfo key = Console.ReadKey();
                if (key.Key == ConsoleKey.D1 || key.Key == ConsoleKey.NumPad1)
                    Task1();
                if (key.Key == ConsoleKey.D2 || key.Key == ConsoleKey.NumPad2)
                    Task2();
                if (key.Key == ConsoleKey.D3 || key.Key == ConsoleKey.NumPad3)
                    Task3();
                if (key.Key == ConsoleKey.D4 || key.Key == ConsoleKey.NumPad4)
                    Task4();
                if (key.Key == ConsoleKey.D5 || key.Key == ConsoleKey.NumPad5)
                    Task5();
                if (key.Key == ConsoleKey.D6 || key.Key == ConsoleKey.NumPad6)
                    Task6();
            }
        }
    }
}
