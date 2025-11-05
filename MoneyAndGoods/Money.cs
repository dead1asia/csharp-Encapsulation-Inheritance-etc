using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MoneyAndGoods
{
    public class Money
    {
        internal static readonly char[] separators = { ',', '.' };
        private int dollars;
        private int cents;
        public int Dollars
        {
            get { return dollars; }
            set
            {
                if (value < 0) throw new ArgumentException("Значение не может быть отрицательным");
                dollars = value;
            }
        }

        public int Cents
        {
            get { return cents; }
            set
            {
                cents = value;
            }
        }
        public Money(string price)
        {
            string[] cash = price.Split(separators);
            Dollars = int.Parse(cash[0]);
            if (cash.Length < 2)
            {
                Cents = 0;
            }
            else
            {
                Cents = int.Parse(cash[1]);
            }
        }
        public Money(int total)
        {
            dollars = total / 100;
            cents = total % 100;
        }
        public string GetSum()
        {
            return $"{Dollars}.{Cents} $";
        }
    }
}
