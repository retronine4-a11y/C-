using System;

class Program
{
    static void Main()
    {


        int[] arr = { 2, 5, 8, 3, 2, 7, 5, 9 };

        int even = 0;
        int odd = 0;
        int unique = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] % 2 == 0)
                even++;
            else
                odd++;

            bool isUnique = true;

            for (int j = 0; j < arr.Length; j++)
            {
                if (i != j && arr[i] == arr[j])
                {
                    isUnique = false;
                    break;
                }
            }

            if (isUnique)
                unique++;
        }

        Console.WriteLine("Масив: " + string.Join(" ", arr));
        Console.WriteLine("Кількість парних елементів: " + even);
        Console.WriteLine("Кількість непарних елементів: " + odd);
        Console.WriteLine("Кількість унікальних елементів: " + unique);


        int[] numbers = { 2, 5, 8, 3, 10, 1, 7, 4 };

        Console.Write("Введіть число: ");
        int number = Convert.ToInt32(Console.ReadLine());

        int count = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] < number)
                count++;
        }

        Console.WriteLine("Масив: " + string.Join(" ", numbers));
        Console.WriteLine("Кількість елементів, менших за " + number + ": " + count);


        Random rand = new Random();

        int[] A = new int[5];
        double[,] B = new double[3, 4];

        Console.WriteLine("Введіть 5 елементів масиву А:");

        for (int i = 0; i < A.Length; i++)
        {
            Console.Write("А[" + i + "] = ");
            A[i] = Convert.ToInt32(Console.ReadLine());
        }

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                B[i, j] = Math.Round(rand.NextDouble() * 100, 2);
            }
        }

        Console.WriteLine("\nМасив А:");

        for (int i = 0; i < A.Length; i++)
        {
            Console.Write(A[i] + " ");
        }

        Console.WriteLine("\n\nМасив В:");

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Console.Write(B[i, j] + "\t");
            }

            Console.WriteLine();
        }

        double max = A[0];
        double min = A[0];
        double sum = 0;
        double product = 1;

        int evenSum = 0;
        double oddColumnsSum = 0;

        for (int i = 0; i < A.Length; i++)
        {
            if (A[i] > max)
                max = A[i];

            if (A[i] < min)
                min = A[i];

            sum += A[i];
            product *= A[i];

            if (A[i] % 2 == 0)
                evenSum += A[i];
        }

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (B[i, j] > max)
                    max = B[i, j];

                if (B[i, j] < min)
                    min = B[i, j];

                sum += B[i, j];
                product *= B[i, j];

                if (j % 2 == 1)
                    oddColumnsSum += B[i, j];
            }
        }

        Console.WriteLine("\nМаксимальний елемент: " + max);
        Console.WriteLine("Мінімальний елемент: " + min);
        Console.WriteLine("Загальна сума елементів: " + sum);
        Console.WriteLine("Загальний добуток елементів: " + product);
        Console.WriteLine("Сума парних елементів масиву А: " + evenSum);
        Console.WriteLine("Сума непарних стовпців масиву В: " + oddColumnsSum);
    }
}