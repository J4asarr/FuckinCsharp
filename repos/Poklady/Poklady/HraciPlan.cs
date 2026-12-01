namespace Poklady;

public class HraciPlan
{
    private int pocetPokladu;
    private char[] hraciDeska;
    private int obtiznost;
    private bool[] jeZdePoklad;
    private int nalezenéPoklady = 0;
    private int body = 0;
    private int zbylePokusy = 0;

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
            pocetPokladu = 1;
            velikostPole = 10;
        }
        else if (obtiznost == 2)
        {
            pocetPokladu = 3;
            velikostPole = 25;
        }
        else
        {
            pocetPokladu = 1;
            velikostPole = 10;
        }

        // Nastavení počátečních pokusů o 2 méně než je velikost pole
        zbylePokusy = velikostPole - 2;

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

        // S každým platným pokusem se snižuje počet zbývajících pokusů
        zbylePokusy--;

        if (jeZdePoklad[index])
        {
            hraciDeska[index] = 'X'; // X = našel poklad
            nalezenéPoklady++;
            body += 10; // +10 bodů za nalezený poklad
            Console.WriteLine("MAX WIN!");

            // Pokud je to poslední poklad, přičteme body za zbývající pokusy
            if (JeKonec())
            {
                body += Math.Max(0, zbylePokusy); // 1 bod za každý zbylý pokus
            }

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
        return nalezenéPoklady >= pocetPokladu || zbylePokusy <= 0;
    }

    public void VykresliPlan()
    {
        Console.WriteLine("\nAktuální hrací deska:");
        for (int i = 0; i < hraciDeska.Length; i++)
        {
            Console.Write($"[{hraciDeska[i]}] ");
        } 
        
        Console.WriteLine($"\nČísla políček: 0 až {hraciDeska.Length - 1}");
        Console.WriteLine($"Zbývající pokusy: {Math.Max(0, zbylePokusy)}");
        Console.WriteLine($"Tvoje akumulované body: {body}");
    }
}