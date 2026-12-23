using System;

namespace sosyal_pusula_sınıflar
{
    public abstract class Kullanici : IRaporlanabilir
    {
        private string ad= string.Empty;
        private string soyad = string.Empty;
         
        protected DateTime kayitTarihi;
        public string Ad
        {
            get { return ad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Ad alanı boş bırakılamaz!");
                }
                ad = value.Trim();
            }
        }
        public string Soyad
        {
            get { return soyad; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Soyad alanı boş bırakılamaz!");
                }
                soyad = value.Trim();
            }
        }
        public Kullanici(string ad, string soyad)
        {
            this.Ad = ad;
            this.Soyad = soyad;
            this.kayitTarihi = DateTime.Now;
        }
        public virtual string TamAdGetir()
        {
            return Ad + " " + Soyad;
        }
        public abstract string RolOzetiGetir();

        public virtual string DetayliBilgiOlustur()
        {
            return $"Kullanıcı: {TamAdGetir()} | Kayıt: {kayitTarihi.ToShortDateString()}";
        }
    }
}