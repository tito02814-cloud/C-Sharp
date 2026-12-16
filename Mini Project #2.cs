using System;

class Program
{
    static string Player = "Felixto"; //fields
    static int HP1 = 100;
    static int potion = 3;
    static string Monster = "Slime";
    static int HP2 = 80;

    static void Main() // program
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

        Console.WriteLine("Pilihan:  ");
        int pilihan = Convert.ToInt32(Console.ReadLine());

        if (pilihan == 1)
        {
            ShowPlayerAttack();
            ShowStatus();

            ShowMonsterAttack();
            ShowStatus();
        }

        else if (pilihan == 2)
        {
            Usepotion();
            ShowStatus();

            ShowMonsterAttack();
            ShowStatus();
        }

        else
        {
            Console.WriteLine("Pilih Aksi");
        }
    }

    static void ShowStatus() // method
    {
        Console.WriteLine("Player  :" +Player);
        Console.WriteLine("HP      :" +HP1);
        Console.WriteLine("Potion  :" +potion);
        Console.WriteLine("Monster :" +Monster);
        Console.WriteLine("HP      :" +HP2);
    }

    static void ShowPlayerAttack()
    {
        Console.WriteLine("Kamu Menyerang");
        
        HP2 = HP2 - 25;

        Console.WriteLine("Damage 25");
    }

    static void ShowMonsterAttack()
    {
        Console.WriteLine("Monster Menyerang Balik");
        
        HP1 = HP1 - 20;

        Console.WriteLine("Kamu Terkena 20 Damage");
    }

    static void Usepotion()
    {
        if (potion > 0)
        {
            HP1 = HP1 + 15;
            potion = potion - 1;

            if (HP1 > 100)
            {
                HP1 = 100;
            }

            Console.WriteLine("menggunakan Potion!");
            Console.WriteLine("HP berhasil dipulihkan!");
        }
        else
        {
            Console.WriteLine("Potion Habis");
        }   
    }
}