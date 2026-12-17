
using System;

class Program
{
    static string Player = "Felixto";
    static int HP1 = 100;
    static int Potion = 3;

    static string Monster = "Slime";
    static int HP2 = 80;

    static void Main()
    {
        Console.WriteLine("=====================================");
        Console.WriteLine("         BATTLE MONSTER ARENA        ");
        Console.WriteLine("=====================================");

        // Battle Loop
        while (HP1 > 0 && HP2 > 0)
        {
            ShowStatus();

            Console.WriteLine("Pilih Aksi:");
            Console.WriteLine("1. Attack");
            Console.WriteLine("2. Use Potion");
            Console.WriteLine("=====================================");

            Console.Write("Pilihan: ");
            int pilihan = Convert.ToInt32(Console.ReadLine());

            if (pilihan == 1)
            {
                PlayerAttack();

                // Monster hanya menyerang jika masih hidup
                if (HP2 > 0)
                {
                    MonsterAttack();
                }
            }
            else if (pilihan == 2)
            {
                if (Potion > 0)
                {
                    UsePotion();
                    MonsterAttack();
                }
                else
                {
                    Console.WriteLine("Potion sudah habis!");
                }
            }
            else
            {
                Console.WriteLine("Pilihan tidak valid!");
            }
        }

        // Hasil Pertarungan
        Console.WriteLine("=====================================");

        if (HP1 <= 0)
        {
            Console.WriteLine(Player + " KALAH!");
        }
        else if (HP2 <= 0)
        {
            Console.WriteLine(Monster + " KALAH!");
            Console.WriteLine(Player + " MENANG!");
        }

        Console.WriteLine("GAME OVER!");
    }

    static void ShowStatus()
    {
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("Player  : " + Player);
        Console.WriteLine("HP      : " + HP1);
        Console.WriteLine("Potion  : " + Potion);
        Console.WriteLine("Monster : " + Monster);
        Console.WriteLine("HP      : " + HP2);
        Console.WriteLine("-------------------------------------");
    }

    static void PlayerAttack()
    {
        HP2 = HP2 - 25;

        Console.WriteLine(Player + " menyerang " + Monster + "!");
        Console.WriteLine(Monster + " menerima 25 damage!");
    }

    static void MonsterAttack()
    {
        HP1 = HP1 - 10;

        Console.WriteLine(Monster + " menyerang balik!");
        Console.WriteLine(Player + " menerima 10 damage!");
    }

    static void UsePotion()
    {
        HP1 = HP1 + 15;
        Potion = Potion - 1;

        if (HP1 > 100)
        {
            HP1 = 100;
        }

        Console.WriteLine(Player + " menggunakan Potion!");
        Console.WriteLine("HP berhasil dipulihkan!");
    }
}
