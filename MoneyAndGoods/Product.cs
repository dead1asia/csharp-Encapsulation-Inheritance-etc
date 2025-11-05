using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MoneyAndGoods
{
    public class Product
    {
        
        public string ProductName { get; set; }
        public Money ProductPrice { get; set; }
        public Product(string productName, string productPrice)
        {
            ProductName = productName;
            ProductPrice = new Money(productPrice);
        }
        public void IncreasePrice()
        {
            Console.WriteLine("------------------ Увеличение цены ------------------");
            Console.Write("На сколько увеличить цену: ");
            string amount = Console.ReadLine();
            string[] cash = amount.Split(Money.separators);
            int cents = ProductPrice.Dollars * 100 + ProductPrice.Cents;
            int finalCents = cents + (int.Parse(cash[0]) * 100 + int.Parse(cash[1]));
            ProductPrice = new Money(finalCents);
        }

        public void DecreasePrice()
        {
            Console.WriteLine("------------------ Уменьшение цены ------------------");
            Console.Write("На сколько уменьшить цену: ");
            string amount = Console.ReadLine();
            string[] cash = amount.Split(Money.separators);
            int cents = ProductPrice.Dollars * 100 + ProductPrice.Cents;
            int finalCents = cents - (int.Parse(cash[0]) * 100 + int.Parse(cash[1]));
            ProductPrice = new Money(finalCents);
        }
        public void GetInfo()
        {
            Console.WriteLine($"Товар: {ProductName}\nЦена: {ProductPrice.GetSum()}\n");
        }
    }
}
