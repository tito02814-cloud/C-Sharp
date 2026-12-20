using System;
class Program
{
    static void Main()
    {
        string nama = "Felixto";
        int level = 15;
        int hp = 100;
        double damage = 35.75102;
        int gold = 2500;

        Console.WriteLine("-----------------------------------");
        Console.WriteLine("         CHARACTER STATUS          ");
        Console.WriteLine("-----------------------------------");
       
        Console.WriteLine($"{"Nama", -10}: {nama}"); //$ mengaktifkan string interpolation.
        Console.WriteLine($"{"Level", -10}: {level}");
        Console.WriteLine($"{"HP", -10}: {hp}");
        Console.WriteLine($"{"damage", -10}: {damage:F2}");
        Console.WriteLine($"{"Gold", -10}: {gold}");

        Console.WriteLine("------------------------------------");
    }
}