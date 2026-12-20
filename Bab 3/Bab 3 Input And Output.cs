using System;
class Program
{
    static void Main()
    {
        int level = 10;
        int health = 100;
        double damage = 25.5;
        int gold = 1500;
        string status = "Ready to Battle!";

        Console.WriteLine("================================");
        Console.WriteLine("        PLAYER INFORMATION      ");
        Console.WriteLine("================================");
        Console.Write("Nama         : ");
        Console.WriteLine("Felixto");
        Console.WriteLine("Level        : " + level);
        Console.WriteLine("Hp           : " + health);
        Console.WriteLine("Damage       : " + damage);
        Console.WriteLine("Gold         : " + gold);
        Console.WriteLine("================================");
        Console.WriteLine("Status       :" + status);
    }
}