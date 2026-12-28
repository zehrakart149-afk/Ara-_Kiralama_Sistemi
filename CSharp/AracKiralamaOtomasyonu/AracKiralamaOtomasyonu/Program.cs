
using System;
using System.Collections.Generic;
using System.Linq;

class Arac
{
    public int Id { get; set; }
    public string Marka { get; set; }
    public string Model { get; set; }
    public int Yil { get; set; }
    public decimal GunlukUcret { get; set; }
    public bool Musait { get; set; }

    public Arac(int id, string marka, string model, int yil, decimal ucret)
    {
        Id = id;
        Marka = marka;
        Model = model;
        Yil = yil;
        GunlukUcret = ucret;
        Musait = true;
    }
}

class Musteri
{
    public int Id { get; set; }
    public string AdSoyad { get; set; }
    public string Telefon { get; set; }

    public Musteri(int id, string adSoyad, string telefon)
    {
        Id = id;
        AdSoyad = adSoyad;
        Telefon = telefon;
    }
}

class Kiralama
{
    public int Id { get; set; }
    public Arac Arac { get; set; }
    public Musteri Musteri { get; set; }
    public int Gun { get; set; }
    public decimal ToplamTutar { get; set; }
    public bool IadeEdildi { get; set; }

    public Kiralama(int id, Arac arac, Musteri musteri, int gun)
    {
        Id = id;
        Arac = arac;
        Musteri = musteri;
        Gun = gun;
        ToplamTutar = arac.GunlukUcret * gun;
        IadeEdildi = false;
    }
}

class Program
{
    static List<Arac> araclar = new List<Arac>();
    static List<Musteri> musteriler = new List<Musteri>();
    static List<Kiralama> kiralamalar = new List<Kiralama>();

    static int aracNo = 1;
    static int musteriNo = 1;
    static int kiralamaNo = 1;

