using System;
class Program
{
    static string nama = "Felixto";
    static int Hp = 100;
    static int level = 15;
    static int gold = 1500;
    static double damage = 45.203814491;

    static void Main()
    {
        Console.WriteLine("1.Character Status");
        Console.WriteLine("2.Inventory");
        Console.WriteLine("3.Exit");

        Console.Write("Pilih Aksi:");

        bool valid = int.TryParse(Console.ReadLine(), out int Pilihan);

        if (valid)
        {
            if (Pilihan == 1)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine("------------Status------------");
                Console.WriteLine($"{"Nama", -10}: {nama}");
                Console.WriteLine($"{"HP", -10}: {Hp}");
                Console.WriteLine($"{"Level", -10}: {level}");  
                Console.WriteLine($"{"Gold", -10}: {gold}");
                Console.WriteLine($"{"Damage", -10}: {damage:F2}");
                Console.WriteLine("------------------------------");
            }
            else if (Pilihan == 2)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine("----------=Inventory----------");
                Console.WriteLine("Wood 10");
                Console.WriteLine("Rock 10");
                Console.WriteLine("------------------------------");
            }
            else if (Pilihan == 3)
            {
                Console.WriteLine("Terima kasih sudah bermain!");
            }
            else
            {
                Console.WriteLine("Menu tidak tersedia!");
            }
        }
        else
        {
            Console.WriteLine("Input tidak valid! Masukkan angka.");
        }
    }
}