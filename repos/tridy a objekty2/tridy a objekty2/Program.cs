namespace tridy_a_objekty2;

class Program
{
    static void Main(string[] args)
    {
        Auto a1 = new Auto("Majer"); // konstruktor
        a1.Nazev = "Majer";
        a1.Ridic = "Nouzec";
        a1.Barva = "zelena";
        a1.MaxRychlost = 740;
        a1.JePojizdne = true;

        a1.VypisInfo();
        a1.Nastartuj();
        a1.Zrychli(60);
        a1.Trubka(3);
        a1.Zrychli(680);
        a1.Stav();
        a1.Zpomal(740);
        a1.VypniMotor();
    }
}