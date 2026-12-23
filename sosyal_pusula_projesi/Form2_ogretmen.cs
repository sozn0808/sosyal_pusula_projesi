using System;
using System.Drawing;
using System.Windows.Forms;
using sosyal_pusula_sınıflar;

namespace sosyal_pusula_projesi
{
    public partial class Form2_ogretmen : Form
    {
        private Label lblHosgeldiniz;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblSoyad;
        private TextBox txtSoyad;
        private Label lblBrans;
        private ComboBox cmbBrans;
        private Label lblGorus;
        private TextBox txtGorus;
        private Label lblTestBaslik;
        private Button btnTestiBaslat;
        private Button btnCikisYap;
        private Label lblLogo;
        private Label lblAltLogo;

        public Form2_ogretmen()
        {
            InitializeComponent();
            ArayuzuKodlaOlustur();
        }

        private void ArayuzuKodlaOlustur()
        {
            // Form Ayarları
            this.Text = "ÖĞRETMEN PANELİ";
            this.Size = new Size(700, 750);
            this.BackColor = Color.FromArgb(224, 224, 224);
            this.StartPosition = FormStartPosition.CenterScreen;

            Color maviRenk = Color.FromArgb(51, 102, 153);

            // Üst Başlık
            lblHosgeldiniz = new Label();
            lblHosgeldiniz.Text = "Ogretmen sayfasına hosgeldiniz";
            lblHosgeldiniz.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblHosgeldiniz.ForeColor = maviRenk;
            lblHosgeldiniz.Location = new Point(165, 45);
            lblHosgeldiniz.AutoSize = true;
            this.Controls.Add(lblHosgeldiniz);

            // Öğretmen Ad
            lblAd = new Label();
            lblAd.Text = "Ogretmen Ad:";
            lblAd.Font = new Font("Segoe UI", 13);
            lblAd.ForeColor = maviRenk;
            lblAd.Location = new Point(165, 160);
            lblAd.AutoSize = true;
            this.Controls.Add(lblAd);

            txtAd = new TextBox();
            txtAd.Font = new Font("Segoe UI", 12);
            txtAd.Location = new Point(335, 158);
            txtAd.Size = new Size(220, 32);
            txtAd.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtAd);

            // Öğretmen Soyad
            lblSoyad = new Label();
            lblSoyad.Text = "Ogretmen Soyad:";
            lblSoyad.Font = new Font("Segoe UI", 13);
            lblSoyad.ForeColor = maviRenk;
            lblSoyad.Location = new Point(135, 225);
            lblSoyad.AutoSize = true;
            this.Controls.Add(lblSoyad);

            txtSoyad = new TextBox();
            txtSoyad.Font = new Font("Segoe UI", 12);
            txtSoyad.Location = new Point(335, 223);
            txtSoyad.Size = new Size(220, 32);
            txtSoyad.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtSoyad);

            // Öğretmen Branşı
            lblBrans = new Label();
            lblBrans.Text = "Ogretmen Bransı:";
            lblBrans.Font = new Font("Segoe UI", 13);
            lblBrans.ForeColor = maviRenk;
            lblBrans.Location = new Point(135, 290);
            lblBrans.AutoSize = true;
            this.Controls.Add(lblBrans);

            cmbBrans = new ComboBox();
            cmbBrans.Font = new Font("Segoe UI", 12);
            cmbBrans.Location = new Point(335, 288);
            cmbBrans.Size = new Size(220, 32);
            cmbBrans.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBrans.Items.AddRange(new string[] { "Sınıf Öğretmeni", "Matematik", "Türkçe", "Fen Bilimleri", "Sosyal Bilgiler", "Rehberlik / PDR", "İngilizce" });
            this.Controls.Add(cmbBrans);

            // Öğretmen Görüşü
            lblGorus = new Label();
            lblGorus.Text = "Ogretmen Gorusu:";
            lblGorus.Font = new Font("Segoe UI", 13);
            lblGorus.ForeColor = maviRenk;
            lblGorus.Location = new Point(135, 355);
            lblGorus.AutoSize = true;
            this.Controls.Add(lblGorus);

            txtGorus = new TextBox();
            txtGorus.Font = new Font("Segoe UI", 12);
            txtGorus.Location = new Point(335, 353);
            txtGorus.Size = new Size(220, 32);
            txtGorus.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtGorus);

            // Değerlendirme Testi Bölümü
            lblTestBaslik = new Label();
            lblTestBaslik.Text = "Ogretmen Degerlendirme Testi:";
            lblTestBaslik.Font = new Font("Segoe UI", 13);
            lblTestBaslik.ForeColor = maviRenk;
            lblTestBaslik.Location = new Point(65, 455);
            lblTestBaslik.AutoSize = true;
            this.Controls.Add(lblTestBaslik);

            btnTestiBaslat = new Button();
            btnTestiBaslat.Text = "TESTİ BASLAT";
            btnTestiBaslat.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnTestiBaslat.BackColor = maviRenk;
            btnTestiBaslat.ForeColor = Color.White;
            btnTestiBaslat.FlatStyle = FlatStyle.Flat;
            btnTestiBaslat.FlatAppearance.BorderSize = 0;
            btnTestiBaslat.Location = new Point(390, 445);
            btnTestiBaslat.Size = new Size(165, 45);
            btnTestiBaslat.Click += BtnTestiBaslat_Click;
            this.Controls.Add(btnTestiBaslat);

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

        private void BtnTestiBaslat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text) || cmbBrans.SelectedItem == null)
            {
                MessageBox.Show("Lütfen Ad, Soyad ve Branş alanlarını eksiksiz doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Ogretmen sınıfından yeni nesne üretip sisteme kaydediyoruz
                DegerlendirmeSistemi.AktifOgretmen = new Ogretmen(
                    txtAd.Text.Trim(),
                    txtSoyad.Text.Trim(),
                    cmbBrans.SelectedItem.ToString(),
                    txtGorus.Text.Trim()
                );

                Form3_dersiciperformans frmDersIci = new Form3_dersiciperformans();
                frmDersIci.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCikisYap_Click(object sender, EventArgs e)
        {
            Form1_Giris giris = new Form1_Giris();
            giris.Show();
            this.Close();
        }
    }
}