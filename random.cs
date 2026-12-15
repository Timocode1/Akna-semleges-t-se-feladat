namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Random rando = new Random();

            int db = 0;
            while (db < aknak)
            {
                int sor = rando.Next(sorok);
                int oszlop = rando.Next(oszlopok);


                if (terkep[sor, oszlop] == 0)
                {

                    terkep[sor, oszlop] = 1;
                    db++;
                }
            }


        }
    }
}
