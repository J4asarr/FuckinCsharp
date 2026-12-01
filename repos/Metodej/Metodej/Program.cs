namespace metodej;

public class Program
{
    string[] jmena = { "Martin", "Denisa", "Pavel", "Tereza", "Lucie", "Petr", "Jakub", "Adam", "Oskar", "Tonda" };
    Random random = new Random();
    string pozdrav = RandomPozdravExtrovertFinalBoss(jmena);
    Console.WriteLine(RandomPozdravExtrovertFinalBoss(jmena));
   
    for (string RandomPozdravExtrovertFinalBoss = 0; i < 11; i++)
    {
        Console.WriteLine(RandomPozdravExtrovertFinalBoss(jmena));
    }     
        
    string RandomPozdravExtrovertFinalBoss(string [] jmena)
    {
        string pozdrav = $"Ahoj {jmena[random.Next(jmena.Length)]}";
        return pozdrav;
    }

}