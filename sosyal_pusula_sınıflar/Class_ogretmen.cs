using System;

namespace sosyal_pusula_sınıflar
{
    public class Ogretmen : Kullanici
    {
        private string brans=string.Empty;
        private string gorus=string.Empty;

        public string Brans
        {
            get { return brans; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Öğretmen branşı seçilmelidir!");
                }
                brans = value;
            }
        }
        public string Gorus
        {
            get { return gorus; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    gorus = "Görüş belirtilmedi.";
                }
                else
                {
                    gorus = value.Trim();
                }
            }
        }
        public Ogretmen(string ad, string soyad, string brans, string gorus) : base(ad, soyad)
        {
            this.Brans = brans;
            this.Gorus = gorus;
        }
        public override string TamAdGetir()
        {
            return base.TamAdGetir() + " (" + Brans + " Öğretmeni)";
        }
        public override string RolOzetiGetir()
        {
            return "Rol: Öğretmen | Branş: " + Brans + " | Kayıt: " + kayitTarihi.ToShortDateString();
        }
        public override string DetayliBilgiOlustur()
        {
            return $"[ÖĞRETMEN KAYDI] {TamAdGetir()} | {RolOzetiGetir()} | Görüş: {Gorus}";
        }
    }
}