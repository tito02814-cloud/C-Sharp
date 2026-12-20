using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("========================");
        Console.WriteLine("RPG CHARACTER");
        Console.WriteLine("========================");
        
        Console.Write("Masukan Nama Player: ");
        string nama = Console.ReadLine();  // Console.Readline Buat Memasukkan Nama atau kelas.

        Console.Write("Masukan Kelas Player: ");
        string kelas = Console.ReadLine();

        Console.Write("Masukan Nama Senjata: ");
        string senjata = Console.ReadLine();

        Console.WriteLine("========================");
        Console.WriteLine("Player Information.");
        Console.WriteLine("========================");

        Console.WriteLine("Nama Karakter: " + nama);
        Console.WriteLine("Kelas: " + kelas);
        Console.WriteLine("Senjata: " + senjata);

        Console.WriteLine("========================");
        Console.WriteLine("Karakter berhasil dibuat!");
        Console.WriteLine("========================");
    }
}