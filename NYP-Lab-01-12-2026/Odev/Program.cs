using System;
using System.Collections.Generic;

namespace NYPLabOdev
{
    abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        public abstract void BilgileriGoster();
    }


    interface IAyarlanabilir
    {
        bool Ayarla(int yeniDeger);
    }


    class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }
        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }
        public bool Ayarla(int yeniDeger)
        {
            if (!AcikMi || yeniDeger < 1 || yeniDeger > 100)
            {
                return false;
            }

            Parlaklik = yeniDeger;
            return true;
        }
        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık:%{Parlaklik}");
        }
    }


    class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }
        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24;
        }
        public bool Ayarla(int yeniDeger)
        {
            if (!AcikMi || yeniDeger < 16 || yeniDeger > 30)
            {
                return false;
            }

            HedefSicaklik = yeniDeger;
            return true;
        }
        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Klima | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
        }
    }


    class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override void BilgileriGoster()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Güvenlik Sistemi | Durum: {durum}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Cihaz> cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oda Kliması"),
                new GuvenlikSistemi(3, "Kapı Güvenliği")
            };

            while (true)
            {
                Console.WriteLine("\n--- Akıllı Ev Cihaz Yönetimi ---");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Yeni Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        foreach (Cihaz cihaz in cihazlar)
                        {
                            cihaz.BilgileriGoster();
                        }
                        break;

                    case "2":
                        Console.Write("Cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int yeniKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik girdiniz.");
                            break;
                        }

                        if (CihazBul(cihazlar, yeniKimlik) != null)
                        {
                            Console.WriteLine("Bu kimliğe sahip bir cihaz zaten mevcut.");
                            break;
                        }

                        Console.Write("Cihaz adı: ");
                        string yeniAd = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(yeniAd))
                        {
                            Console.WriteLine("Cihaz adı boş olamaz.");
                            break;
                        }

                        Console.Write("Cihaz türü (1-Lamba, 2-Klima, 3-Güvenlik Sistemi): ");
                        string turSecim = Console.ReadLine();
                        Cihaz yeniCihaz;

                        if (turSecim == "1")
                            yeniCihaz = new Lamba(yeniKimlik, yeniAd.Trim());
                        else if (turSecim == "2")
                            yeniCihaz = new Klima(yeniKimlik, yeniAd.Trim());
                        else if (turSecim == "3")
                            yeniCihaz = new GuvenlikSistemi(yeniKimlik, yeniAd.Trim());
                        else
                        {
                            Console.WriteLine("Geçersiz cihaz türü.");
                            break;
                        }

                        cihazlar.Add(yeniCihaz);
                        Console.WriteLine("Yeni cihaz eklendi.");
                        break;

                    case "3":
                        Console.Write("Açılacak cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik girdiniz.");
                            break;
                        }

                        Cihaz acilacakCihaz = CihazBul(cihazlar, acilacakKimlik);
                        if (acilacakCihaz == null)
                        {
                            Console.WriteLine("Belirtilen kimliğe sahip cihaz bulunamadı.");
                        }
                        else if (acilacakCihaz.AcikMi)
                        {
                            Console.WriteLine($"{acilacakCihaz.Ad} zaten açık.");
                        }
                        else
                        {
                            acilacakCihaz.Ac();
                            Console.WriteLine($"{acilacakCihaz.Ad} açıldı.");
                        }
                        break;

                    case "4":
                        Console.Write("Kapatılacak cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int kapatilacakKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik girdiniz.");
                            break;
                        }

                        Cihaz kapatilacakCihaz = CihazBul(cihazlar, kapatilacakKimlik);
                        if (kapatilacakCihaz == null)
                        {
                            Console.WriteLine("Belirtilen kimliğe sahip cihaz bulunamadı.");
                        }
                        else if (!kapatilacakCihaz.AcikMi)
                        {
                            Console.WriteLine($"{kapatilacakCihaz.Ad} zaten kapalı.");
                        }
                        else
                        {
                            kapatilacakCihaz.Kapat();
                            Console.WriteLine($"{kapatilacakCihaz.Ad} kapatıldı.");
                        }
                        break;

                    case "5":
                        Console.Write("Ayarlanacak cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik girdiniz.");
                            break;
                        }

                        Cihaz ayarlanacakCihaz = CihazBul(cihazlar, ayarlanacakKimlik);
                        if (ayarlanacakCihaz == null)
                        {
                            Console.WriteLine("Belirtilen kimliğe sahip cihaz bulunamadı.");
                            break;
                        }

                        if (!(ayarlanacakCihaz is IAyarlanabilir ayarlanabilir))
                        {
                            Console.WriteLine($"{ayarlanacakCihaz.Ad} ayarlanabilir bir cihaz değildir.");
                            break;
                        }

                        if (!ayarlanacakCihaz.AcikMi)
                        {
                            Console.WriteLine($"{ayarlanacakCihaz.Ad} kapalı olduğu için ayarlanamaz. Önce cihazı açınız.");
                            break;
                        }

                        if (ayarlanacakCihaz is Lamba)
                        {
                            Console.Write("Yeni parlaklık değeri (1-100): ");
                        }
                        else if (ayarlanacakCihaz is Klima)
                        {
                            Console.Write("Yeni hedef sıcaklık değeri (16-30 °C): ");
                        }

                        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                        {
                            Console.WriteLine("Geçersiz sayı girdiniz. Mevcut değer değiştirilmedi.");
                            break;
                        }

                        if (ayarlanabilir.Ayarla(yeniDeger))
                        {
                            Console.WriteLine($"{ayarlanacakCihaz.Ad} başarıyla ayarlandı.");
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz aralık girdiniz. Mevcut değer değiştirilmedi.");
                        }
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
        }

        static Cihaz CihazBul(List<Cihaz> cihazlar, int kimlik)
        {
            foreach (Cihaz cihaz in cihazlar)
            {
                if (cihaz.Kimlik == kimlik)
                {
                    return cihaz;
                }
            }
            return null;
        }
    }
}
