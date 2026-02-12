using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace part_4___random_numbers_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            Random generator = new Random();
            int die1 = generator.Next((int)1.00, (int)7.00);
            int die2 = generator.Next((int)1.00, (int)7.00);

            Console.WriteLine("Press ENTER for the sum of two dice rolls.");
            Console.ReadLine();
            Console.WriteLine(die1 + " " + die2);
            Console.WriteLine((die1 + die2) / 2);

            Console.ReadLine();
            Console.Clear();

            Console.WriteLine("give me a number");
            int num1;
            if (Int32.TryParse(Console.ReadLine(), out num1))
            {
                Console.WriteLine("give me another number");
                int num2; 
                if (Int32.TryParse(Console.ReadLine(),out num2))
                {
                    int range = generator.Next(num1, num2);
                    int range2 = generator.Next(num1, num2);
                    int range3 = generator.Next(num1, num2);
                    int range4 = generator.Next(num1, num2);
                    int range5 = generator.Next(num1, num2);
                    Console.Write($"{range} {range2} {range3} {range4} {range5} ");
                }
            }
            else
            {
                Console.WriteLine("a NUMBER");
            }

        }
    }
}
