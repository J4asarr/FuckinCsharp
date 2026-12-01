using System;
using System.Collections.Generic;

namespace Blak_jak
{
    class Program
    {
        static Random random = new Random();

        static void Main(string[] args)
        { //Další hra
            bool hrajeSe = true;
            while (hrajeSe)
            {
                HrajKolo();

                Console.WriteLine("\nChceš hrát znovu? (A = ano, cokoliv jiného = konec)");
                string odpoved = Console.ReadLine();
                if (odpoved.ToUpper() != "A")
                {
                    hrajeSe = false;
                    Environment.Exit(0);
                        
                }
                Console.Clear();
            }
        }

        static void HrajKolo()
        {
            List<string> balicek = VytvorBalicek();
            List<string> rukaHrace = new List<string>();
            List<string> rukaCasina = new List<string>();

            rukaHrace.Add(VytahniKartu(balicek));
            rukaHrace.Add(VytahniKartu(balicek));
            rukaCasina.Add(VytahniKartu(balicek));

            Console.WriteLine("Casino: ");
            ZobrazKarty(rukaCasina);
            Console.WriteLine($"Součet: {SoucetKaret(rukaCasina)}");

            Console.WriteLine("\nHráč: ");
            ZobrazKarty(rukaHrace);
            int soucetHrace = SoucetKaret(rukaHrace);
            Console.WriteLine($"Součet: {soucetHrace}");

            // Tah hráče
            while (soucetHrace < 21)
            {
                Console.WriteLine("\nStiskni H pro HIT (cokoliv jiného = STAND)");
                string volba = Console.ReadLine();

                if (volba.ToUpper() != "H")
                {
                    break;
                }

                rukaHrace.Add(VytahniKartu(balicek));
                Console.WriteLine("\nHráč: ");
                ZobrazKarty(rukaHrace);
                soucetHrace = SoucetKaret(rukaHrace);
                Console.WriteLine($"Součet: {soucetHrace}");
            }

            if (soucetHrace > 21)
            {
                Console.WriteLine("\nBUST! Casino vyhrává.");
                return;
            }

            if (soucetHrace == 21)
            {
                Console.WriteLine("\n=========\nBLACKJACK!\n=========");
            }

            //Tah Kasina - dobírá do 17
            Console.WriteLine("\nTah kasina:");
            int soucetCasina = SoucetKaret(rukaCasina);
            while (soucetCasina < 17)
            {
                rukaCasina.Add(VytahniKartu(balicek));
                soucetCasina = SoucetKaret(rukaCasina);
                Console.WriteLine("Casino: ");
                ZobrazKarty(rukaCasina);
                Console.WriteLine($"Součet: {soucetCasina}");
            }

            // Vyhodnocení
            Console.WriteLine();
            if (soucetCasina > 21)
            {
                Console.WriteLine("Casino má BUST! Vyhrál jsi.");
            }
            else if (soucetHrace > soucetCasina)
            {
                Console.WriteLine("Vyhrál jsi!");
            }
            else if (soucetHrace < soucetCasina)
            {
                Console.WriteLine("Casino vyhrává.");
            }
            else
            {
                Console.WriteLine("Remíza.");
            }
        }
        
        //Balicek
        static List<string> VytvorBalicek()
        {
            string[] hodnoty = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
            List<string> balicek = new List<string>();

            for (int i = 0; i < 4; i++)
            {
                balicek.AddRange(hodnoty);
            }

            return balicek;
        }

        static string VytahniKartu(List<string> balicek)
        {
            int index = random.Next(balicek.Count);
            string karta = balicek[index];
            balicek.RemoveAt(index);
            return karta;
        }

        static void ZobrazKarty(List<string> ruka)
        {
            Console.WriteLine(string.Join(", ", ruka));
        }

        static int SoucetKaret(List<string> ruka)
        {
            int soucet = 0;
            int esa = 0;

            foreach (string karta in ruka)
            {
                if (karta == "A")
                {
                    soucet += 11;
                    esa++;
                }
                else if (karta == "J" || karta == "Q" || karta == "K")
                {
                    soucet += 10;
                }
                else
                {
                    soucet += int.Parse(karta);
                }
            }

            while (soucet > 21 && esa > 0)
            {
                soucet -= 10;
                esa--;
            }

            return soucet;
        }
    }
}