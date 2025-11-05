namespace Decimal_Number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Введите число: ");
                string? input = Console.ReadLine();
                DecimalNumber.Transform(input);
            }
        }
    }
}
