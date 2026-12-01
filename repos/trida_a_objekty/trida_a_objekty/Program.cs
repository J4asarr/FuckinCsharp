namespace tridy_a_objekty;

class Program
{
    static void Main(string[] args)
    {
        Zvire tygr = new Zvire("oranžová", "mňau", 4, true);
        Zvire sliz = new Zvire("zelená", "plop", 0, true);

        Zvire.VypisZvire(tygr);

        Console.WriteLine(tygr.MaVicJakDveNohy());
        Console.WriteLine(sliz.MaVicJakDveNohy());

        sliz.ZmenBarvu("modrá");
        Zvire.VypisZvire(sliz);
    }
}