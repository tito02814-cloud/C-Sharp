using System;
class Program
{
    static string nama = "Felixto";
    static int hp1 = 100;
    static int potion = 5;
    static string monster = "Slime";
    static int hp2 = 100;

    static void Main()
    {
        Console.WriteLine("----------------");
        Console.WriteLine("Enemeis Is Head");
        Console.WriteLine("---------------");
        
        while (hp1 > 0 && hp2 > 0) 
        {   
            showstatus();

            Console.WriteLine("--------------");
            Console.WriteLine("Pilih Aksi mu:");
            Console.WriteLine("1.Attack");
            Console.WriteLine("2.Use Potion");
            Console.WriteLine("--------------");

            Console.Write("Pilihan: ");
            int pilihan = Convert.ToInt32(Console.ReadLine());

            if (pilihan == 1)
            {
                PlayerAttack();

                if (hp2 > 0)
                {
                    MonsterAttack();
                }   
            }
            else if (pilihan == 2)
            {
                if (potion > 0)
                {
                    UsePotion();
                    MonsterAttack();
                }
                else
                {
                    Console.WriteLine("Potion Sudah Habis");
                }
            }
            else
            {
                Console.WriteLine("Pilih Aksi Mu");
            }     
        }

        if (hp1 <= 0)
        {
            Console.WriteLine(nama + "Kalah!");
        }
        else if (hp2 <= 0)
        {
            Console.WriteLine(monster + " Kalah! ");
            Console.WriteLine(nama + " Menang! ");
        }

         Console.WriteLine("GAME OVER!");
    }

    static void showstatus()
    {
        Console.WriteLine("---------------");
        Console.WriteLine("Nama   :" + nama);
        Console.WriteLine("Hp     :" + hp1);
        Console.WriteLine("Potion :" + potion);
        Console.WriteLine("Monster:" + monster);
        Console.WriteLine("Hp     :" + hp2);
        Console.WriteLine("---------------");
    }

    static void PlayerAttack()
    {
        hp2 = hp2 - 20;

        Console.WriteLine(nama + " Menyerang " + monster);
        Console.WriteLine(monster + " Terkena 20 Damage ");
    }

    static void MonsterAttack()
    {
        hp1 = hp1 - 15;

        Console.WriteLine(monster + " Menyerang Balik ");
        Console.WriteLine(nama + " Terkena 15 Damage ");
    }

   static void UsePotion()
{
    if (hp1 < 100)
    {
        hp1 = hp1 + 25;

        if (hp1 > 100)
        {
            hp1 = 100;
        }

        potion = potion - 1;

        Console.WriteLine("HP berhasil dipulihkan!");
    }
    else
    {
        Console.WriteLine("HP masih penuh!");
    }
}
}