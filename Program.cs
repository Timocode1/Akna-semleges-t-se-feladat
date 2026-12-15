using System;

class Program
{
    static void Main()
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



        int[,] terkep = new int[sorok, oszlopok];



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



        int lovesek = 0;
        int talalatok = 0;
        string uzenet = "";


        while (talalatok < aknak)
        {
            Console.Clear();

            double hatekonysag = 0;

            if (lovesek > 0)
            {
                hatekonysag = 100.0 * talalatok / lovesek;
            }

            Console.WriteLine("AKNA SEMLEGESÍTÉS");
            Console.Write($"Lövések: {lovesek}     |   ");
            Console.Write($"Megmaradt aknák: {aknak - talalatok}   |   ");
            Console.Write($"Hatékonyság: {hatekonysag:F0}%");

            Console.WriteLine();
            Console.WriteLine(uzenet);
            Console.WriteLine();

            Console.WriteLine("Lövés oszlopa: ");
            string be = Console.ReadLine().ToLower();

            if (be == "exit")
            {
                Console.WriteLine("Kilépett a játékból.");
                return;
            }

            if (be == "map")
            {


                TerkepKirajzolas(terkep);
                Console.ReadKey();
                continue;
            }

            int lovesX = int.Parse(be);

            Console.Write("Lövés sora: ");
            be = Console.ReadLine().ToLower();

            if (be == "exit")
            {
                Console.WriteLine("Kilépett a játékból.");

                return;
            }

            if (be == "map")
            {
                TerkepKirajzolas(terkep);
                Console.ReadKey();

                continue;

            }

            int lovesY = int.Parse(be);

            if (lovesX < 1 || lovesX > oszlopok ||
                lovesY < 1 || lovesY > sorok)
            {
                uzenet = "Hibás koordináta!";
                continue;
            }

            lovesek++;

            int x = lovesX - 1;
            int y = lovesY - 1;

            if (terkep[y, x] == 1)
            {
                terkep[y, x] = 2;
                talalatok++;


                uzenet = "Találat! Az akna semlegesítve.";

                if (talalatok == aknak)
                {
                    Console.Clear();
                    Console.WriteLine("Győzelem!");

                    
                    return;

                }
            }

            else if (terkep[y, x] == 2)
            {

                uzenet = "Ezt az aknát már eltalálta!";
            }

            else
            {

                if (terkep[y, x] == 0)
                {
                    terkep[y, x] = 3;
                }

                uzenet = "Üres mező.\n";

                bool talalt = false;

                for (int dy = -1; dy <= 1; dy++)
                {

                    for (int dx = -1; dx <= 1; dx++)
                    {

                        if (dx == 0 && dy == 0)
                        {
                            continue;
                        }

                        int ujY = y + dy;
                        int ujX = x + dx;

                        if (ujY >= 0 && ujY < sorok &&
                            ujX >= 0 && ujX < oszlopok)
                        {
                            if (terkep[ujY, ujX] == 1)
                            {
                                talalt = true;

                                if (dy == -1 && dx == 0)
                                    uzenet += "Akna északra.\n";

                                if (dy == 1 && dx == 0)
                                    uzenet += "Akna délre.\n";

                                if (dy == 0 && dx == -1)
                                    uzenet += "Akna nyugatra.\n";

                                if (dy == 0 && dx == 1)
                                    uzenet += "Akna keletre.\n";

                                if (dy == -1 && dx == -1)
                                    uzenet += "Akna északnyugatra.\n";

                                if (dy == -1 && dx == 1)
                                    uzenet += "Akna északkeletre.\n";

                                if (dy == 1 && dx == -1)
                                    uzenet += "Akna délnyugatra.\n";

                                if (dy == 1 && dx == 1)
                                    uzenet += "Akna délkeletre.\n";
                            }
                        }
                    }
                }

                if (!talalt)
                {

                    uzenet += "A vizsgált mezőkön nincs akna.";
               
                }
           
            }
       
       }
    }

    static void TerkepKirajzolas(int[,] terkep)
    {

        Console.WriteLine();

        for (int sor = 0; sor < terkep.GetLength(0); sor++)
        {


            for (int oszlop = 0; oszlop < terkep.GetLength(1); oszlop++)
            {

                if (terkep[sor, oszlop] == 2)
                {
                    
                    Console.Write("X ");
                }

                else if (terkep[sor, oszlop] == 3)
                {
                    
                    Console.Write("o ");
                }

                else
                {

                    Console.Write(". ");
                }


            }

            

            
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine(". = érintetlen");
        Console.WriteLine("o = mellélövés");
        Console.WriteLine("X = találat");
    }
}