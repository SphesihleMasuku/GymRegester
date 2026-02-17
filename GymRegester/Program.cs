namespace GymRegester
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("********************WELOCOME TO THE EMERIS GYM********************");
            Console.WriteLine();

            Console.WriteLine(" what is your name");
            string Name = Console.ReadLine();

            Console.WriteLine(" what is your age");
            string Age= Console.ReadLine();

            Console.WriteLine(" what is your membership type e.g montly or yearly");
            string memebershipType = Console.ReadLine();

            Console.WriteLine(" Enter your start date ");
            string StartDate = Console.ReadLine();

            Console.WriteLine($"Welcome to Emeris Gym {Name} you have successfully regesterd");
            Console.WriteLine();
            Console.WriteLine($"Members name :       {Name}");
            Console.WriteLine();
            Console.WriteLine($"Members age :        {Age}");
            Console.WriteLine();
            Console.WriteLine($"Membership Type :    {memebershipType}");
            Console.WriteLine();
            Console.WriteLine($"Start Date :         {StartDate}");










        }
    }
}
