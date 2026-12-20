using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("-----------------------------------");
        Console.WriteLine("Create Character");
        Console.WriteLine("-----------------------------------");

        Console.Write("Masukkan Nama Player: ");
        string nama = Console.ReadLine();

        Console.Write("Level: ");
        int level = Convert.ToInt32(Console.ReadLine()); //Convert buat Mengubah type data ya.

        Console.Write("Hp: ");
        int hp = Convert.ToInt32(Console.ReadLine());

        Console.Write("Damage: ");
        double damage = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("-----------------------------------");
        Console.WriteLine("Status Player");
        Console.WriteLine("-----------------------------------");

        Console.WriteLine("Nama: " + nama);
        Console.WriteLine("Level: " + level);
        Console.WriteLine("HP: " + hp);
        Console.WriteLine("Damage: " + damage);

        Console.WriteLine("========================");
        Console.WriteLine("Karakter berhasil dibuat!");
        Console.WriteLine("========================");
    }
}