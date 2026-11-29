using System;

class Program
{
    static void Main()
    {
        int[] num = new int[6];

        // Read 6 integer numbers
        for (int i = 0; i < num.Length; i++)
        {
            Console.Write("Enter number " + (i + 1) + ": ");
            num[i] = int.Parse(Console.ReadLine()!);
        }

        int divisible = 0;
        int negative = 0;
        int sum = 0;

        // Analyze the array using one loop
        for (int i = 0; i < num.Length; i++)
        {
            if (num[i] % 2 == 0 && num[i] % 3 == 0)
            {
                divisible++;
            }

            if (num[i] < 0)
            {
                negative++;
            }

            if (num[i] > 0)
            {
                sum += num[i];
            }
        }

        // Display the results
        Console.WriteLine("Numbers divisible by both 2 and 3: " + divisible);
        Console.WriteLine("Negative numbers: " + negative);
        Console.WriteLine("Sum of positive numbers: " + sum);
    }
}