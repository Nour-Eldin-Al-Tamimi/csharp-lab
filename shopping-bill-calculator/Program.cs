using System;
using System.Security;

class Program
{
    static void Menu()
    {
        Console.WriteLine("");
        Console.WriteLine("===== Shopping Bill Calculator =====");
        Console.WriteLine("");
        Console.WriteLine("1. Display All Prices");
        Console.WriteLine("2. Calculate Total Price");
        Console.WriteLine("3. Display Highest Price");
        Console.WriteLine("4. Calculate Final Bill");
        Console.WriteLine("0. Exit");
        Console.WriteLine("");
        Console.WriteLine("Enter your choice:");
        Console.WriteLine("");
    }

    //display all prices
    static void all_prices(int[] prices)
    {
        for(int j =0; j < prices.Length; j++)
                {
                     Console.WriteLine("the price of the item "+(j+1)+ " = " + prices[j]+" EGP");
                }
    }

    //Calculate Total Price
    static int total_price(int[] prices)
    {
         int sum =0;
                for(int s =0; s < prices.Length; s++)
                {
                    sum += prices[s];
                }

                return sum;    
    }

    //Display Highest Price
    static void highest_price(int[] prices)
    {
        int highest = prices[0];
        for(int h =0; h < prices.Length; h++)
        {
            if(prices[h] > highest)
            {
                highest = prices[h];
            }
        } 

        Console.WriteLine("the Highest Price is "+highest+" EGP");
    }

    /* Calculate Final Bill
    Discount Rules:
    If the total price is 1,000 EGP or more, apply a 10% discount.
    Otherwise, apply a 5% discount. */
    static void final_bill(int[] prices)
    {
        int sum = total_price(prices);
        int bill =0;
        if(sum >= 1000)
        {
            bill = sum * 90 / 100;
        }
        else
        {
            bill = sum * 95 / 100;
        }

        Console.WriteLine("the final bill = "+ bill+ " EGP");
    }
    static void Main()
    {
        // ask for number of items
        Console.WriteLine("enter the number of purchased items:");
        int num_of_items = int.Parse(Console.ReadLine());

        // ask for the items's price
        int[] prices = new int[num_of_items];
        for(int i =0; i < num_of_items; i++)
        {
            Console.WriteLine("enter the price of item "+(i+1)+" ;");

            prices[i] = int.Parse(Console.ReadLine());
        }

        

        bool valid = true;
        while (valid)
        {
            Menu();

            // take a choice for the user
            int choice = int.Parse(Console.ReadLine());

            // display all pricese
            if(choice == 1)
            {
                all_prices(prices);
            }

            //Calculate Total Price
            else if (choice == 2)
            {
               Console.WriteLine("the total price of all items is " + total_price(prices)+" EGP");
            }

            //Display Highest Price
            else if (choice == 3)
            {
                highest_price(prices);
            }

            //Calculate Final Bill
            else if (choice == 4)
            {
                final_bill(prices);
            }

            //exit
            else if (choice == 0)
            {
                Console.WriteLine("exit the menu");
                break;
            }

            else
            {
                Console.WriteLine("invalid value, please try again");
            }


        }
    }
}
