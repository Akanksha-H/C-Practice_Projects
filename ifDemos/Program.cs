namespace ifDemos
{
    class Program
    {
        static void Main(string[] args)
        {
            //ifdemo();
            elseIfLadder();

            elseIfLadder2();

            Console.ReadLine();
        }

        private static void elseIfLadder2()
        {
            int x, y;
            Console.WriteLine("enter the x and y coordinates of the point ...");
            x = Convert.ToInt32(Console.ReadLine());
            y = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"the point ({x}, {y}) lies in the ...");
            if (x == 0)
                if (y == 0)
                    Console.WriteLine("origin");
                else
                    Console.WriteLine("y axis");
            else if (y == 0)
                Console.WriteLine("x axis");

            if (x > 0)
                if (y > 0)
                    Console.WriteLine("1st quadrant");
                else
                    Console.WriteLine("4th quadrant");
            else
              if (y > 0)
                Console.WriteLine("2nd quadrant");
            else
                Console.WriteLine("3rd quadrant");
        }

        private static void elseIfLadder()
        {
            int a, b, c, d;

            Console.WriteLine("Enter 4 numbers");

            a = Convert.ToInt32(Console.ReadLine());
            b = Convert.ToInt32(Console.ReadLine());
            c = Convert.ToInt32(Console.ReadLine());
            d = Convert.ToInt32(Console.ReadLine());

            if ((a > b) && (a > c) && (a > d))
            {
                Console.WriteLine($"Largest number among {a}, {b}, {c} and {d} is {a}");
            }
            else if ((b > c) && (b > d))
            {
                Console.WriteLine($"Largest number among {a}, {b}, {c} and {d} is {b}");

            }
            else if (c > d)
            {
                Console.WriteLine($"Largest number among {a}, {b}, {c} and {d} is {c}");

            }
            else
            {
                Console.WriteLine($"Largest number among {a}, {b}, {c} and {d} is {d}");

            }
        }

        public static void ifdemo()
        {
            int a, b, c, d, largest;

            Console.WriteLine("Enter 4 numbers");

            a = Convert.ToInt32(Console.ReadLine());
            b = Convert.ToInt32(Console.ReadLine());
            c = Convert.ToInt32(Console.ReadLine());
            d = Convert.ToInt32(Console.ReadLine());

            largest = a;

            if (largest < b)
            {
                largest = b;
            }
            if (largest > c)
            {
                largest = c;
            }
            if (largest < d)
            {
                largest = d;
            }

            Console.WriteLine($"the largest value is {largest}");
           
        }
    }
}
