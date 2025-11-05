using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Musical_Instrument
{
    public class Cello : MusicalInstrument
    {
        public override string Name { get; set; } = "Виолончель";
        public override string Description { get; set; } = "Смычковый музыкальный инструмент с 4-мя струнами";
        public override string History { get; set; } =
            "Появление виолончели относится к началу XVI века." +
            "Первоначально она применялась как басовый инструмент для сопровождения пения.";

        public override void Show()
        {
            Console.WriteLine($"На подиуме показывают прекрасную {Name}");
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
