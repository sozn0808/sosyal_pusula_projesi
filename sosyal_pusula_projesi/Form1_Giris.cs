
using System;
using System.Drawing;
using System.Windows.Forms;
using sosyal_pusula_sınıflar; // Sınıf projemizi bağladık

namespace sosyal_pusula_projesi
{
    public partial class Form1_Giris : Form
    {
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblKullaniciTuru;
        private RadioButton rbOgretmen;
        private RadioButton rbVeli;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnGirisYap;

        public Form1_Giris()
        {
            InitializeComponent();
            ArayuzuKodlaOlustur();
        }

        private void ArayuzuKodlaOlustur()
        {
            // Form Ayarları
            this.Text = "GİRİŞ PANELİ";
            this.Size = new Size(700, 750);
            this.BackColor = Color.FromArgb(224, 224, 224);
            this.StartPosition = FormStartPosition.CenterScreen;

            Color maviRenk = Color.FromArgb(51, 102, 153);

            // Ana Başlık
            lblBaslik = new Label();
            lblBaslik.Text = "SOSYAL PUSULA";
            lblBaslik.Font = new Font("Georgia", 20, FontStyle.Bold);
            lblBaslik.ForeColor = maviRenk;
            lblBaslik.Location = new Point(60, 30);
            lblBaslik.AutoSize = true;
            this.Controls.Add(lblBaslik);

            // Alt Başlık
            lblAltBaslik = new Label();
            lblAltBaslik.Text = "Ogrenci davranıs ve uyum pusulası";
            lblAltBaslik.Font = new Font("Georgia", 13, FontStyle.Regular);
            lblAltBaslik.ForeColor = maviRenk;
            lblAltBaslik.Location = new Point(45, 68);
            lblAltBaslik.AutoSize = true;
            this.Controls.Add(lblAltBaslik);

            // Kullanıcı Türü Etiketi
            lblKullaniciTuru = new Label();
            lblKullaniciTuru.Text = "Kullanıcı Turu:";
            lblKullaniciTuru.Font = new Font("Segoe UI", 14, FontStyle.Regular);
            lblKullaniciTuru.ForeColor = maviRenk;
            lblKullaniciTuru.Location = new Point(220, 160);
            lblKullaniciTuru.AutoSize = true;
            this.Controls.Add(lblKullaniciTuru);

            // Öğretmen Seçeneği
            rbOgretmen = new RadioButton();
            rbOgretmen.Text = "ogretmen";
            rbOgretmen.Font = new Font("Segoe UI", 13, FontStyle.Regular);
            rbOgretmen.ForeColor = maviRenk;
            rbOgretmen.Location = new Point(240, 180);
            rbOgretmen.Size = new Size(115, 28);
            rbOgretmen.AutoSize = true;
            rbOgretmen.RightToLeft = RightToLeft.Yes;
            this.Controls.Add(rbOgretmen);

            // Veli Seçeneği
            rbVeli = new RadioButton();
            rbVeli.Text = "veli";
            rbVeli.Font = new Font("Segoe UI", 13, FontStyle.Regular);
            rbVeli.ForeColor = maviRenk;
            rbVeli.Location = new Point(292, 215);
            rbVeli.Size = new Size(115, 28);
            rbVeli.AutoSize = true;
            rbVeli.RightToLeft = RightToLeft.Yes;
            this.Controls.Add(rbVeli);

            // Kullanıcı Adı Etiketi
            lblKullaniciAdi = new Label();
            lblKullaniciAdi.Text = "Kullanıcı Adı:";
            lblKullaniciAdi.Font = new Font("Segoe UI", 13, FontStyle.Regular);
            lblKullaniciAdi.ForeColor = maviRenk;
            lblKullaniciAdi.Location = new Point(220, 300);
            lblKullaniciAdi.AutoSize = true;
            this.Controls.Add(lblKullaniciAdi);

            // Kullanıcı Adı Kutusu
            txtKullaniciAdi = new TextBox();
            txtKullaniciAdi.Font = new Font("Segoe UI", 12);
            txtKullaniciAdi.Location = new Point(220, 335);
            txtKullaniciAdi.Size = new Size(230, 32);
            txtKullaniciAdi.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtKullaniciAdi);

            // Şifre Etiketi
            lblSifre = new Label();
            lblSifre.Text = "Sifre:";
            lblSifre.Font = new Font("Segoe UI", 13, FontStyle.Regular);
            lblSifre.ForeColor = maviRenk;
            lblSifre.Location = new Point(220, 400);
            lblSifre.AutoSize = true;
            this.Controls.Add(lblSifre);

            // Şifre Kutusu
            txtSifre = new TextBox();
            txtSifre.Font = new Font("Segoe UI", 12);
            txtSifre.Location = new Point(220, 435);
            txtSifre.Size = new Size(230, 32);
            txtSifre.PasswordChar = '*';
            txtSifre.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtSifre);

            // Giriş Yap Butonu
            btnGirisYap = new Button();
            btnGirisYap.Text = "GİRİŞ YAP";
            btnGirisYap.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnGirisYap.BackColor = maviRenk;
            btnGirisYap.ForeColor = Color.White;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.Location = new Point(275, 515);
            btnGirisYap.Size = new Size(125, 45);
            btnGirisYap.Click += BtnGirisYap_Click;
            this.Controls.Add(btnGirisYap);
        }

        private void BtnGirisYap_Click(object sender, EventArgs e)
        {
            string kAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifreyi doldurunuz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rbOgretmen.Checked)
            {
                Form2_ogretmen frmOgretmen = new Form2_ogretmen();
                frmOgretmen.Show();
                this.Hide();
            }
            else if (rbVeli.Checked)
            {
                Form5_veli frmVeli = new Form5_veli();
                frmVeli.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Lütfen kullanıcı türünü (ogretmen veya veli) seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}