using System;
class Program
{
    static string nama = "Artoym"; // fields
    static int hp1 = 100;
    static string mutant = "Demons";
    static int hp2 = 100;    

    static void Main() // program
    {
        Console.WriteLine("=====================");
        Console.WriteLine("=== Battle System ===");
        Console.WriteLine("=====================");

        ShowStatus();
        
        Console.WriteLine("=====================");
        
        //1 mutant attack

        Console.WriteLine("=====================");
        Console.WriteLine(nama + "Terkena serangan");
        
        TakeDamage();

        Console.WriteLine("HP:" + hp1);

        Console.WriteLine("=====================");
        
        //2 artoym attack

        Console.WriteLine("=====================");
        Console.WriteLine(mutant + "Terkena serangan");

        TakeDamage1();

        Console.WriteLine("HP:" +hp2);

        Console.WriteLine("=====================");
        
        //3 use the med

        Console.WriteLine("=====================");
        Console.WriteLine("Use The Med");
        Console.WriteLine("HP 90/100");

        UseMed();

        Console.WriteLine("=====================");
    }
    // method 
    static void ShowStatus()
    {
        Console.WriteLine("Nama:" + nama);
        Console.WriteLine("HP:" + hp1);
        Console.WriteLine("Nama:" + mutant);
        Console.WriteLine("HP:" + hp2);
    }

    static void TakeDamage()
    {
        hp1 = hp1 - 25;
    }

    static void TakeDamage1()
    {
        hp2 = hp2 - 25;
    }

    static void UseMed()
    {
        hp1 = hp1 + 15;
    }
}