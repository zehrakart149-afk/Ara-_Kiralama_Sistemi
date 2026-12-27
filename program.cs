using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("ARAC KIRALAMA SISTEMI");
        Console.WriteLine("---------------------");
        Console.WriteLine("1 - Araclari Listele");
        Console.WriteLine("2 - Musteri Kaydet");
        Console.WriteLine("3 - Arac Kirala");
        Console.WriteLine("4 - Arac Iade");
        Console.WriteLine("5 - Cikis");

        Console.Write("Seciminiz: ");

        string secim = Console.ReadLine();

        Console.WriteLine("Seciminiz: " + secim);
    }
}