
using System;
using System.Text;

class Program
{
    static void Main()
    {
        while (true)
        {

            Console.WriteLine("1. Вставити рядок в інший рядок");
            Console.WriteLine("2. Перевірити, чи є рядок паліндромом");
            Console.WriteLine("3. Порахувати малі та великі літери");
            Console.WriteLine("4. Замінити останні три символи слів");
            Console.WriteLine("5. Знайти слово за його номером");
            Console.WriteLine("6. Замінити пробіли зірочками");
            Console.WriteLine("7. Сформувати рядок за допомогою StringBuilder");
            Console.WriteLine("0. Вихід");
            Console.Write("\nОберіть завдання: ");


            int choice = int.Parse(Console.ReadLine());

            Console.Clear();

            switch (choice)
            {
                case 1:
                    Task1();
                    break;
                case 2:
                    Task2();
                    break;
                case 3:
                    Task3();
                    break;
                case 4:
                    Task4();
                    break;
                case 5:
                    Task5();
                    break;
                case 6:
                    Task6();
                    break;
                case 7:
                    Task7();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутися до меню...");
            Console.ReadKey();
        }
    }

    static void Task1()
    {


        Console.Write("Введіть рядок: ");
        string text = Console.ReadLine();

        Console.Write("Введіть рядок для вставки: ");
        string insert = Console.ReadLine();

        Console.Write("Введіть позицію: ");
        int position = int.Parse(Console.ReadLine());

        if (position >= 0 && position <= text.Length)
        {
            text = text.Insert(position, insert);
            Console.WriteLine("Результат: " + text);
        }
        else
        {
            Console.WriteLine("Невірна позиція!");
        }
    }

    static void Task2()
    {


        Console.Write("Введіть рядок: ");
        string text = Console.ReadLine();

        string reversed = "";

        foreach (char c in text)
        {
            if (char.IsLetterOrDigit(c))
                reversed = c + reversed;
        }

        string original = "";

        foreach (char c in text)
        {
            if (char.IsLetterOrDigit(c))
                original += c;
        }

        if (original.Equals(reversed, StringComparison.OrdinalIgnoreCase))
            Console.WriteLine("Рядок є паліндромом.");
        else
            Console.WriteLine("Рядок не є паліндромом.");
    }

    static void Task3()
    {


        Console.Write("Введіть текст: ");
        string text = Console.ReadLine();

        int lower = 0;
        int upper = 0;

        foreach (char c in text)
        {
            if (char.IsLower(c))
                lower++;

            if (char.IsUpper(c))
                upper++;
        }

        if (text.Length > 0)
        {
            double lowerPercent = (double)lower / text.Length * 100;
            double upperPercent = (double)upper / text.Length * 100;

            Console.WriteLine("Рядків у нижньому регістрі: " + lower);
            Console.WriteLine("Рядків у верхньому регістрі: " + upper);
            Console.WriteLine("Відсоток рядків у нижньому регістрі: " + lowerPercent.ToString("F2") + "%");
            Console.WriteLine("Відсоток рядків у верхньому регістрі: " + upperPercent.ToString("F2") + "%");
        }
        else
        {
            Console.WriteLine("Текст порожній.");
        }
    }

    static void Task4()
    {


        Console.Write("Введіть кількість слів: ");
        int count = int.Parse(Console.ReadLine());

        string[] words = new string[count];

        for (int i = 0; i < count; i++)
        {
            Console.Write("Введіть слово " + (i + 1) + ": ");
            words[i] = Console.ReadLine();
        }

        Console.Write("Введіть довжину вибраного слова: ");
        int length = int.Parse(Console.ReadLine());

        for (int i = 0; i < count; i++)
        {
            if (words[i].Length == length && words[i].Length >= 3)
            {
                words[i] = words[i].Substring(0, words[i].Length - 3) + "$$$";
            }
        }

        Console.WriteLine("\nРезультат:");

        foreach (string word in words)
        {
            Console.WriteLine(word);
        }
    }

    static void Task5()
    {


        Console.Write("Введіть текст: ");
        string text = Console.ReadLine();

        string[] words = text.Split(
            new char[] { ' ' },
            StringSplitOptions.RemoveEmptyEntries
        );

        Console.Write("Введіть номер слова: ");
        int number = int.Parse(Console.ReadLine());

        if (number >= 1 && number <= words.Length)
        {
            Console.WriteLine("Слово: " + words[number - 1]);
            Console.WriteLine("Перша літера: " + words[number - 1][0]);
        }
        else
        {
            Console.WriteLine("Слово з таким номером не існує.");
        }
    }

    static void Task6()
    {


        Console.Write("Введіть рядок слів: ");
        string text = Console.ReadLine();

        string[] words = text.Split(
            new char[] { ' ' },
            StringSplitOptions.RemoveEmptyEntries
        );

        string result = string.Join("*", words);

        Console.WriteLine("Результат: " + result);
    }

    static void Task7()
    {


        StringBuilder result = new StringBuilder();

        Console.WriteLine("Введіть слова. Останнє слово має закінчуватися крапкою.");

        while (true)
        {
            Console.Write("Введіть слово: ");
            string word = Console.ReadLine();

            if (result.Length > 0)
                result.Append(", ");

            result.Append(word);

            if (word.EndsWith("."))
                break;
        }

        Console.WriteLine("\nРезультат: " + result);
    }
}
