namespace Poklady;

public class HraciPlan
{
        private int pocetPokladu;
        private char[] hraciDeska;
        private int obtiznost;
        private bool[] jeZdePoklad;
        private int nalezenéPoklady = 0;

        public HraciPlan(int obtiznost)
        {
            this.obtiznost = obtiznost;
            InicializujHru();
        }
        
        // Logika generování hry podle obtížnosti
        private void InicializujHru()
        {
            int velikostPole = 10;

            if (obtiznost == 1)
            {
                // obtiznost = 1: 1 poklad, 10 políček
                pocetPokladu = 1;
                velikostPole = 10;
            }
            else if (obtiznost == 2)
            {
                // obtiznost = 2: 3 poklady, 25 políček
                pocetPokladu = 3;
                velikostPole = 25;
            }
            else
            {
                // Výchozí pojistka, kdyby uživatel zadal něco jiného
                pocetPokladu = 1;
                velikostPole = 10;
            }

            // Vytvoření polí
            hraciDeska = new char[velikostPole];
            jeZdePoklad = new bool[velikostPole];

            // Naplnění desky výchozím stavem (skryto pod '_')
            for (int i = 0; i < velikostPole; i++)
            {
                hraciDeska[i] = '_';
                jeZdePoklad[i] = false;
            }

            // Náhodné umístění pokladů
            Random rand = new Random();
            int umiestnenéPoklady = 0;

            while (umiestnenéPoklady < pocetPokladu)
            {
                int index = rand.Next(0, velikostPole);
                
                // Pokud na pozici ještě není poklad, umístíme ho tam
                if (!jeZdePoklad[index])
                {
                    jeZdePoklad[index] = true;
                    umiestnenéPoklady++;
                }
            }
        }

        // Metoda pro hádání políčka
        public bool ZkusHadat(int index)
        {
            if (index < 0 || index >= hraciDeska.Length)
            {
                Console.WriteLine("přečti si to znova");
                return false;
            }

            if (hraciDeska[index] != '_')
            {
                Console.WriteLine("chytnu rupla dam ti plesk");
                return false;
            }

            if (jeZdePoklad[index])
            {
                hraciDeska[index] = 'X'; // X = našel poklad
                nalezenéPoklady++;
                Console.WriteLine("MAX WIN!");
                return true;
            }
            else
            {
                hraciDeska[index] = 'O'; 
                Console.WriteLine("blbý");
                return false;
            }
        }

      
        public bool JeKonec()
        {
            return nalezenéPoklady >= pocetPokladu;
        }

  
        public void VykresliPlan()
        {
            Console.WriteLine("\nAktuální hrací deska:");
            for (int i = 0; i < hraciDeska.Length; i++)
            {
                Console.Write($"[{hraciDeska[i]}] ");
            } 
            
            Console.WriteLine($"\nČísla políček: 0 až {hraciDeska.Length - 1}");
        }
}
