using System;
class Program
{
    static void Main()
    {
        Console.Write("Masukkan Nama:");
        string nama = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nama))
        {
            Console.WriteLine("Nama Tidak Boleh Kosong");
            return;
        }

        Console.Write("Masukkan Level:");
    
        
        bool valid = int.TryParse(Console.ReadLine(), out int Level);

        if (!valid)
        {
            Console.WriteLine("Level Harus Angka");
            return;
        }

        if (Level < 1 || Level > 100)
        {
            Console.WriteLine("Level Harus Di Antara 1 Samapi 100!");
            return;
        }

        Console.WriteLine("==========================");
        Console.WriteLine("CHARACTER INFORMATION");
        Console.WriteLine("==========================");
        Console.WriteLine($"Nama  : {nama}");
        Console.WriteLine($"Level : {Level}");
        Console.WriteLine("Karakter berhasil dibuat!");
    }
}