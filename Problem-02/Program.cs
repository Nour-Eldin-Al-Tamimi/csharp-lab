using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
class program
{
    static void Main()
    {
        int[] num = new int[6];
        for(int i =0; i < num.Length; i++)
        {
            Console.WriteLine("enter the number "+ (i+1)+":");
            num[i] = int.Parse(Console.ReadLine());
        }

        
        // Count and display how many numbers are divisible by both 2 and 3.
        int divisible =0;
        int negative =0;
        int sum =0;
        for(int d =0; d < num.Length; d++)
        {
            if(num[d] % 2 == 0 && num[d] % 3 == 0)
            {
              divisible += 1;  
            }

             if(num[d] < 0)
            {
             negative += 1;  
            }

            if(num[d] > 0)
            {
                sum = sum + num[d];
            }

        }

        if(divisible > 1)
        {
            Console.WriteLine("there are "+divisible+" numbers that divisible by both 2 and 3");
        }
        else if(divisible == 1)
        {
            Console.WriteLine("there is only "+divisible+" number that divisible by both 2 and 3");
        }
        else
        {
            Console.WriteLine("there is no "+divisible+" numbers that divisible by both 2 and 3");
        }

        // Count and display how many numbers are strictly negative (less than 0).
           

        if(negative > 1)
        {
            Console.WriteLine("there are "+negative+" negative numbers");
        }
        else if(negative == 1)
        {
            Console.WriteLine("there is only "+negative+" negative number ");
        }
        else
        {
            Console.WriteLine("there is no "+negative+" negative numbers");
        }


        /* Calculate and display the sum of all positive numbers (greater than 0)
         in the array. If there are no positive numbers, the sum should be 0.*/


        Console.WriteLine("The sum of positive numbers is " + sum);





    }
}