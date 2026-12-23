using System;
using System.Drawing;
using System.Windows.Forms;
using sosyal_pusula_sınıflar;

namespace sosyal_pusula_projesi
{
    public partial class Form4_davranısperformansı : Form
    {
        private Label lblAnaBaslik;
        private Label lblCokZayif;
        private Label lblCokIyi;
        private Button btnTestiBitir;
        private Button btnCikisYap;
        private Label lblLogo;
        private Label lblAltLogo;

        // 5 soru için her birinde 5 seçenekli RadioButton dizisi
        private RadioButton[,] secenekler = new RadioButton[5, 5];

        public Form4_davranısperformansı()
        {
            InitializeComponent();
            ArayuzuKodlaOlustur();
        }

        private void ArayuzuKodlaOlustur()
        {
            // Form Ayarları
            this.Text = "DEĞERLENDİRME TESTİ PANELİ 2";
            this.Size = new Size(780, 750);
            this.BackColor = Color.FromArgb(224, 224, 224);
            this.StartPosition = FormStartPosition.CenterScreen;

            Color maviRenk = Color.FromArgb(51, 102, 153);

            // Ana Başlık
            lblAnaBaslik = new Label();
            lblAnaBaslik.Text = "Davranışsal ve Uyum Değerlendirmesi";
            lblAnaBaslik.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            lblAnaBaslik.ForeColor = maviRenk;
            lblAnaBaslik.Location = new Point(155, 85);
            lblAnaBaslik.AutoSize = true;
            this.Controls.Add(lblAnaBaslik);

            // Ölçek Etiketleri
            lblCokZayif = new Label();
            lblCokZayif.Text = "çok zayıf";
            lblCokZayif.Font = new Font("Segoe UI", 9);
            lblCokZayif.ForeColor = maviRenk;
            lblCokZayif.Location = new Point(455, 135);
            lblCokZayif.AutoSize = true;
            this.Controls.Add(lblCokZayif);

            lblCokIyi = new Label();
            lblCokIyi.Text = "çok iyi";
            lblCokIyi.Font = new Font("Segoe UI", 9);
            lblCokIyi.ForeColor = maviRenk;
            lblCokIyi.Location = new Point(675, 135);
            lblCokIyi.AutoSize = true;
            this.Controls.Add(lblCokIyi);

            // Figma'daki 5 Davranış ve Uyum Sorusu
            string[] sorular = {
                "Grup etkinliginde aktif rol alıyor mu?",
                "Arkadaslarıyla uyum durumu nasıl?",
                "Ruhen genel olarak nasıl hissediyor?",
                "Duygularını dısarıya ne kadar yansıtıyor?",
                "Sorunları çözmeye nasıl yaklasıyor?"
            };

            // Soruları ve 1-5 Puan Seçeneklerini Döngüyle Yerleştirme
            for (int i = 0; i < sorular.Length; i++)
            {
                int yKonumu = 165 + (i * 55);

                Label lblSoru = new Label();
                lblSoru.Text = sorular[i];
                lblSoru.Font = new Font("Segoe UI", 13);
                lblSoru.ForeColor = maviRenk;
                lblSoru.Location = new Point(45, yKonumu + 5);
                lblSoru.AutoSize = true;
                this.Controls.Add(lblSoru);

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

            // Testi Bitiriniz Butonu
            btnTestiBitir = new Button();
            btnTestiBitir.Text = "Testi bitiriniz";
            btnTestiBitir.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnTestiBitir.BackColor = maviRenk;
            btnTestiBitir.ForeColor = Color.White;
            btnTestiBitir.FlatStyle = FlatStyle.Flat;
            btnTestiBitir.FlatAppearance.BorderSize = 0;
            btnTestiBitir.Location = new Point(475, 480);
            btnTestiBitir.Size = new Size(205, 45);
            btnTestiBitir.Click += BtnTestiBitir_Click;
            this.Controls.Add(btnTestiBitir);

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

        private void BtnTestiBitir_Click(object sender, EventArgs e)
        {
            DegerlendirmeSistemi.Test2Puanlari.Clear();

            for (int i = 0; i < 5; i++)
            {
                bool secildi = false;
                for (int j = 0; j < 5; j++)
                {
                    if (secenekler[i, j].Checked)
                    {
                        DegerlendirmeSistemi.Test2Puanlari.Add(j + 1);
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

            double ortalama = DegerlendirmeSistemi.OrtalamaHesapla();
            MessageBox.Show($"Tüm değerlendirmeler başarıyla tamamlandı!\nGenel Öğrenci Puan Ortalaması: {ortalama:F2} / 5.00\n\nGiriş ekranına yönlendiriliyorsunuz.", "Değerlendirme Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form1_Giris giris = new Form1_Giris();
            giris.Show();
            this.Close();
        }

        private void BtnCikisYap_Click(object sender, EventArgs e)
        {
            Form1_Giris giris = new Form1_Giris();
            giris.Show();
            this.Close();
        }
    }
}