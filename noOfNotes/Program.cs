namespace noOfNotes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int a = 1;
            int b = 5;
            int c = 10;

            int sum = 0;

            int noOfNotes = 0;

            while(sum < 480)
            {
                sum = a + b + c;
                noOfNotes++;
                a = a + 1;
                b = b + 5;
                c = c + 10;

            }

            Console.WriteLine($"Number of notes required to make sum of 480 is {noOfNotes} and " +
                $" total notes {3 * noOfNotes}");

            Console.ReadLine();

            
        }
    }
}
