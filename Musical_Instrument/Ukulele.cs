using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musical_Instrument
{
    public class Ukulele : MusicalInstrument
    {
        public override string Name { get; set; } = "Укулеле";
        public override string Description { get; set; } =
            "Маленький музыкальный инструмент ассоциирующийся у всех с Гавайскими островами.";
        public override string History { get; set; } =
            "Укулеле появилась на Гавайских островах во второй половине XIX века, куда её, под названием машети да браса" +
            "(порт. machete da braça), завезли португальцы с острова Мадейра.";

        public override void Show()
        {
            Console.WriteLine($"Гаваец выходит на сцену и начинает играть на {Name}");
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
