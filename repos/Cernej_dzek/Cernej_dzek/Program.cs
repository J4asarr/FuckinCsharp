using System;

namespace Cernej_dzek
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] hraciKarty = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
            List<string> rukaHrace = new List<string>();
            List<string> rukaCasina = new List<string>();
            rukaHrace.Add(VytahniKartu(hraciKarty));
            rukaHrace.Add(VytahniKartu(hraciKarty));
            rukaCasina.Add(VytahniKartu(hraciKarty));
            Console.WriteLine("Casino: ");
            ZobrazKarty(rukaCasina);
            Console.WriteLine("\nHráč: ");
            ZobrazKarty(rukaHrace);
            Console.WriteLine($"Součet: {SoucetKaret(rukaCasina)}");
            Console.WriteLine($"Součet: {SoucetKaret(rukaHrace)}");
            
        }

        static void ZobrazKarty(List<string> ruka)
        {
            foreach (string karta in ruka)
            {
                Console.Write($"{karta}, "); 
            }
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

        static string VytahniKartu(string[] balicek)
        {
            Random random = new Random();
            int index = random.Next(0, balicek.Length);
            return balicek[index];
        }
    }
}