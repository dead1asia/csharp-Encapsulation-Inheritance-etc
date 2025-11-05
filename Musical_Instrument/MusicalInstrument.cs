using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musical_Instrument
{
    public class MusicalInstrument
    {
        public virtual string Name { get; set; } = "музыкальный инструмент";
        public virtual string Description { get; set; } = "очень интересный музыкальный инструмент, больше сказать нечего";
        public virtual string History { get; set; } = "Изобретен инопланетянами 5 тысяч лет назад";

        public virtual void Show()
        {
            Console.WriteLine($"На подиуме показывают сверкающий {Name}");
        }
        public virtual void Desc()
        {
            Console.WriteLine($"Описание: {Description}");
        }
        public virtual void Hist()
        {
            Console.WriteLine($"История: {History}");
        }
    }
}
