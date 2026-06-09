namespace switchCaseInsideDoWhileLoop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a, b, c, choice;
            char ch;

            Console.WriteLine("enter values in a and b  numbers ...");
            a = Convert.ToInt32(Console.ReadLine());
            b = Convert.ToInt32(Console.ReadLine());

            do
            {
                Console.WriteLine("Enter your choice ....");
                Console.WriteLine("************************");
                Console.WriteLine("A. Addition");
                Console.WriteLine("B. Subtraction");
                Console.WriteLine("C. Multiplication");
                Console.WriteLine("D. Division");

                // choice = Convert.ToInt32(Console.ReadLine());
                ch = Convert.ToChar(Console.ReadLine().ToUpper());
                switch (ch)
                {
                    case 'A':
                        c = a + b;
                        Console.WriteLine($"The sum of {a} and {b} is {c}");
                        break;
                    case 'B':
                        c = (a > b) ? (a - b) : (b - a);
                        Console.WriteLine($"The difference of {a} and {b} is {c}");
                        break;
                    case 'C':
                        c = a * b;
                        Console.WriteLine($"The product of {a} and {b} is {c}");
                        break;
                    case 'D':
                        c = a / b;
                        Console.WriteLine($"The quotient of {a} and {b} is {c}");
                        break;
                    default:
                        Console.WriteLine("Invalid choice ...select from 1 to 4 only ");
                        break;
                }
                Console.WriteLine("Do you want to continue ? (y/n)...");
                if (Console.ReadLine() != "y")
                {
                    break;
                }
            } while (true);
        }
    }
}
