namespace continueDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            continueEx();
            continueBreakEx();
        }

        private static void continueEx()
        {
            int counter = 1;

            while (counter < 10)
            {
                counter++;
                if (counter == 5)
                {
                    continue;
                }

                Console.WriteLine($"{counter}");
            }
        }

        public static void continueBreakEx()
        {
            int sum = 0;
            int num;
            do
            {
                Console.WriteLine("\n enter value for the num");
                
                num = Convert.ToInt32(Console.ReadLine());
                if (num < 0)
                {
                    Console.WriteLine("\n Negative values will be ignored");
                    continue;  
                }
                else
                {

                    sum = sum + num;
                }
                if (num == 0)
                {
                    Console.WriteLine("\n Exiting the loop! ");
                    break;
                }

            } while (true);

            Console.WriteLine($"\nthe sum of the numbers entered is {sum}");
            Console.ReadLine();
        }
    }
}
    

