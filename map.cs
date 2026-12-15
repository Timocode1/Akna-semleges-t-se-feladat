namespace ConsoleApp18
{
    internal class Program
    {
        static void Main(string[] args)
        {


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
    }
}
