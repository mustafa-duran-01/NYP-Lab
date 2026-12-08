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

    interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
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
            Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: Lamba | Durum: {durum} | Parlaklık: %{Parlaklik}");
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

    class CihazYoneticisi
    {
        private List<Cihaz> cihazlar;
        private IBildirimServisi bildirimServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            this.bildirimServisi = bildirimServisi;
            cihazlar = new List<Cihaz>
            {
                new Lamba(1, "Salon Lambası"),
                new Klima(2, "Oda Kliması"),
                new GuvenlikSistemi(3, "Kapı Güvenliği")
            };
        }

        public Cihaz CihazBul(int kimlik)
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

        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (CihazBul(yeniCihaz.Kimlik) != null)
            {
                Console.WriteLine("Bu kimliğe sahip bir cihaz zaten mevcut.");
                return;
            }

            cihazlar.Add(yeniCihaz);
            bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} eklendi.");
        }

        public void CihazlariListele()
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz yok.");
                return;
            }

            foreach (Cihaz cihaz in cihazlar)
            {
                cihaz.BilgileriGoster();
            }
        }

        public void CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Belirtilen kimliğe sahip cihaz bulunamadı.");
                return;
            }

            if (cihaz.AcikMi)
            {
                Console.WriteLine($"{cihaz.Ad} zaten açık.");
                return;
            }

            cihaz.Ac();
            bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Belirtilen kimliğe sahip cihaz bulunamadı.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"{cihaz.Ad} zaten kapalı.");
                return;
            }

            cihaz.Kapat();
            bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Belirtilen kimliğe sahip cihaz bulunamadı.");
                return;
            }

            if (!(cihaz is IAyarlanabilir ayarlanabilir))
            {
                Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz değildir.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"{cihaz.Ad} kapalı olduğu için ayarlanamaz. Önce cihazı açınız.");
                return;
            }

            if (ayarlanabilir.Ayarla(yeniDeger))
            {
                if (cihaz is Lamba)
                {
                    bildirimServisi.BildirimGonder($"{cihaz.Ad} parlaklığı %{yeniDeger} olarak ayarlandı.");
                }
                else if (cihaz is Klima)
                {
                    bildirimServisi.BildirimGonder($"{cihaz.Ad} {yeniDeger} dereceye ayarlandı.");
                }
                else
                {
                    bildirimServisi.BildirimGonder($"{cihaz.Ad} {yeniDeger} değerine ayarlandı.");
                }
            }
            else
            {
                Console.WriteLine("Geçersiz aralık girdiniz. Mevcut değer değiştirilmedi.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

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
                        yonetici.CihazlariListele();
                        break;

                    case "2":
                        Console.Write("Cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int yeniKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik girdiniz.");
                            break;
                        }

                        if (yonetici.CihazBul(yeniKimlik) != null)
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

                        yonetici.CihazEkle(yeniCihaz);
                        break;

                    case "3":
                        Console.Write("Açılacak cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik girdiniz.");
                            break;
                        }

                        yonetici.CihazAc(acilacakKimlik);
                        break;

                    case "4":
                        Console.Write("Kapatılacak cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int kapatilacakKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik girdiniz.");
                            break;
                        }

                        yonetici.CihazKapat(kapatilacakKimlik);
                        break;

                    case "5":
                        Console.Write("Ayarlanacak cihaz kimliği: ");
                        if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                        {
                            Console.WriteLine("Geçersiz kimlik girdiniz.");
                            break;
                        }

                        Cihaz ayarlanacakCihaz = yonetici.CihazBul(ayarlanacakKimlik);
                        if (ayarlanacakCihaz == null)
                        {
                            Console.WriteLine("Belirtilen kimliğe sahip cihaz bulunamadı.");
                            break;
                        }

                        if (!(ayarlanacakCihaz is IAyarlanabilir))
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

                        yonetici.CihazAyarla(ayarlanacakKimlik, yeniDeger);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Geçersiz seçim.");
                        break;
                }
            }
        }
    }
}
