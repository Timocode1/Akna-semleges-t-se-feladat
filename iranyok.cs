namespace ConsoleApp21
{
    internal class Program
    {
        static void Main(string[] args)
        {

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

        }
    }
}
