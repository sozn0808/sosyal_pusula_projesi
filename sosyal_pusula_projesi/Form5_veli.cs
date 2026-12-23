using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using sosyal_pusula_sınıflar;

namespace sosyal_pusula_projesi
{
    public partial class Form5_veli : Form
    {
        private Label lblHosgeldiniz;
        private Label lblVeliAd;
        private TextBox txtVeliAd;
        private Label lblVeliSoyad;
        private TextBox txtVeliSoyad;
        private Label lblOgrenciAd;
        private TextBox txtOgrenciAd;
        private Label lblOgrenciSoyad;
        private TextBox txtOgrenciSoyad;
        private Label lblVeliGorus;
        private TextBox txtVeliGorus;
        private Button btnKaydet;
        private Button btnSonucGor;
        private Button btnCikisYap;
        private Label lblLogo;
        private Label lblAltLogo;

        public Form5_veli()
        {
            InitializeComponent();
            ArayuzuKodlaOlustur();
        }

        private void ArayuzuKodlaOlustur()
        {
            // Form Ayarları
            this.Text = "VELİ PANELİ";
            this.Size = new Size(700, 750);
            this.BackColor = Color.FromArgb(224, 224, 224);
            this.StartPosition = FormStartPosition.CenterScreen;

            Color maviRenk = Color.FromArgb(51, 102, 153);

            // Üst Başlık
            lblHosgeldiniz = new Label();
            lblHosgeldiniz.Text = "Veli sayfasına hosgeldiniz";
            lblHosgeldiniz.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblHosgeldiniz.ForeColor = maviRenk;
            lblHosgeldiniz.Location = new Point(195, 40);
            lblHosgeldiniz.AutoSize = true;
            this.Controls.Add(lblHosgeldiniz);

            // Veli Ad
            lblVeliAd = new Label();
            lblVeliAd.Text = "Veli Ad:";
            lblVeliAd.Font = new Font("Segoe UI", 13);
            lblVeliAd.ForeColor = maviRenk;
            lblVeliAd.Location = new Point(190, 120);
            lblVeliAd.AutoSize = true;
            this.Controls.Add(lblVeliAd);

            txtVeliAd = new TextBox();
            txtVeliAd.Font = new Font("Segoe UI", 12);
            txtVeliAd.Location = new Point(335, 118);
            txtVeliAd.Size = new Size(220, 32);
            txtVeliAd.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtVeliAd);

            // Veli Soyad
            lblVeliSoyad = new Label();
            lblVeliSoyad.Text = "Veli Soyad:";
            lblVeliSoyad.Font = new Font("Segoe UI", 13);
            lblVeliSoyad.ForeColor = maviRenk;
            lblVeliSoyad.Location = new Point(165, 175);
            lblVeliSoyad.AutoSize = true;
            this.Controls.Add(lblVeliSoyad);

            txtVeliSoyad = new TextBox();
            txtVeliSoyad.Font = new Font("Segoe UI", 12);
            txtVeliSoyad.Location = new Point(335, 173);
            txtVeliSoyad.Size = new Size(220, 32);
            txtVeliSoyad.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtVeliSoyad);

            // Öğrenci Ad
            lblOgrenciAd = new Label();
            lblOgrenciAd.Text = "Ogrenci Ad:";
            lblOgrenciAd.Font = new Font("Segoe UI", 13);
            lblOgrenciAd.ForeColor = maviRenk;
            lblOgrenciAd.Location = new Point(160, 230);
            lblOgrenciAd.AutoSize = true;
            this.Controls.Add(lblOgrenciAd);

