using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using cubeDemo;

namespace printAndScanDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x, y, z;


            Console.WriteLine("Enter values in x and y ....");

            //whatever we write in command promt is string that why we need conversion
            x = Convert.ToInt32(Console.ReadLine());
            y = Convert.ToInt32(Console.ReadLine());
            z = x + y;

            //older way
            //Console.WriteLine("The sim of {0} and {1} is {2}", x,y,z);

            //new way
            Console.WriteLine($"The sum of {x} and {y} is {z}");

            Console.WriteLine($"{45.56}");
            Console.WriteLine($"The value of pi is {Math.PI}");
            Console.WriteLine($"The february month has either {28} days or {29} days");

            //ENtering values in single line
            Console.WriteLine("Enter value in single line comma saperated...");
            string input = Console.ReadLine();
            int m, n;

            m = Convert.ToInt32(input.Split(',')[0]);
            n = Convert.ToInt32(input.Split(',')[1]);

            Console.WriteLine($"The sum of {m} and {n} is {m + n}");

            Console.WriteLine("enter values in a single line your choice of delimiter...");
            string input2 = Console.ReadLine();
            int m1, n1;
            char[] chars = new char[] { ',', '.', '-', '$' };
            m1 = Convert.ToInt32(input2.Split(chars)[0]); // this will split the input string into an array of strings based on the comma separator
            n1 = Convert.ToInt32(input2.Split(chars)[1]); // this will split the input string into an array of strings based on the comma separator
            Console.WriteLine($"The sum of {m1} and {n1} is {m1 + n1}");


            //Range of data types
            float ss = 34.56F;
            double dd = 345.678;
            decimal rr = 456.67M;
            string str = "Raghavendra";
            char ch = 'e';
            bool isTrue = true;
            Console.WriteLine($"The max range of int data type is {int.MaxValue}" +
                $" and min range is {int.MinValue}");
            Console.WriteLine($"The max range of byte data type is {byte.MaxValue}" +
               $" and min range is {byte.MinValue}");

            Console.WriteLine($"{str}--{ch}--{ss}--{dd}--{rr}--{isTrue}");

            CubeFind obj = new CubeFind();
            Console.WriteLine($"Cube is {obj.cube(2)}");

            //Even after the rogram executed the command promt will stay
            Console.ReadLine();
        }
    }
}
