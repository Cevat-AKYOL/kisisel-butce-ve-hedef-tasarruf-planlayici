// ===== 1. ÜYE: Veriler, giriş kontrolü, kayıt ekleme, listeleme, arama, özyinelemeli toplam =====
using System; // Console sınıfı için
namespace ButcePlanlayici // Projenin isim uzayı
{
    class KayitIslemleri // Kayıt işlemlerini toplayan sınıf
    {
        public const int MAKS = 50; // Sabit: en fazla kayıt sayısı
        public static int[] aylar = new int[MAKS]; // Kayıtların ayı (1-12)
        public static string[] turler = new string[MAKS]; // "Gelir" veya "Gider"
        public static string[] kategoriler = new string[MAKS]; // Kategori adı
        public static string[] aciklamalar = new string[MAKS]; // Açıklama metni
        public static double[] tutarlar = new double[MAKS]; // Tutar (TL)
        public static int adet = 0; // Dolu kayıt sayısı (sınıf düzeyi değişken)

        static void Yukle(int ay, string tur, string kategori, string aciklama, double tutar) // Bir kaydı dizilere yazar | Demo: metot 4 kez çağrıldı
        {
            aylar[adet] = ay; // Ayı yazar | Demo: 4 kez
            turler[adet] = tur; // Türü boş sıraya yazar | Demo: 4 kez
            kategoriler[adet] = kategori; // Kategoriyi yazar | Demo: 4 kez
            aciklamalar[adet] = aciklama; // Açıklamayı yazar | Demo: 4 kez
            tutarlar[adet] = tutar; // Tutarı yazar | Demo: 4 kez
            adet++; // Kayıt sayısını 1 artırır | Demo: 4 kez
        }

        public static int TamSayiAl(string mesaj, int enAz, int enCok) // Geçerli tam sayı alır | Demo: metot 21 kez çağrıldı
        {
            int sayi; // Girilen sayı | Demo: 21 kez
            bool gecerli; // Giriş doğru mu? | Demo: 21 kez
            do // Doğru giriş yapılana kadar | Demo: 21 kez
            {
                Console.Write(mesaj); // Tur adım 1: soruyu yazar | Demo: 21 kez
                gecerli = int.TryParse(Console.ReadLine(), out sayi) && sayi >= enAz && sayi <= enCok; // Tur adım 2: okur, kontrol eder | Demo: 21 kez
            }
            while (!gecerli); // Tur adım 3: hatalıysa tekrar sorar | Demo: 21 kez kontrol
            return sayi; // Geçerli sayıyı döndürür | Demo: 21 kez
        }

        public static double TutarAl(string mesaj, double enAz) // En az "enAz" olan ondalıklı sayı alır | Demo: metot 8 kez çağrıldı
        {
            double sayi; // Girilen tutar | Demo: 8 kez
            bool gecerli; // Giriş doğru mu? | Demo: 8 kez
            do // Doğru giriş yapılana kadar | Demo: 8 kez
            {
                Console.Write(mesaj); // Tur adım 1: soruyu yazar | Demo: 9 kez
                gecerli = double.TryParse(Console.ReadLine(), out sayi) && sayi >= enAz; // Tur adım 2: okur, kontrol eder | Demo: 9 kez
            }
            while (!gecerli); // Tur adım 3: hatalıysa tekrar sorar | Demo: 9 kez kontrol
            return sayi; // Geçerli tutarı döndürür | Demo: 8 kez
        }

