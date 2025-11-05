using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musical_Instrument
{
    public class Violin : MusicalInstrument
    {
        public override string Name { get; set; } = "Скрипка";
        public override string Description { get; set; } =
            "Обалденный музыкальный инструмент. Вместе с фортепиано скрипка является главным инструментом академической (классической) музыки.";
        public override string History { get; set; } =
            "С середины XVIII века скрипка составляет основу симфонического оркестра и струнного квартета." +
            "Как народный инструмент продолжает бытовать среди многих народов мира.";

        public override void Show()
        {
            Console.WriteLine($"Нам показывают инструмент, который называется {Name}");
        }
        public override void Desc()
        {
            Console.WriteLine($"Описание: {Description}");
        }
        public override void Hist()
        {
            Console.WriteLine($"История: {History}");
        }
    }
}
