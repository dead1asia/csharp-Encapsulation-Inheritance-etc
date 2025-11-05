using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musical_Instrument
{
    public class Trombone : MusicalInstrument
    {
        public override string Name { get; set; } = "Тромбон";
        public override string Description { get; set; } =
            "Медный духовой музыкальный инструмент, отличительной особенностью которого является наличие передвижной кулисы";
        public override string History { get; set; } =
            "Появление тромбона относится к XV веку." +
            "Принято считать, что непосредственными предшественниками этого инструмента были кулисные трубы.";

        public override void Show()
        {
            Console.WriteLine($"На подиуме показывают шикарный {Name} :D");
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
