namespace ConsoleApp19
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int oszlopok;
            do
            {

                Console.Write("Oszlopok száma (5-70): ");
                oszlopok = int.Parse(Console.ReadLine());
            }
            while (oszlopok < 5 || oszlopok > 70);

            int sorok;
            do
            {

                Console.Write("Sorok száma (5-20): ");
                sorok = int.Parse(Console.ReadLine());
            }
            while (sorok < 5 || sorok > 20);


            int maxAkna = (sorok * oszlopok) / 10;




            int aknak;

            do
            {
                Console.Write($"Aknák száma (1-{maxAkna}): ");
                aknak = int.Parse(Console.ReadLine());

            }
            while (aknak < 1 || aknak > maxAkna);
        }
    }
}
