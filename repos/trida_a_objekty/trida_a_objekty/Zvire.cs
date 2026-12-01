using System.Runtime.CompilerServices;

namespace tridy_a_objekty;

public class Zvire
{
    public Zvire(string barva, string zvuk, int pocetNohou, bool jeSamec)
    {
        this.barva = barva;
        this.zvuk = zvuk;
        this.pocet_nohou = pocetNohou;
        this.jeSamec = jeSamec;
    }

    private string barva;
    private string zvuk;
    private int pocet_nohou;
    private bool jeSamec;

    public static void VypisZvire(Zvire zvire)
    {
        Console.WriteLine(
            $"Barva zvířete: {zvire.barva}\nZvuk zvířete: {zvire.zvuk}\nPočet nohou zvířete: {zvire.pocet_nohou}\nPohlaví zvířete: {zvire.jeSamec}");
    }

    public bool MaVicJakDveNohy()
    {
        if (this.pocet_nohou >= 2)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void ZmenBarvu(string barva)
    {
        this.barva = barva;
    }
}