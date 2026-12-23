using System;

namespace sosyal_pusula_sınıflar
{
    public class Veli : Kullanici
    {
        private string ogrenciAd = string.Empty ;
        private string ogrenciSoyad= string.Empty;
        private string veliGorus= string.Empty;


        public string OgrenciAd
        {
            get { return ogrenciAd; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Öğrenci adı boş bırakılamaz!");
                }
                ogrenciAd = value.Trim();
            }
        }
        public string OgrenciSoyad
        {
            get { return ogrenciSoyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Öğrenci soyadı boş bırakılamaz!");
                }
                ogrenciSoyad = value.Trim();
            }
        }
        public string VeliGorus
        {
            get { return veliGorus; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    veliGorus = "Veli görüşü girilmedi.";
                }
                else
                {
                    veliGorus = value.Trim();
                }
            }
        }
        public Veli(string ad, string soyad, string ogrenciAd, string ogrenciSoyad, string veliGorus) : base(ad, soyad)
        {
            this.OgrenciAd = ogrenciAd;
            this.OgrenciSoyad = ogrenciSoyad;
            this.VeliGorus = veliGorus;
        }
        public override string TamAdGetir()
        {
            return base.TamAdGetir() + " (Veli)";
        }
        public override string RolOzetiGetir()
        {
            return "Rol: Veli | Öğrenci: " + OgrenciAd + " " + OgrenciSoyad + " | Kayıt: " + kayitTarihi.ToShortDateString();
        }
        public override string DetayliBilgiOlustur()
        {
            return $"[VELİ KAYDI] {TamAdGetir()} | Öğrenci: {OgrenciAd} {OgrenciSoyad} | Görüş: {VeliGorus}";
        }
    }
}