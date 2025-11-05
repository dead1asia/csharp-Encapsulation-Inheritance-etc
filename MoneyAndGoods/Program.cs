namespace MoneyAndGoods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("------------------ Добавление нового товара ------------------");
            Console.Write("Введите название товара: ");
            string name = Console.ReadLine();
            Console.Write("Введите цену товара: ");
            string price = Console.ReadLine();
            var productInstance = new Product(name, price);
            productInstance.GetInfo();

            productInstance.IncreasePrice();
            productInstance.GetInfo();
            productInstance.DecreasePrice();
            productInstance.GetInfo();
        }
    }
}
