using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("========================");
        Console.WriteLine("RPG CHARACTER");
        Console.WriteLine("========================");

        Console.Write("Masukkan Nama: ");
        string nama = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nama))
        {
            Console.WriteLine("Nama Tidak Boleh Kosong");
            return;
        }

        //Class

        Console.WriteLine("========================");
        Console.WriteLine("1.Warrior");
        Console.WriteLine("2.Mage");
        Console.WriteLine("3.Archer");
        Console.WriteLine("========================");

        Console.Write("Pilih Class: ");
        

        bool validclass = int.TryParse(Console.ReadLine(), out int pilihclass);

        if (!validclass)
        {
            Console.WriteLine("Input harus berupa angka!");
            return;
        }
        
        string namaclass;

        if (pilihclass == 1)
        {
            namaclass = "Warrior";
        }
        else if (pilihclass == 2)
        {
            namaclass = "Mage";
        }
        else if (pilihclass == 3)
        {
            namaclass = "Archer";
        }
        else
        {
            Console.WriteLine("Pilihan Class tidak tersedia!");
            return;
        }

        //level

        Console.Write("Masukkan Level: ");
        
        bool validlevel = int.TryParse(Console.ReadLine(), out int level);

        if (!validlevel)
        {
            Console.WriteLine("Level harus berupa angka!");
            return;
        }
         if (level < 1 || level > 100)
        {
            Console.WriteLine("Level Harus Di Antara 1 Samapi 100!");
            return;
        }

        //Senjata

        Console.WriteLine("========================");
        Console.WriteLine("1.Sword");
        Console.WriteLine("2.Staff");
        Console.WriteLine("3.Bow");
        Console.WriteLine("========================");

        Console.Write("Pilih Senjata: ");

        bool Validsenjata = int.TryParse(Console.ReadLine(), out int pilihsenjata);

        if (!Validsenjata)
        {
            Console.WriteLine("Input harus berupa angka!");
            return;
        }
        
        string namasenjata;

        if (pilihsenjata == 1)
        {
            namasenjata = "Sword";
        }
        else if (pilihsenjata == 2)
        {
            namasenjata = "Staff";
        }
        else if (pilihsenjata == 3)
        {
            namasenjata = "Bow";
        }
        else
        {
            Console.WriteLine("Pilihan Senjata tidak tersedia!");
            return;
        }

        //Print 

        Console.WriteLine("========================");
        Console.WriteLine("Character Created");
        Console.WriteLine("========================");

        Console.WriteLine($"{"Nama", -10}: {nama}");
        Console.WriteLine($"{"Level", -10}: {level}");
        Console.WriteLine($"{"Class", -10}: {namaclass}");
        Console.WriteLine($"{"Senjata", -10}: {namasenjata  }");
    }
}