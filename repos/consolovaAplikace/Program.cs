namespace consolovaAplikace;

class Program
{
   
    static void Main(string[] args)
    {
        //obsah obdélníku
        Console.WriteLine("zadej stranu A:");
        double a = double.Parse(Console.ReadLine());
        Console.WriteLine("zadej stranu B:");
        double b = double.Parse(Console.ReadLine());
        Console.WriteLine($"Obsah obdélníku je {a*b}.");
        
        //Obsah kruhu
        Console.WriteLine("zadej poloměr:");
        double polo = double.Parse(Console.ReadLine());
        double obsah = Math.PI * Math.Pow(polo , 2);



    }
}