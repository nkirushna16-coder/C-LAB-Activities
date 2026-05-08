namespace Day1_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double celsius;
            double fahrenheit;

            Console.WriteLine("Temparutre Conventer");


            Console.Write("Enter temperature in Celsius: ");
             celsius =double.Parse(Console.ReadLine());

         
             fahrenheit = (celsius * 9 / 5) + 32;
            Console.WriteLine($"{celsius}°C is equal to {fahrenheit}°F");


        }
    }
}
