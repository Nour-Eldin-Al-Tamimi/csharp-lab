using System;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
class program
{
    static void Main()
    {
        // array
        int[] numbers = new int[5];
        for(int i=0; i < numbers.Length; i++)
        {
            Console.WriteLine("enter the number "+ (i+1) +":");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        // counters
        int positiveCounter =0;
        int negativeCounter =0;
        int zerosConuter =0;
        
        //chech the numbers is positive, negative or zero
        for(int j=0; j < numbers.Length; j++)
        {
            if(numbers[j] > 0)
            {
                positiveCounter++;
            }

            else if(numbers[j] < 0)
            {
                negativeCounter++;
            }

            else 
            {
                zerosConuter++;
            }
        }
        
        // print the output of the numbers typ
        Console.WriteLine("ther are " + positiveCounter + " positive numbers");
        Console.WriteLine("ther are " + negativeCounter + " negative numbers");
        Console.WriteLine("ther are " + zerosConuter + " numbers of zeros");

        // counter of the summetion of even numbers
        int evenSum =0;

        // the summetion of the even numbers in the array
        for(int s=0; s < numbers.Length; s++)
        {
            if(numbers[s] % 2 == 0 )
            {
                evenSum += numbers[s];
            }
        }
        Console.WriteLine("the summetion of even numberss is " + evenSum);
    }
}
