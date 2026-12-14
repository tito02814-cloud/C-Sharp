using System;

class Program
{
    static string nama = "Felixto";
    static int level = 10;
    static int health = 100;
    static double damage = 25.5;
    static int gold = 1500;

    static void Main()
    {
        Console.WriteLine("========== RPG CHARACTER STATUS ==========");

        ShowStatus();

        Console.WriteLine("\n========== BATTLE SYSTEM ==========");

        Console.WriteLine(nama + " terkena serangan!");
        TakeDamage();

        Console.WriteLine("Health sekarang: " + health);

        Console.WriteLine("\n========== REWARD SYSTEM ==========");

        Console.WriteLine(nama + " mendapatkan 500 Gold!");
        AddGold();

        Console.WriteLine("Gold sekarang: " + gold);
    }

    static void ShowStatus()
    {
        Console.WriteLine("Nama   :" +nama);
        Console.WriteLine("Level  :" +level);
        Console.WriteLine("Health :" +health);
        Console.WriteLine("Damgae :" +damage);
        Console.WriteLine("Gold   :" +gold);
    }

    static void TakeDamage()
    {
        health = health - 25;
    }

        static void AddGold()
    {
        gold = gold + 500;
    }
}