    static void Main()
    {
        OrnekVeriler();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("   ARAC KIRALAMA OTOMASYONU");
            Console.WriteLine("================================");
            Console.WriteLine("1 - Arac Ekle");
            Console.WriteLine("2 - Araclari Listele");
            Console.WriteLine("3 - Musteri Ekle");
            Console.WriteLine("4 - Musterileri Listele");
            Console.WriteLine("5 - Arac Kirala");
            Console.WriteLine("6 - Arac Iade Et");
            Console.WriteLine("7 - Kiralama Raporu");
            Console.WriteLine("8 - Arac Ara");
            Console.WriteLine("0 - Cikis");
            Console.WriteLine("================================");
            Console.Write("Seciminiz: ");

            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1": AracEkle(); break;
                case "2": AraclariListele(); break;
                case "3": MusteriEkle(); break;
                case "4": MusterileriListele(); break;
                case "5": AracKirala(); break;
                case "6": AracIadeEt(); break;
                case "7": RaporGoster(); break;
                case "8": AracAra(); break;
                case "0": return;
                default:
                    Console.WriteLine("Gecersiz secim!");
                    Bekle();
                    break;
            }
        }
    }

    static void OrnekVeriler()
    {
        araclar.Add(new Arac(aracNo++, "Toyota", "Corolla", 2022, 1500));
        araclar.Add(new Arac(aracNo++, "Renault", "Clio", 2021, 1200));
        araclar.Add(new Arac(aracNo++, "Fiat", "Egea", 2023, 1300));

        musteriler.Add(new Musteri(musteriNo++, "Ahmet Yilmaz", "05551112233"));
        musteriler.Add(new Musteri(musteriNo++, "Ayse Demir", "05554445566"));
    }

    static void AracEkle()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC EKLE ---");

        Console.Write("Marka: ");
        string marka = Console.ReadLine();

        Console.Write("Model: ");
        string model = Console.ReadLine();

        int yil = SayiAl("Model yili: ");
        decimal ucret = UcretAl("Gunluk kiralama ucreti: ");

        araclar.Add(new Arac(aracNo++, marka, model, yil, ucret));

        Console.WriteLine("Arac basariyla eklendi.");
        Bekle();
    }

    static void AraclariListele()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC LISTESI ---");

        foreach (Arac arac in araclar)
        {
            Console.WriteLine(
                $"ID: {arac.Id} | {arac.Marka} {arac.Model} | " +
                $"Yil: {arac.Yil} | Ucret: {arac.GunlukUcret} TL | " +
                $"Durum: {(arac.Musait ? "Musait" : "Kirada")}");
        }

        Bekle();
    }

    static void MusteriEkle()
    {
        Console.Clear();
        Console.WriteLine("--- MUSTERI EKLE ---");

        Console.Write("Ad Soyad: ");
        string ad = Console.ReadLine();

        Console.Write("Telefon: ");
        string telefon = Console.ReadLine();

        musteriler.Add(new Musteri(musteriNo++, ad, telefon));

        Console.WriteLine("Musteri basariyla eklendi.");
        Bekle();
    }

    static void MusterileriListele()
    {
        Console.Clear();
        Console.WriteLine("--- MUSTERI LISTESI ---");

        foreach (Musteri musteri in musteriler)
        {
            Console.WriteLine(
                $"ID: {musteri.Id} | {musteri.AdSoyad} | Telefon: {musteri.Telefon}");
        }

        Bekle();
    }

    static void AracKirala()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC KIRALA ---");

        AraclariListelemeden();

        int aracId = SayiAl("Kiralanacak arac ID: ");
        Arac arac = araclar.Find(a => a.Id == aracId && a.Musait);

        if (arac == null)
        {
            Console.WriteLine("Arac bulunamadi veya musait degil.");
            Bekle();
            return;
        }

        int musteriId = SayiAl("Musteri ID: ");
        Musteri musteri = musteriler.Find(m => m.Id == musteriId);

        if (musteri == null)
        {
            Console.WriteLine("Musteri bulunamadi.");
            Bekle();
            return;
        }

        int gun = SayiAl("Kac gun kiralanacak: ");

        if (gun <= 0)
        {
            Console.WriteLine("Gun sayisi sifirdan buyuk olmalidir.");
            Bekle();
            return;
        }

        Kiralama yeni = new Kiralama(kiralamaNo++, arac, musteri, gun);
        kiralamalar.Add(yeni);
        arac.Musait = false;

        Console.WriteLine($"Kiralama tamamlandi. Toplam: {yeni.ToplamTutar} TL");
        Bekle();
    }

    static void AraclariListelemeden()
    {
        Console.WriteLine("Musait araclar:");

        foreach (Arac arac in araclar.Where(a => a.Musait))
        {
            Console.WriteLine(
                $"ID: {arac.Id} | {arac.Marka} {arac.Model} | {arac.GunlukUcret} TL");
        }
    }

    static void AracIadeEt()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC IADE ---");

        var aktif = kiralamalar.Where(k => !k.IadeEdildi).ToList();

        if (aktif.Count == 0)
        {
            Console.WriteLine("Iade bekleyen arac bulunmuyor.");
            Bekle();
            return;
        }

        foreach (Kiralama k in aktif)
        {
            Console.WriteLine(
                $"Kiralama ID: {k.Id} | Arac: {k.Arac.Marka} {k.Arac.Model} | " +
                $"Musteri: {k.Musteri.AdSoyad}");
        }

        int id = SayiAl("Iade edilecek kiralama ID: ");
        Kiralama kiralama = kiralamalar.Find(k => k.Id == id && !k.IadeEdildi);

        if (kiralama == null)
        {
            Console.WriteLine("Aktif kiralama bulunamadi.");
            Bekle();
            return;
        }

        kiralama.IadeEdildi = true;
        kiralama.Arac.Musait = true;

        Console.WriteLine("Arac basariyla iade edildi.");
        Bekle();
    }

    static void RaporGoster()
    {
        Console.Clear();
        Console.WriteLine("--- KIRALAMA RAPORU ---");

        Console.WriteLine($"Toplam arac: {araclar.Count}");
        Console.WriteLine($"Musait arac: {araclar.Count(a => a.Musait)}");
        Console.WriteLine($"Kiradaki arac: {araclar.Count(a => !a.Musait)}");
        Console.WriteLine($"Toplam musteri: {musteriler.Count}");
        Console.WriteLine($"Toplam kiralama: {kiralamalar.Count}");

        decimal gelir = kiralamalar.Sum(k => k.ToplamTutar);

        Console.WriteLine($"Toplam kiralama tutari: {gelir} TL");

        Bekle();
    }

    static void AracAra()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC ARA ---");

        Console.Write("Marka veya model giriniz: ");
        string aranan = Console.ReadLine();

        var sonuc = araclar.Where(a =>
            a.Marka.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
            a.Model.Contains(aranan, StringComparison.OrdinalIgnoreCase)).ToList();

        if (sonuc.Count == 0)
        {
            Console.WriteLine("Arac bulunamadi.");
        }
        else
        {
            foreach (Arac arac in sonuc)
            {
                Console.WriteLine(
                    $"{arac.Id} - {arac.Marka} {arac.Model} - " +
                    $"{arac.GunlukUcret} TL - " +
                    $"{(arac.Musait ? "Musait" : "Kirada")}");
            }
        }

        Bekle();
    }

    static int SayiAl(string mesaj)
    {
        int sayi;

        while (true)
        {
            Console.Write(mesaj);

            if (int.TryParse(Console.ReadLine(), out sayi))
                return sayi;

            Console.WriteLine("Lutfen gecerli bir sayi giriniz.");
        }
    }

    static decimal UcretAl(string mesaj)
    {
        decimal ucret;

        while (true)
        {
            Console.Write(mesaj);

            if (decimal.TryParse(Console.ReadLine(), out ucret) && ucret > 0)
                return ucret;

            Console.WriteLine("Lutfen gecerli bir ucret giriniz.");
        }
    }

    static void Bekle()
    {
        Console.WriteLine();
        Console.WriteLine("Devam etmek icin bir tusa basin...");
        Console.ReadKey();
    }
}

