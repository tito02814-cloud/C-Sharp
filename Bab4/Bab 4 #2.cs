using System;
class Program
{
    static void Main()
    {
        WeaponInfo("Excalibur", 150, 100, 2.5);
        WeaponInfo("Dark-Blade", 250, 200, 3.5);
    }

    static void WeaponInfo(string namaweapon,int level,int health,double damage)
    {
        Console.WriteLine("========================");
        Console.WriteLine("CHARACTER INFORMATION");
        Console.WriteLine("========================");

        Console.WriteLine($"{"Weapon", -10}: {namaweapon}");
        Console.WriteLine($"{"Level", -10}: {level}");
        Console.WriteLine($"{"Health", -10}: {health}");
        Console.WriteLine($"{"Damage", -10}: {damage}");
    }
}