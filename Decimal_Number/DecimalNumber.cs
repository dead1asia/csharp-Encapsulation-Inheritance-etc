using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decimal_Number
{
    public struct DecimalNumber
    {
        private static int num;
        public static void Transform(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Вы ничего не ввели");
                return;
            }
            bool check = int.TryParse(input, out num) && num >= 0;
            if (!check)
            {
                Console.WriteLine("Введена не цифра или отрицательное число");
                return;
            }
            Console.WriteLine($"Число в Binary: {ToBinary()}");
            Console.WriteLine($"Число в Octal: {ToOctal()}");
            Console.WriteLine($"Число в Hex: {ToHex()}");
        }
        public static string ToBinary()
        {
            string toBinary = Convert.ToString(num, 2);
            return toBinary;
        }
        public static string ToOctal()
        {
            string toOctal = Convert.ToString(num, 8);
            return toOctal;
        }
        public static string ToHex()
        {
            string toHex = Convert.ToString(num, 16);
            return toHex;
        }
    }
}
