using System;

namespace Bank
{
    class Program
    {
        static void Main()
        {
            int accountBalance = 100;

            Boolean isExit = false;

            while (!isExit)
            {
                Console.WriteLine($"\nAccount\n=======");
                Console.WriteLine($"1.Deposit\n2.Withdraw\n3.check Balance\n0.Exit\n");
                Console.Write($"Select number : ");

                int select = Convert.ToInt32(Console.ReadLine());
                switch (select)
                {
                    case 1:
                        Console.Write("\nEnter money to deposit : ");
                        accountBalance += Convert.ToInt32(Console.ReadLine());
                        Console.Write($"\nAccount balance is : {accountBalance}");
                        break;
                    case 2:
                        Console.Write("\nEnter money to Withdraw : ");
                        int input = Convert.ToInt32(Console.ReadLine());
                        if ((accountBalance - input) < 100)
                        {

                            Console.WriteLine("\nConnot withdraw becaurse money will less 100");
                        }
                        else
                        {
                            accountBalance -= input;
                            Console.Write($"\nAccount balance is : {accountBalance}");
                        }
                        break;
                    case 3:
                        Console.Write($"\nAccount balance is : {accountBalance}");
                        break;
                    case 0:
                        Console.WriteLine("---Exit---");
                        isExit = true;
                        break;
                }

            }
        }
    }
}