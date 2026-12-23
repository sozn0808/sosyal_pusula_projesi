using System;
using System.Drawing;
using System.Windows.Forms;
using sosyal_pusula_sınıflar;

namespace sosyal_pusula_projesi
{
    public partial class Form3_dersiciperformans : Form
    {
        private Label lblUstBaslik;
        private Label lblAnaBaslik;
        private Label lblCokZayif;
        private Label lblCokIyi;
        private Button btnDevamEt;
        private Button btnCikisYap;
        private Label lblLogo;
        private Label lblAltLogo;

        // 5 soru için her birinde 5 seçenekli RadioButton dizisi[cite: 25]
        private RadioButton[,] secenekler = new RadioButton[5, 5];

        public Form3_dersiciperformans()
        {
            InitializeComponent();
            ArayuzuKodlaOlustur();
        }

        private void ArayuzuKodlaOlustur()
        {
            // Form Ayarları
            this.Text = "DEĞERLENDİRME TESTİ PANELİ";
            this.Size = new Size(780, 750);
            this.BackColor = Color.FromArgb(224, 224, 224);
            this.StartPosition = FormStartPosition.CenterScreen;

            Color maviRenk = Color.FromArgb(51, 102, 153);

            // Üst Karşılama Yazısı
            lblUstBaslik = new Label();
            lblUstBaslik.Text = "Hosgeldiniz teste baslıyoruz";
            lblUstBaslik.Font = new Font("Segoe UI Light", 15);
            lblUstBaslik.ForeColor = maviRenk;
            lblUstBaslik.Location = new Point(30, 30);
            lblUstBaslik.AutoSize = true;
            this.Controls.Add(lblUstBaslik);

            // Ana Başlık
            lblAnaBaslik = new Label();
            lblAnaBaslik.Text = "Ders İçi Performans Degerlendirme";
            lblAnaBaslik.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            lblAnaBaslik.ForeColor = maviRenk;
            lblAnaBaslik.Location = new Point(170, 95);
            lblAnaBaslik.AutoSize = true;
            this.Controls.Add(lblAnaBaslik);

            // Ölçek Etiketleri
            lblCokZayif = new Label();
            lblCokZayif.Text = "çok zayıf";
            lblCokZayif.Font = new Font("Segoe UI", 9);
            lblCokZayif.ForeColor = maviRenk;
            lblCokZayif.Location = new Point(455, 145);
            lblCokZayif.AutoSize = true;
            this.Controls.Add(lblCokZayif);

            lblCokIyi = new Label();
            lblCokIyi.Text = "çok iyi";
            lblCokIyi.Font = new Font("Segoe UI", 9);
            lblCokIyi.ForeColor = maviRenk;
            lblCokIyi.Location = new Point(675, 145);
            lblCokIyi.AutoSize = true;
            this.Controls.Add(lblCokIyi);

            // Figma'daki 5 Soru
            string[] sorular = {
                "Derse katılım durumu nasıl?",
                "Odevlerini ne kadar düzenli yapıyor?",
                "Aldıgı sorumlulukları yerine getiriyor mu?",
                "Bildiklerini ne kadar uygulayabiliyor?",
                "Ogrenmeye ne kadar acık?"
            };

            // Soruları ve 1-5 Puan Seçeneklerini Döngüyle Yerleştirme[cite: 25]
            for (int i = 0; i < sorular.Length; i++)
            {
                int yKonumu = 175 + (i * 55);

                Label lblSoru = new Label();
                lblSoru.Text = sorular[i];
                lblSoru.Font = new Font("Segoe UI", 13);
                lblSoru.ForeColor = maviRenk;
                lblSoru.Location = new Point(45, yKonumu + 5);
                lblSoru.AutoSize = true;
                this.Controls.Add(lblSoru);

                // Her sorunun seçeneklerini birbirinden bağımsız gruplamak için Panel
                Panel pnlSecenek = new Panel();
                pnlSecenek.Location = new Point(460, yKonumu);
                pnlSecenek.Size = new Size(270, 38);
                this.Controls.Add(pnlSecenek);

                for (int j = 0; j < 5; j++)
                {
                    RadioButton rb = new RadioButton();
                    rb.Text = (j + 1).ToString();
                    rb.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    rb.ForeColor = maviRenk;
                    rb.Location = new Point(j * 52, 5);
                    rb.Size = new Size(45, 28);
                    pnlSecenek.Controls.Add(rb);
                    secenekler[i, j] = rb;
                }
            }

            // Devam Et Butonu
            btnDevamEt = new Button();
            btnDevamEt.Text = "Teste devam etmek\nicin tıklayınız";
            btnDevamEt.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnDevamEt.BackColor = maviRenk;
            btnDevamEt.ForeColor = Color.White;
            btnDevamEt.FlatStyle = FlatStyle.Flat;
            btnDevamEt.FlatAppearance.BorderSize = 0;
            btnDevamEt.Location = new Point(475, 480);
            btnDevamEt.Size = new Size(210, 50);
            btnDevamEt.Click += BtnDevamEt_Click;
            this.Controls.Add(btnDevamEt);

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
            lblLogo.Location = new Point(530, 635);
            lblLogo.AutoSize = true;
            this.Controls.Add(lblLogo);

            lblAltLogo = new Label();
            lblAltLogo.Text = "Ogrenci davranıs ve uyum pusulası";
            lblAltLogo.Font = new Font("Georgia", 9);
            lblAltLogo.ForeColor = maviRenk;
            lblAltLogo.Location = new Point(515, 658);
            lblAltLogo.AutoSize = true;
            this.Controls.Add(lblAltLogo);
        }

        private void BtnDevamEt_Click(object sender, EventArgs e)
        {
            DegerlendirmeSistemi.Test1Puanlari.Clear();

            // Her soru için seçilen puanı bulup List<int> koleksiyonuna ekle[cite: 29]
            for (int i = 0; i < 5; i++)
            {
                bool secildi = false;
                for (int j = 0; j < 5; j++)
                {
                    if (secenekler[i, j].Checked)
                    {
                        DegerlendirmeSistemi.Test1Puanlari.Add(j + 1);
                        secildi = true;
                        break;
                    }
                }

                if (!secildi)
                {
                    MessageBox.Show($"Lütfen {i + 1}. soruyu puanlayınız!", "Eksik Değerlendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                    return;
                }
            }

            Form4_davranısperformansı frmDavranis = new Form4_davranısperformansı();
            frmDavranis.Show();
            this.Hide();
        }

        private void BtnCikisYap_Click(object sender, EventArgs e)
        {
            Form1_Giris giris = new Form1_Giris();
            giris.Show();
            this.Close();
        }
    }
}