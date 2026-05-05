using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @while
{
    internal class Program
    {
        static void Main(string[] args)
        {
            targil7();
        }
        static void targil1()
        {

            {
                Console.Write("Enter a number: ");
                int num = int.Parse(Console.ReadLine());
                int count = 0, sum = 0;
                while (num > 0)
                {
                    sum = num % 10;
                    count++;
                    num /= 10;
                    Console.WriteLine(count % 2 == 0 ? "zogi" : "ei zogi ");
                    Console.WriteLine("Sum: {0}", sum);

                }
            }


        }
        static void targil2()
        {
            Console.Write("Enter a positive number: ");
            int num = int.Parse(Console.ReadLine());
            int power = 1;
            while (power <= num)
            {
                power *= 2;
            }
            Console.WriteLine("The smallest power big then {0} is: {1}", num, power);
        }

        static void targil3()
        {
            Console.Write("Enter a positive number: ");
            int num = int.Parse(Console.ReadLine());
            int power = 1;
            while (power < num)
            {
                Console.WriteLine(power);
                power *= 2;
            }



        }
        static void targil4()
        {
            Console.Write("Enter number a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Enter number b (smaller than a): ");
            int b = int.Parse(Console.ReadLine());
            int quotient = 0;
            int remainder = a;
            while (remainder >= b)
            {
                remainder = remainder - b;
                quotient++;
            }
            Console.WriteLine("The quotient is: {0}", quotient);
            Console.WriteLine("The remainder is: {0}", remainder);

        }
        static void targil5()
        {
            Console.Write("Enter a positive integer: ");
            int num = int.Parse(Console.ReadLine());
            int count = 0;
            Console.WriteLine("The divisors of {0} are:", num);
            for (int i = 1; i <= num; i++)
            {
                if (num % i == 0)
                {
                    Console.WriteLine(i);
                    count++;
                }
            }

            Console.WriteLine("Total number of divisors: {0}", count);
        }
        
        static void targil6()
        {
            Console.Write("Enter a positive integer: ");
            int num = int.Parse(Console.ReadLine());
            int maxDigit = 0;
            int minDigit = 9;
            if (num == 0)
            {
                maxDigit = 0;
                minDigit = 0;
            }
            while (num > 0)
            {
                int currentDigit = num % 10;

                if (currentDigit > maxDigit)
                {
                    maxDigit = currentDigit;
                }

                if (currentDigit < minDigit)
                {
                    minDigit = currentDigit;
                }

                num /= 10;
            }
            Console.WriteLine("Max: {0}", maxDigit);
            Console.WriteLine("Min: {0}", minDigit);



        }
         static void targil7()
        {
            Console.Write("Enter first number: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Enter second number: ");
            int b = int.Parse(Console.ReadLine());
            int gcd = a < b ? a : b;
           while (a % gcd != 0 || b % gcd != 0)
            {
                gcd--;
            }
            Console.WriteLine("The greatest common divisor is: {0}", gcd);




        }
         static void targil8()
        {
  
                bool allSingleDigit = true;
                Console.WriteLine("Enter positive integers (enter 0 or negative to stop):");
                int num = int.Parse(Console.ReadLine());


                while (num > 0)
                {
                    if (num > 9)
                    {
                        allSingleDigit = false;
                    }

                    num = int.Parse(Console.ReadLine());
                }
                if (allSingleDigit)
                {
                    Console.WriteLine("Yes, all numbers were single digits.");
                }
                else
                {
                    Console.WriteLine("No, there was at least one number that was not a single digit.");
                }
            
        


        }
         static void targil9()
        {
            int countAll = 0;
            int countevenposition = 0;
            int sumdoubledigiteven = 0;
            Console.Write("Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            while (num > 0)
            {
                countAll++;

                if (countAll % 2 == 0)
                {
                    countevenposition++;
                }

                if (num >= 10 && num <= 99 && num % 2 == 0)
                {
                    sumdoubledigiteven += num;
                }

                num = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("Even positions: {0}", countevenposition);
            Console.WriteLine("Sum: {0}", sumdoubledigiteven);
        }
         static void targil10()
        {
            int countoddsum = 0;
            for (int i = 1; i <= 50; i++)
            {
                Console.Write("Enter number {0}: ", i);
                int num = int.Parse(Console.ReadLine());

                int temp = num;
                int digitSum = 0;

                while (temp > 0)
                {
                    digitSum += temp % 10;
                    temp /= 10;
                }
                if (digitSum % 2 != 0)
                {
                    countoddsum++;
                }
            }
            Console.WriteLine("Total numbers with odd digit sum: {0}", countoddsum);

        }   


    }
}
