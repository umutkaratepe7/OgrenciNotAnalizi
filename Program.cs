
using System;

namespace OgrenciNotAnalizi
{
    internal class Program
    {
        const int Kapasite = 100;
        const double VizeOrani = 0.40;
        const double FinalOrani = 0.60;
        const double GecmeNotu = 60;

        static string[] ogrenciAdlari = new string[Kapasite];
        static double[,] notlar = new double[Kapasite, 2];
        static int ogrenciSayisi = 0;

        static void Main(string[] args)
        {
            string secim;

            do
            {
                Console.WriteLine("======================================");
                Console.WriteLine("   ÖĞRENCİ NOT VE BAŞARI ANALİZİ");
                Console.WriteLine("======================================");

                Console.WriteLine("1 - Öğrenci Ekle");
                Console.WriteLine("2 - Öğrencileri Listele");
                Console.WriteLine("3 - Öğrenci Ara");
                Console.WriteLine("4 - Başarıya Göre Sırala");
                Console.WriteLine("5 - Sınıf Başarı Raporu");
                Console.WriteLine("0 - Çıkış");

                Console.Write("Seçiminiz: ");
                secim = Console.ReadLine() ?? "";

                switch (secim)
                {
                    case "1":
                        OgrenciEkle();
                        break;

                    case "2":
                        OgrencileriListele();
                        break;

                    case "3":
                        OgrenciAra();
                        break;

                    case "4":
                        BasariyeGoreSirala();
                        break;

                    case "5":
                        Console.WriteLine("Başarı raporu seçildi.");
                        break;

                    case "0":
                        Console.WriteLine("Program kapatılıyor...");
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim yaptınız!");
                        break;
                }

                Console.WriteLine();

            } while (secim != "0");
        }

        static void OgrenciEkle()
        {
            if (ogrenciSayisi >= Kapasite)
            {
                Console.WriteLine("Öğrenci kapasitesi doldu!");
                return;
            }

            Console.Write("Öğrenci adı ve soyadı: ");
            string ad = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(ad))
            {
                Console.WriteLine("Öğrenci adı boş bırakılamaz!");
                return;
            }

            ogrenciAdlari[ogrenciSayisi] = ad;
            notlar[ogrenciSayisi, 0] = NotAl("Vize notu: ");
            notlar[ogrenciSayisi, 1] = NotAl("Final notu: ");

            ogrenciSayisi++;

            Console.WriteLine("Öğrenci başarıyla eklendi!");
        }

        static double NotAl(string mesaj)
        {
            double not;

            while (true)
            {
                Console.Write(mesaj);

                if (double.TryParse(Console.ReadLine(), out not)
                    && not >= 0 && not <= 100)
                {
                    return not;
                }

                Console.WriteLine("0 ile 100 arasında geçerli bir not giriniz!");
            }
        }

        static double OrtalamaHesapla(double vize, double final)
        {
            return vize * VizeOrani + final * FinalOrani;
        }

        static string HarfNotuHesapla(double ortalama)
        {
            if (ortalama >= 90)
                return "AA";
            else if (ortalama >= 85)
                return "BA";
            else if (ortalama >= 80)
                return "BB";
            else if (ortalama >= 75)
                return "CB";
            else if (ortalama >= 70)
                return "CC";
            else if (ortalama >= 65)
                return "DC";
            else if (ortalama >= 60)
                return "DD";
            else if (ortalama >= 50)
                return "FD";
            else
                return "FF";
        }

        static string BasariDurumu(double ortalama)
        {
            if (ortalama >= GecmeNotu)
                return "Geçti";
            else
                return "Kaldı";
        }


        static void OgrenciAra()
        {
            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("Henüz öğrenci eklenmedi.");
                return;
            }

            Console.Write("Aranacak öğrenci adı: ");
            string aranan = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(aranan))
            {
                Console.WriteLine("Arama alanı boş bırakılamaz!");
                return;
            }

            bool bulundu = false;

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                if (ogrenciAdlari[i].Contains(
                    aranan, StringComparison.CurrentCultureIgnoreCase))
                {
                    OgrenciBilgisiGoster(i);
                    bulundu = true;
                }
            }

            if (!bulundu)
            {
                Console.WriteLine("Aranan öğrenci bulunamadı!");
            }
        }


        static void OgrenciBilgisiGoster(int i)
        {
            double vize = notlar[i, 0];
            double final = notlar[i, 1];
            double ortalama = OrtalamaHesapla(vize, final);

            Console.WriteLine("------------------------------");
            Console.WriteLine("Öğrenci: " + ogrenciAdlari[i]);
            Console.WriteLine("Vize: " + vize);
            Console.WriteLine("Final: " + final);
            Console.WriteLine("Ortalama: " + ortalama.ToString("F2"));
            Console.WriteLine("Harf Notu: " + HarfNotuHesapla(ortalama));
            Console.WriteLine("Durum: " + BasariDurumu(ortalama));
        }


        static void OgrencileriListele()
        {
            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("Henüz öğrenci eklenmedi.");
                return;
            }

            Console.WriteLine("===== ÖĞRENCİ LİSTESİ =====");

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                OgrenciBilgisiGoster(i);
            }
        }

        static void BasariyeGoreSirala()
        {
            if (ogrenciSayisi == 0)
            {
                Console.WriteLine("Henüz öğrenci eklenmedi.");
                return;
            }

            // Orijinal dizilerin sırasını bozmamak için paralel indeks dizisi kullanılır.
            double[] ortalamalar = new double[ogrenciSayisi];
            int[] siraliIndeksler = new int[ogrenciSayisi];

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                ortalamalar[i] = OrtalamaHesapla(notlar[i, 0], notlar[i, 1]);
                siraliIndeksler[i] = i;
            }

            // Array.Sort küçükten büyüğe sıralar; yüksekten düşüğe göstermek için ters çevrilir.
            Array.Sort(ortalamalar, siraliIndeksler);
            Array.Reverse(ortalamalar);
            Array.Reverse(siraliIndeksler);

            Console.WriteLine("===== BAŞARIYA GÖRE SIRALAMA (YÜKSEKTEN DÜŞÜĞE) =====");

            for (int i = 0; i < ogrenciSayisi; i++)
            {
                Console.WriteLine($"\n[{i + 1}. Sıra]");
                OgrenciBilgisiGoster(siraliIndeksler[i]);
            }
        }

    }
}
