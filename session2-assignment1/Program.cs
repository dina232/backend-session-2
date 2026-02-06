namespace session2_assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int random_number = random.Next(1, 101);

            Console.WriteLine("guss the number between 1 and 100 ");
            
            while (true)
            {
                string input = Console.ReadLine();
                int gussedNumber;
                //Console.WriteLine(gussedNumber);error use of unassigned int 

                if (!int.TryParse(input, out gussedNumber) || gussedNumber < 1 || gussedNumber > 100)
                {
                    Console.WriteLine("Enter only an integer between 1 and 100");
                    //Console.WriteLine(gussedNumber);
                    // if input is not int gussedNumber will be 0

                }
                if (gussedNumber == random_number)
                {
                    Console.WriteLine("Exellent! you got it");
                    break;
                }
                else if(gussedNumber > random_number)
                    Console.WriteLine("so high !");
                else if (gussedNumber < random_number)
                    Console.WriteLine("so low !");


              

            }
            

        }
    }
}
