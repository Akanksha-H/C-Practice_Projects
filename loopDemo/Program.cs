namespace loopDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int counter;
            counter = 1;

            counterWithDoWhile();
            //execute only if condition is true
           // whileDemo(counter);

            //execute atleast one time
          //  doWhiledemo(counter);

            Console.ReadLine();
        }

        private static void whileDemo(int counter)
        {
            while (counter <= 100)
            {
                Console.Write($"{counter} ");
                counter++;
            }
        }

        private static void doWhiledemo(int counter)
        {
            do
            {
                Console.Write($"{counter} ");
                counter++;
            } while (counter <= 100);
         
        }

        public static void counterWithDoWhile()
        {
            Console.WriteLine("printing numbers using do while loop from 1 to 100 .and interactive..");
            int counter = 1;
            bool keepgoing = true;
            do
            {
                Console.Write($"{counter}  ");
                if (counter % 100 == 0 && counter != 0)
                {
                    Console.WriteLine("\nDo you want to continue printing next 100 numbers ? (y/n)...");
                    if (Console.ReadLine() != "y")
                    {
                        //keepgoing = false;
                        break;
                    }
                }
                counter = counter + 1;


            } while (keepgoing);
           
        }
    
    }
}
