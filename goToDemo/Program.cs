namespace goToDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
             L1: Console.WriteLine("\n enter value in n ");
            num = Convert.ToInt32(Console.ReadLine());

            if (num == 1)
            {
                goto test;
            }
            else
            {
                goto L1;
            }


            test: Console.WriteLine("all things ar done ");
            Console.ReadLine();
        }
    }
}
