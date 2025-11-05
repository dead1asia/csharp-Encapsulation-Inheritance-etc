namespace Musical_Instrument
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<MusicalInstrument> orchestra = [new MusicalInstrument(), new Violin(), new Trombone(),new Ukulele(), new Cello()];
            foreach (var instr in orchestra)
            {
                Console.WriteLine("-----------------------------------------------------");
                instr.Show();
                instr.Desc();
                instr.Hist();
                Console.WriteLine("-----------------------------------------------------");
            }
        }
    }
}