        public static void KayitEkle() // Kullanıcıdan yeni kayıt alır | Demo: metot 4 kez çağrıldı
        {
            if (adet < MAKS) // Dizide yer var mı? | Demo: 4 kez kontrol
            {
                int ay = TamSayiAl("Ay (1-12): ", 1, 12); // Ayı alır | Demo: 4 kez
                int tur = TamSayiAl("Tür (1-Gelir 2-Gider): ", 1, 2); // Türü alır | Demo: 4 kez
                string kategori; // Seçilen kategori adı | Demo: 4 kez
                if (tur == 1) // Gelir mi seçildi? | Demo: 4 kez kontrol
                {
                    int g = TamSayiAl("Gelir (1-Maaş 2-Burs 3-Diğer): ", 1, 3); // Gelir kategorisi numarası | Demo: 1 kez
                    switch (g) // Numarayı ada çevirir | Demo: 1 kez
                    {
                        case 1: kategori = "Maaş"; break; // 1 = Maaş | Demo: 1 kez
                        case 2: kategori = "Burs"; break; // 2 = Burs | Demo: 0 kez
                        default: kategori = "Diğer"; break; // 3 = Diğer | Demo: 0 kez
                    }
                }
                else // Gider seçildiyse
                {
                    int k = TamSayiAl("Gider (1-Market 2-Kira 3-Fatura 4-Ulaşım 5-Diğer): ", 1, 5); // Gider kategorisi numarası | Demo: 3 kez
                    switch (k) // Numarayı ada çevirir | Demo: 3 kez
                    {
                        case 1: kategori = "Market"; break; // 1 = Market | Demo: 2 kez
                        case 2: kategori = "Kira"; break; // 2 = Kira | Demo: 0 kez
                        case 3: kategori = "Fatura"; break; // 3 = Fatura | Demo: 0 kez
                        case 4: kategori = "Ulaşım"; break; // 4 = Ulaşım | Demo: 1 kez
                        default: kategori = "Diğer"; break; // 5 = Diğer | Demo: 0 kez
                    }
                }
                Console.Write("Açıklama: "); // Açıklama ister | Demo: 4 kez
                string aciklama = Console.ReadLine(); // Açıklamayı okur | Demo: 4 kez
                double tutar = TutarAl("Tutar: ", 0.01); // Tutarı alır | Demo: 4 kez
                Yukle(ay, tur == 1 ? "Gelir" : "Gider", kategori, aciklama, tutar); // Bilgileri dizilere yazar | Demo: 4 kez
                Console.WriteLine("Kayıt eklendi."); // Onay mesajı | Demo: 4 kez
            }
            else // Dizi dolduysa
            {
                Console.WriteLine("Liste dolu!"); // Uyarı verir | Demo: 0 kez
            }
        }

        static void Yazdir(int i) // i numaralı kaydı ekrana yazar | Demo: metot 6 kez çağrıldı
        {
            Console.WriteLine($"{i + 1}) Ay:{aylar[i]} {turler[i]} {kategoriler[i]} {aciklamalar[i]} {tutarlar[i]:F2} TL"); // Biçimli satır | Demo: 6 kez
        }

        public static void Listele() // Tüm kayıtları ve toplamları gösterir | Demo: metot 1 kez çağrıldı
        {
            for (int i = 0; i < adet; i++) // i: 0'dan adet-1'e kadar | Demo: döngü 1 kez başladı, koşul 5 kez kontrol edildi, gövde 4 tur döndü
            {
                Yazdir(i); // Tur adım 1: i. kaydı yazar | Demo: 4 kez
            }
            double gelir = ToplamHesapla("Gelir", 0); // Özyinelemeli gelir toplamı | Demo: 1 kez
            double gider = ToplamHesapla("Gider", 0); // Özyinelemeli gider toplamı | Demo: 1 kez
            Console.WriteLine($"Gelir: {gelir:F2}  Gider: {gider:F2}  Kalan: {gelir - gider:F2}"); // Özet | Demo: 1 kez
        }

        public static double ToplamHesapla(string tur, int i) // Özyinelemeli toplam | Demo: metot 10 kez çağrıldı
        {
            if (i >= adet) // Durma koşulu: dizi bitti mi? | Demo: 10 kez kontrol
            {
                return 0; // Bittiyse 0 döner | Demo: 2 kez
            }
            double deger = turler[i] == tur ? tutarlar[i] : 0; // Tür uyuyorsa tutar, değilse 0 | Demo: 8 kez
            return deger + ToplamHesapla(tur, i + 1); // Kendini sonraki kayıt için çağırır | Demo: 8 kez
        }

        public static void Ara() // Kategori veya açıklamada kelime arar | Demo: metot 1 kez çağrıldı
        {
            Console.Write("Aranacak kelime: "); // Kelime ister | Demo: 1 kez
            string aranan = Console.ReadLine().ToLower(); // Küçük harfe çevirir | Demo: 1 kez
            int bulunan = 0; // Bulunan kayıt sayacı | Demo: 1 kez
            for (int i = 0; i < adet; i++) // Tüm kayıtları gezer | Demo: döngü 1 kez başladı, koşul 5 kez kontrol edildi, gövde 4 tur döndü
            {
                if (kategoriler[i].ToLower().Contains(aranan) || aciklamalar[i].ToLower().Contains(aranan)) // Tur adım 1: eşleşme var mı? | Demo: 4 kez kontrol
                {
                    Yazdir(i); // Tur adım 2: eşleşeni yazar | Demo: 2 kez
                    bulunan++; // Tur adım 3: sayacı artırır | Demo: 2 kez
                }
            }
            Console.WriteLine($"{bulunan} kayıt bulundu."); // Sonucu yazar | Demo: 1 kez
        }
    }
}
