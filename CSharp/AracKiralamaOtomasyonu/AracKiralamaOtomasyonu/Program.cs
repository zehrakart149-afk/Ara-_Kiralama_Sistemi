
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class Arac
{
    public int Id { get; set; }
    public string Marka { get; set; } = "";
    public string Model { get; set; } = "";
    public int Yil { get; set; }
    public decimal GunlukUcret { get; set; }
    public bool Musait { get; set; } = true;
}

class Musteri
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string Telefon { get; set; } = "";
}

class Kiralama
{
    public int Id { get; set; }
    public int AracId { get; set; }
    public int MusteriId { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public decimal ToplamUcret { get; set; }
    public bool Aktif { get; set; } = true;
}

class Veriler
{
    public List<Arac> Araclar { get; set; } = new();
    public List<Musteri> Musteriler { get; set; } = new();
    public List<Kiralama> Kiralamalar { get; set; } = new();
}

class Program
{
    static List<Arac> araclar = new();
    static List<Musteri> musteriler = new();
    static List<Kiralama> kiralamalar = new();

    static int aracNo = 1;
    static int musteriNo = 1;
    static int kiralamaNo = 1;

    static string dosyaYolu = "arac_kiralama_verileri.json";

    static void Main()
    {
        Yukle();

        if (araclar.Count == 0 && musteriler.Count == 0)
            OrnekVeriler();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("     ARAC KIRALAMA OTOMASYONU");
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

            string secim = Console.ReadLine() ?? "";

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
                case "0":
                    Kaydet();
                    Console.WriteLine("Veriler kaydedildi. Program kapatiliyor.");
                    return;
                default:
                    Console.WriteLine("Gecersiz secim!");
                    Bekle();
                    break;
            }
        }
    }

    static void OrnekVeriler()
    {
        araclar.Add(new Arac
        {
            Id = aracNo++,
            Marka = "Toyota",
            Model = "Corolla",
            Yil = 2022,
            GunlukUcret = 1500,
            Musait = true
        });

        araclar.Add(new Arac
        {
            Id = aracNo++,
            Marka = "Renault",
            Model = "Clio",
            Yil = 2021,
            GunlukUcret = 1200,
            Musait = true
        });

        araclar.Add(new Arac
        {
            Id = aracNo++,
            Marka = "Fiat",
            Model = "Egea",
            Yil = 2023,
            GunlukUcret = 1300,
            Musait = true
        });

        musteriler.Add(new Musteri
        {
            Id = musteriNo++,
            AdSoyad = "Ahmet Yilmaz",
            Telefon = "05551111111"
        });

        musteriler.Add(new Musteri
        {
            Id = musteriNo++,
            AdSoyad = "Ayse Demir",
            Telefon = "05552222222"
        });

        Kaydet();
    }

    static void AracEkle()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC EKLE ---");

        Console.Write("Marka: ");
        string marka = Console.ReadLine() ?? "";

        Console.Write("Model: ");
        string model = Console.ReadLine() ?? "";

        Console.Write("Yil: ");
        int yil = SayiAl();

        Console.Write("Gunluk ucret: ");
        decimal ucret = UcretAl();

        if (string.IsNullOrWhiteSpace(marka) ||
            string.IsNullOrWhiteSpace(model) ||
            yil < 1900 || yil > DateTime.Now.Year + 1 ||
            ucret <= 0)
        {
            Console.WriteLine("Gecersiz bilgi girdiniz.");
            Bekle();
            return;
        }

        araclar.Add(new Arac
        {
            Id = aracNo++,
            Marka = marka,
            Model = model,
            Yil = yil,
            GunlukUcret = ucret,
            Musait = true
        });

        Kaydet();
        Console.WriteLine("Arac basariyla eklendi.");
        Bekle();
    }

    static void AraclariListele()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC LISTESI ---");

        if (araclar.Count == 0)
        {
            Console.WriteLine("Kayitli arac yok.");
        }

        foreach (Arac arac in araclar)
        {
            Console.WriteLine(
                $"ID: {arac.Id} | {arac.Marka} {arac.Model} | " +
                $"Yil: {arac.Yil} | Gunluk: {arac.GunlukUcret} TL | " +
                $"Durum: {(arac.Musait ? "Musait" : "Kirada")}");
        }

        Bekle();
    }

    static void MusteriEkle()
    {
        Console.Clear();
        Console.WriteLine("--- MUSTERI EKLE ---");

        Console.Write("Ad Soyad: ");
        string ad = Console.ReadLine() ?? "";

        Console.Write("Telefon: ");
        string telefon = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(ad) ||
            string.IsNullOrWhiteSpace(telefon))
        {
            Console.WriteLine("Bilgiler bos birakilamaz.");
            Bekle();
            return;
        }

        musteriler.Add(new Musteri
        {
            Id = musteriNo++,
            AdSoyad = ad,
            Telefon = telefon
        });

        Kaydet();
        Console.WriteLine("Musteri basariyla eklendi.");
        Bekle();
    }

    static void MusterileriListele()
    {
        Console.Clear();
        Console.WriteLine("--- MUSTERI LISTESI ---");

        if (musteriler.Count == 0)
        {
            Console.WriteLine("Kayitli musteri yok.");
        }

        foreach (Musteri musteri in musteriler)
        {
            Console.WriteLine(
                $"ID: {musteri.Id} | {musteri.AdSoyad} | " +
                $"Telefon: {musteri.Telefon}");
        }

        Bekle();
    }

    static void AracKirala()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC KIRALA ---");

        List<Arac> musaitAraclar = araclar
            .Where(a => a.Musait)
            .ToList();

        if (musaitAraclar.Count == 0)
        {
            Console.WriteLine("Musait arac bulunmuyor.");
            Bekle();
            return;
        }

        foreach (Arac arac in musaitAraclar)
        {
            Console.WriteLine(
                $"{arac.Id} - {arac.Marka} {arac.Model} - " +
                $"{arac.GunlukUcret} TL/gun");
        }

        Console.Write("Kiralanacak arac ID: ");
        int aracId = SayiAl();

        Arac? secilenArac = araclar.FirstOrDefault(
            a => a.Id == aracId && a.Musait);

        if (secilenArac == null)
        {
            Console.WriteLine("Arac bulunamadi veya musait degil.");
            Bekle();
            return;
        }

        if (musteriler.Count == 0)
        {
            Console.WriteLine("Once musteri eklemelisiniz.");
            Bekle();
            return;
        }

        Console.WriteLine("--- MUSTERILER ---");

        foreach (Musteri musteri in musteriler)
        {
            Console.WriteLine($"{musteri.Id} - {musteri.AdSoyad}");
        }

        Console.Write("Musteri ID: ");
        int musteriId = SayiAl();

        Musteri? secilenMusteri = musteriler.FirstOrDefault(
            m => m.Id == musteriId);

        if (secilenMusteri == null)
        {
            Console.WriteLine("Musteri bulunamadi.");
            Bekle();
            return;
        }

        Console.Write("Kac gun kiralanacak: ");
        int gun = SayiAl();

        if (gun <= 0)
        {
            Console.WriteLine("Gun sayisi 1 veya daha fazla olmalidir.");
            Bekle();
            return;
        }

        DateTime baslangic = DateTime.Today;
        DateTime bitis = baslangic.AddDays(gun);

        decimal toplam = secilenArac.GunlukUcret * gun;

        kiralamalar.Add(new Kiralama
        {
            Id = kiralamaNo++,
            AracId = aracId,
            MusteriId = musteriId,
            Baslangic = baslangic,
            Bitis = bitis,
            ToplamUcret = toplam,
            Aktif = true
        });

        secilenArac.Musait = false;

        Kaydet();

        Console.WriteLine("Arac basariyla kiralandi.");
        Console.WriteLine($"Toplam ucret: {toplam} TL");
        Console.WriteLine($"Teslim tarihi: {bitis:dd.MM.yyyy}");
        Bekle();
    }

    static void AracIadeEt()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC IADE ---");

        List<Kiralama> aktifler = kiralamalar
            .Where(k => k.Aktif)
            .ToList();

        if (aktifler.Count == 0)
        {
            Console.WriteLine("Aktif kiralama bulunmuyor.");
            Bekle();
            return;
        }

        foreach (Kiralama kiralama in aktifler)
        {
            Arac? arac = araclar.FirstOrDefault(
                a => a.Id == kiralama.AracId);

            Musteri? musteri = musteriler.FirstOrDefault(
                m => m.Id == kiralama.MusteriId);

            Console.WriteLine(
                $"Kiralama ID: {kiralama.Id} | " +
                $"Arac: {arac?.Marka} {arac?.Model} | " +
                $"Musteri: {musteri?.AdSoyad}");
        }

        Console.Write("Iade edilecek kiralama ID: ");
        int id = SayiAl();

        Kiralama? secilen = kiralamalar.FirstOrDefault(
            k => k.Id == id && k.Aktif);

        if (secilen == null)
        {
            Console.WriteLine("Aktif kiralama bulunamadi.");
            Bekle();
            return;
        }

        secilen.Aktif = false;

        Arac? iadeAraci = araclar.FirstOrDefault(
            a => a.Id == secilen.AracId);

        if (iadeAraci != null)
        {
            iadeAraci.Musait = true;
        }

        Kaydet();
        Console.WriteLine("Arac iadesi tamamlandi.");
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
        Console.WriteLine(
            $"Toplam kiralama geliri: {kiralamalar.Sum(k => k.ToplamUcret)} TL");

        Bekle();
    }

    static void AracAra()
    {
        Console.Clear();
        Console.WriteLine("--- ARAC ARA ---");

        Console.WriteLine("1 - Marka veya modele göre ara");
        Console.WriteLine("2 - Yıla göre ara");
        Console.Write("Seciminiz: ");

        string secim = Console.ReadLine() ?? "";

        List<Arac> sonuc = new List<Arac>();

        if (secim == "1")
        {
            Console.Write("Aranacak marka veya model: ");
            string aranan = Console.ReadLine() ?? "";

            sonuc = araclar
                .Where(a =>
                    a.Marka.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    a.Model.Contains(aranan, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        else if (secim == "2")
        {
            Console.Write("Arac yili: ");
            int yil = SayiAl();

            sonuc = araclar.Where(a => a.Yil == yil).ToList();
        }
        else
        {
            Console.WriteLine("Gecersiz secim!");
            Bekle();
            return;
        }

        if (sonuc.Count == 0)
        {
            Console.WriteLine("Arac bulunamadi.");
        }

        foreach (Arac arac in sonuc)
        {
            Console.WriteLine(
                $"{arac.Id} - {arac.Marka} {arac.Model} - " +
                $"{arac.GunlukUcret} TL - " +
                $"{(arac.Musait ? "Musait" : "Kirada")}");
        }

        Bekle();
    }

    static int SayiAl()
    {
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int sayi))
                return sayi;

            Console.Write("Gecerli bir tam sayi girin: ");
        }
    }

    static decimal UcretAl()
    {
        while (true)
        {
            string giris = (Console.ReadLine() ?? "").Replace(',', '.');

            if (decimal.TryParse(
                giris,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal ucret))
            {
                return ucret;
            }

            Console.Write("Gecerli bir ucret girin: ");
        }
    }

    static void Kaydet()
    {
        Veriler veri = new Veriler
        {
            Araclar = araclar,
            Musteriler = musteriler,
            Kiralamalar = kiralamalar
        };

        string json = JsonSerializer.Serialize(
            veri,
            new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(dosyaYolu, json);
    }

    static void Yukle()
    {
        if (!File.Exists(dosyaYolu))
            return;

        try
        {
            string json = File.ReadAllText(dosyaYolu);
            Veriler? veri = JsonSerializer.Deserialize<Veriler>(json);

            if (veri != null)
            {
                araclar = veri.Araclar ?? new List<Arac>();
                musteriler = veri.Musteriler ?? new List<Musteri>();
                kiralamalar = veri.Kiralamalar ?? new List<Kiralama>();

                aracNo = araclar.Count > 0
                    ? araclar.Max(a => a.Id) + 1 : 1;

                musteriNo = musteriler.Count > 0
                    ? musteriler.Max(m => m.Id) + 1 : 1;

                kiralamaNo = kiralamalar.Count > 0
                    ? kiralamalar.Max(k => k.Id) + 1 : 1;
            }
        }
        catch
        {
            Console.WriteLine("Kayit dosyasi okunamadi.");
        }
    }

    static void Bekle()
    {
        Console.WriteLine();
        Console.WriteLine("Devam etmek icin bir tusa basin...");
        Console.ReadKey();
    }
}
