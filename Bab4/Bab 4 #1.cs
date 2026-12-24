using System;
class Program
{
    static void Main()
    {
        serang("Slime", 25);
    }

    static void serang(string target, int damage)
    {
        Console.WriteLine($"{target} Terkena {damage} Damage");
    }
}