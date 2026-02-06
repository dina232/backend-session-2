namespace session2_assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an integer number to get its factorial ");
            string input = Console.ReadLine();
            int theNumber;
            if (int.TryParse(input, out theNumber))
            {
                double theFactorial = 1;
                for (int i = 2; i <= theNumber; i++)
                {
                    theFactorial = theFactorial * i;
                }
                Console.WriteLine(theNumber + "! = " + theFactorial);
            }
            else
                Console.WriteLine("Enter a valid integer number");
        }
        }
    }

