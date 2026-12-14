using System;

class Program
{
    static string Player = "Felixto";
    static int HP1 = 100;
    static string Monster = "Slime";
    static int HP2 = 80;

    static void Main()
    {
        Console.WriteLine("=====================================");
        Console.WriteLine("         BATTLE MONSTER ARENA        ");
        Console.WriteLine("=====================================");

        ShowStatus();

        Console.WriteLine("=====================================");

        Console.WriteLine("=====================================");
        Console.WriteLine("Pilih Aksi:");
        Console.WriteLine("1.Attack");
        Console.WriteLine("2.Use potion");
        Console.WriteLine("=====================================");

        Console.WriteLine("Pilihan 1");

        Console.WriteLine("Felixto menyerang Slime!");
       
        Console.WriteLine("Slime menerima 25 damage!");

        ShowPlayerAttack();

        Console.WriteLine("Slime menyerang balik!");
       
        Console.WriteLine("Felixto menerima 10 damage!");

        ShowMonsterAttack();

        Console.WriteLine("Player Use Potion");
        Console.WriteLine("HP 90/100");

        Usepotion();
    }

    static void ShowStatus()
    {
        Console.WriteLine("Player  :" +Player);
        Console.WriteLine("HP      :" +HP1);
        Console.WriteLine("Monster :" +Monster);
        Console.WriteLine("HP      :" +HP2);
    }

    static void ShowPlayerAttack()
    {
        HP2 = HP1 - 25;
    }

    static void ShowMonsterAttack()
    {
        HP1 = HP2 - 10;
    }

    static void Usepotion()
    {
        HP1 = HP1 + 15;
    }
}