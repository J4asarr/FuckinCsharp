namespace tridy_a_objekty2;

public class Auto
{
    public string Nazev { get; set; }
    public string Barva { get; set; } = "";
    public string Ridic { get; set; } = "";
    public int MaxRychlost { get; set; }
    public int AktRychlost { get; set; }
    public bool JePojizdne { get; set; }
    public bool JeNastartovane { get; set; }

    public Auto(string nazev)
    {
        Nazev = nazev;
    }

    public Auto(string nazev, int maxRychlost) : this(nazev)
    {
        MaxRychlost = maxRychlost;
    }

    public void VypisInfo()
    {
        Console.WriteLine("název: " + Nazev);
        Console.WriteLine("barva: " + Barva);
        Console.WriteLine("Řidičem je " + Ridic);
        Console.WriteLine("max. rychlost: " + MaxRychlost);
        Console.WriteLine("je pojízdné: " + (JePojizdne ? "ano" : "ne"));
        Console.WriteLine("**************************");
        Console.WriteLine();
    }

    public void Nastartuj()
    {
        if (JePojizdne)
        {
            JeNastartovane = true;
        }
        else
        {
            Console.WriteLine("nemohu nastrartovat, jsem rozbite");
        }
    }

    public void Zrychli(int oKolik)
    {
        if (JeNastartovane)
        {
            AktRychlost += oKolik;
            Console.WriteLine("fžžžžžžž sutututututu");
            Console.WriteLine("jedu: " + AktRychlost + " km/h");
        }
        else
        {
            Console.WriteLine("nejdriv nastartuj");
        }

        if (AktRychlost > MaxRychlost)
        {
            AktRychlost = 0;
            JeNastartovane = false;
            JePojizdne = false;
            Console.WriteLine("zavareny motor, jsem rozbite");
        }
    }

    public void Stav()
    {
        if (AktRychlost > 0)
            Console.WriteLine("STAV: Právě frčím rychlostí " + AktRychlost + " km/h");
        else if (JePojizdne)
            Console.WriteLine("STAV: jsem pojízdne");
        else
            Console.WriteLine("STAV: choď do piče jeď vlakem socko, nemáš jezdit fordem");
    }

    public void Trubka(int kolikrat)
    {
        for (int i = 0; i < kolikrat; i++)
        {
            Console.Write("Tůůůůůů ");
        }
        Console.WriteLine();
    }

    public void Zpomal(int oKolik)
    {
        AktRychlost -= oKolik;
        if (AktRychlost < 0)
        {
            AktRychlost = 0;
            Console.WriteLine("jedu: " + AktRychlost + " km/h");
        }
    }

    public void VypniMotor()
    {
        if (AktRychlost > 0)
        {
            Console.WriteLine("nejprve zastav");
        }
        else
        {
            JeNastartovane = false;
        }

        Console.WriteLine("motor úspěšně vypnut");
        Console.WriteLine("engaging chladič");
        Console.WriteLine("cvak cvak cvak");
    }
}
}