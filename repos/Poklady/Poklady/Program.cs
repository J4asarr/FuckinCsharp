namespace Poklady;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== KARLOVA HRA HLEDÁNÍ POKLADU (moc zabavny) ===");
        Console.Write("Zvol obtížnost (1 = Lehká [1 poklad, 10 polí], 2 = Těžká [3 poklady, 25 polí]): ");
            
        if (int.TryParse(Console.ReadLine(), out int obtiznost))
        {
            HraciPlan hra = new HraciPlan(obtiznost);

            // Herní smyčka
            while (!hra.JeKonec())
            {
                hra.VykresliPlan();
                Console.Write("vyber si pole vole ");
                    
                if (int.TryParse(Console.ReadLine(), out int tip))
                {
                    hra.ZkusHadat(tip);
                }
                else
                {
                    Console.WriteLine("zkus to znova než se zvednu");
                }
            }

            // Konec hry
            hra.VykresliPlan();
            Console.WriteLine("\nNo vidis ze nejsi tak zbytečnej jak vypadaš");
            
        }
        else
        {
            Console.WriteLine("Neplatná volba obtížnosti.");
        }
    }
}