using System;
class Program
{
    static void Main()
    {
        Console.Write("Masukkan Nama Player: ");
        string nama = Console.ReadLine();
        
        Console.Write("Masukkan Level: ");

        bool valid = int.TryParse(Console.ReadLine(), out int level);

        Console.WriteLine("========================================");
        Console.WriteLine("Character Information");
        Console.WriteLine("========================================");
       
       if (valid)
        {
            Console.WriteLine("Nama: " + nama);
            Console.WriteLine("Level: " + level);
            Console.WriteLine("Karakter Berhasil Dibuat!");
        }
        else
        {
            Console.WriteLine("Input Level Tidak Valid");
            Console.WriteLine("Level harus berupa angka.");
        }
    }
}