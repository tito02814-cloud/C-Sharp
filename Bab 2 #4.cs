using System;

class Program
{
    static int playerHealth = 100;

    static void Main()
    {
        Console.WriteLine("Hp awal:" +playerHealth);

        Takedamage();

        Console.WriteLine("Hp sekarang:" +playerHealth);
    }

    static void Takedamage()
    {
        playerHealth = playerHealth - 25;
    }
}