            txtOgrenciAd = new TextBox();
            txtOgrenciAd.Font = new Font("Segoe UI", 12);
            txtOgrenciAd.Location = new Point(335, 228);
            txtOgrenciAd.Size = new Size(220, 32);
            txtOgrenciAd.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtOgrenciAd);

            // Öğrenci Soyad
            lblOgrenciSoyad = new Label();
            lblOgrenciSoyad.Text = "Ogrenci Soyad:";
            lblOgrenciSoyad.Font = new Font("Segoe UI", 13);
            lblOgrenciSoyad.ForeColor = maviRenk;
            lblOgrenciSoyad.Location = new Point(135, 285);
            lblOgrenciSoyad.AutoSize = true;
            this.Controls.Add(lblOgrenciSoyad);

            txtOgrenciSoyad = new TextBox();
            txtOgrenciSoyad.Font = new Font("Segoe UI", 12);
            txtOgrenciSoyad.Location = new Point(335, 283);
            txtOgrenciSoyad.Size = new Size(220, 32);
            txtOgrenciSoyad.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtOgrenciSoyad);

            // Veli Görüşü
            lblVeliGorus = new Label();
            lblVeliGorus.Text = "Veli Gorusu:";
            lblVeliGorus.Font = new Font("Segoe UI", 13);
            lblVeliGorus.ForeColor = maviRenk;
            lblVeliGorus.Location = new Point(165, 340);
            lblVeliGorus.AutoSize = true;
            this.Controls.Add(lblVeliGorus);

            txtVeliGorus = new TextBox();
            txtVeliGorus.Font = new Font("Segoe UI", 12);
            txtVeliGorus.Location = new Point(335, 338);
            txtVeliGorus.Size = new Size(220, 65);
            txtVeliGorus.Multiline = true;
            txtVeliGorus.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtVeliGorus);

            // Bilgileri Kaydet Butonu
            btnKaydet = new Button();
            btnKaydet.Text = "BİLGİLERİ KAYDET";
            btnKaydet.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnKaydet.BackColor = maviRenk;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Location = new Point(150, 445);
            btnKaydet.Size = new Size(185, 45);
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            // Değerlendirme Sonucunu Gör Butonu
            btnSonucGor = new Button();

            btnSonucGor.Text = "SONUCU GORUNTULE";
            btnSonucGor.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnSonucGor.BackColor = maviRenk;
            btnSonucGor.ForeColor = Color.White;
            btnSonucGor.FlatStyle = FlatStyle.Flat;
            btnSonucGor.FlatAppearance.BorderSize = 0;
            btnSonucGor.Location = new Point(365, 445);
            btnSonucGor.Size = new Size(190, 45);
            btnSonucGor.Click += BtnSonucGor_Click;
            this.Controls.Add(btnSonucGor);

            // Sol Alt Çıkış Yap Butonu
            btnCikisYap = new Button();
            btnCikisYap.Text = "cıkıs yap";
            btnCikisYap.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCikisYap.BackColor = maviRenk;
            btnCikisYap.ForeColor = Color.White;
            btnCikisYap.FlatStyle = FlatStyle.Flat;
            btnCikisYap.FlatAppearance.BorderSize = 0;
            btnCikisYap.Location = new Point(25, 650);
            btnCikisYap.Size = new Size(95, 35);
            btnCikisYap.Click += BtnCikisYap_Click;
            this.Controls.Add(btnCikisYap);

            // Sağ Alt Logo
            lblLogo = new Label();
            lblLogo.Text = "SOSYAL PUSULA";
            lblLogo.Font = new Font("Georgia", 13, FontStyle.Bold);
            lblLogo.ForeColor = maviRenk;
            lblLogo.Location = new Point(460, 635);
            lblLogo.AutoSize = true;
            this.Controls.Add(lblLogo);

            lblAltLogo = new Label();
            lblAltLogo.Text = "Ogrenci davranıs ve uyum pusulası";
            lblAltLogo.Font = new Font("Georgia", 9);
            lblAltLogo.ForeColor = maviRenk;
            lblAltLogo.Location = new Point(445, 658);
            lblAltLogo.AutoSize = true;
            this.Controls.Add(lblAltLogo);
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVeliAd.Text) || string.IsNullOrWhiteSpace(txtVeliSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtOgrenciAd.Text) || string.IsNullOrWhiteSpace(txtOgrenciSoyad.Text))
            {
                MessageBox.Show("Lütfen Veli ve Öğrenci ad-soyad bilgilerini eksiksiz doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DegerlendirmeSistemi.AktifVeli = new Veli(
                    txtVeliAd.Text.Trim(),
                    txtVeliSoyad.Text.Trim(),
                    txtOgrenciAd.Text.Trim(),
                    txtOgrenciSoyad.Text.Trim(),
                    txtVeliGorus.Text.Trim()
                );

                MessageBox.Show("Veli ve öğrenci bilgileri başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSonucGor_Click(object sender, EventArgs e)
        {
            if (DegerlendirmeSistemi.Test1Puanlari.Count == 0 && DegerlendirmeSistemi.Test2Puanlari.Count == 0)
            {
                MessageBox.Show("Öğretmen tarafından henüz bir değerlendirme testi tamamlanmamış...");
                return;
            }

            double dersIciOrt = DegerlendirmeSistemi.Test1Ortalama();
            double davranisOrt = DegerlendirmeSistemi.Test2Ortalama();
            double genelOrt = DegerlendirmeSistemi.OrtalamaHesapla();

            string ogretmenBilgi = "Belirtilmedi";
            string ogretmenGorus = "Görüş girilmemiş.";
            string ogrenciAdi = txtOgrenciAd.Text.Trim() + " " + txtOgrenciSoyad.Text.Trim();

            string ogretmenRolOzeti = "";
            if (DegerlendirmeSistemi.AktifOgretmen != null)
            {
                ogretmenBilgi = DegerlendirmeSistemi.AktifOgretmen.TamAdGetir();
                ogretmenGorus = DegerlendirmeSistemi.AktifOgretmen.Gorus;
                ogretmenRolOzeti = DegerlendirmeSistemi.AktifOgretmen.RolOzetiGetir();
            }

            string veliRolOzeti = "";
            if (DegerlendirmeSistemi.AktifVeli != null)
            {
                ogrenciAdi = DegerlendirmeSistemi.AktifVeli.OgrenciAd + " " + DegerlendirmeSistemi.AktifVeli.OgrenciSoyad;
                veliRolOzeti = DegerlendirmeSistemi.AktifVeli.RolOzetiGetir();
            }

            string rapor = "Öğrenci: " + ogrenciAdi + "\n" +
                           "Değerlendiren: " + ogretmenBilgi + "\n" +
                           ogretmenRolOzeti + "\n" +
                           veliRolOzeti + "\n\n" +
                           "• Ders İçi Performans Ortalaması: " + dersIciOrt.ToString("F2") + " / 5.00\n" +
                           "• Davranış ve Uyum Ortalaması: " + davranisOrt.ToString("F2") + " / 5.00\n" +
                           "• GENEL ORTALAMA: " + genelOrt.ToString("F2") + " / 5.00\n\n" +
                           "Öğretmen Görüşü:\n" + ogretmenGorus;

            MessageBox.Show(rapor, "Öğrenci Değerlendirme Raporu", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }


        private void BtnCikisYap_Click(object sender, EventArgs e)
        {
            Form1_Giris giris = new Form1_Giris();
            giris.Show();
            this.Close();
        }
    }
}