namespace forLoopDemo
{
     class Factorial
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number to find its factorial:");
            int num = Convert.ToInt32(Console.ReadLine());
            float f = 1.0F;

            for (int i = 1; i <= num; i++)

            {
                f = f * i;
            }
            Console.WriteLine($"the factorial of {num} is {f}");
            Console.ReadLine();
        }
    }
}
