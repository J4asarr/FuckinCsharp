using System.Diagnostics;

namespace PICOBOMBA;

public class HraciPlan
{
    private int pocetPokladu;
    private char[] herniMapa;
    private int obtiznost;
    private bool[] jeZdePoklad;

    public HraciPlan(int obtiznost)
    {
        this.obtiznost = obtiznost;
        switch (obtiznost)
        {
            case 1:
                pocetPokladu = 1;
                herniMapa = new char[10];
                jeZdePoklad = new bool[10];
                break;
            case 2:
                pocetPokladu = 3;
                herniMapa = new char[25];
                jeZdePoklad = new bool[25];
                break;
            case 3:
                pocetPokladu = 5;
                herniMapa = new char[50];
                jeZdePoklad = new bool[50];
                break;
        }

        for (int i = 0; i < herniMapa.Length; i++)
        {
            herniMapa[i] = '.';
        }

        int[] indexPokladu = new int[pocetPokladu];
        Random random = new Random();
        for (int i = 0; i < indexPokladu.Length; i++)
        {
            indexPokladu[i] = random.Next(herniMapa.Length);
        }
        
        for (int i = 0; i < jeZdePoklad.Length; i++)
        {
            for (int j = 0; j < indexPokladu.Length; j++)
            {
                if (i == indexPokladu[j])
                {
                    jeZdePoklad[i] = true;
                }
            }
        }
    }

    public void VypisHerniPlan()
    {
        for (int i = 0; i < herniMapa.Length; i++)
        {
            Console.Write(herniMapa[i]);
        }

        Console.WriteLine("\nDebug:");
        for (int i = 0; i < jeZdePoklad.Length; i++)
        {
            Console.Write(jeZdePoklad[i]);
        }
    }
}