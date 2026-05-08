using System.Transactions;

namespace Day1_Activity2_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your fist name");
            string firstname = Console.ReadLine();
            Console.WriteLine("Enter your lasttname");

            string lastname = Console.ReadLine();
            Console.WriteLine("Enter your fevorite color");
            string favcolor = Console.ReadLine();

            Console.WriteLine("user bio:" + firstname + " " + lastname + "'s" + " " + "favorite color is" +" "+ favcolor + ".");

        }
    }
}
