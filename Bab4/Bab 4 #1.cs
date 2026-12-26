using System;

class Program
{
    static void Main()
    {
        Heal(20);
        Heal(50);
        Heal(100);
    }

    static void Heal(int Heal)
    {
        Console.WriteLine("Player Mendapatkan heal");
        Console.WriteLine("Heal :" + Heal);
    }
}