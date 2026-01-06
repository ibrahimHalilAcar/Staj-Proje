using MusteriSiparisKaydi.Data;
using MusteriSiparisKaydi.Models;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MusteriSiparisKaydi
{
    public partial class AnaForm : Form
    {
        // Modern Renk Paleti
        private readonly Color PrimaryColor = Color.FromArgb(74, 144, 226);           // Modern Mavi
        private readonly Color PrimaryDark = Color.FromArgb(58, 123, 213);           // Koyu Mavi
        private readonly Color SecondaryColor = Color.FromArgb(108, 117, 125);        // Gri
        private readonly Color SuccessColor = Color.FromArgb(40, 167, 69);            // Modern Yeşil
        private readonly Color SuccessDark = Color.FromArgb(33, 136, 56);             // Koyu Yeşil
        private readonly Color DangerColor = Color.FromArgb(220, 53, 69);            // Modern Kırmızı
        private readonly Color DangerDark = Color.FromArgb(200, 35, 51);             // Koyu Kırmızı
        private readonly Color BackgroundColor = Color.FromArgb(248, 249, 250);       // Çok Açık Gri
        private readonly Color CardColor = Color.White;                                // Beyaz
        private readonly Color TextColor = Color.FromArgb(33, 37, 41);                // Koyu Siyah
        private readonly Color TextSecondary = Color.FromArgb(108, 117, 125);         // Gri Metin
        private readonly Color BorderColor = Color.FromArgb(222, 226, 230);           // Açık Gri Border

        private TextBox txtMusteriAdi = null!;
        private DateTimePicker dtpSiparisTarihi = null!;
        private TextBox txtSiparisTutari = null!;
        private Button btnKaydet = null!;
        private Button btnListele = null!;
        private Button btnTemizle = null!;
        private DataGridView dgvSiparisler = null!;
        private Label lblMusteriAdi = null!;
        private Label lblSiparisTarihi = null!;
        private Label lblSiparisTutari = null!;
        private Label lblToplamTutar = null!;
        private Label lblToplamSiparis = null!;
        private Label lblOrtalamaTutar = null!;
        private GroupBox grpSiparisGiris = null!;
        private GroupBox grpSiparisListesi = null!;
        private GroupBox grpIstatistikler = null!;
        private Panel pnlHeader = null!;
        private Label lblBaslik = null!;

        public AnaForm()
        {
            try
            {
                InitializeComponent();
                DatabaseHelper.InitializeDatabase();
                this.Load += AnaForm_Load;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Form yüklenirken hata oluştu: {ex.Message}\n\n{ex.StackTrace}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        private void AnaForm_Load(object? sender, EventArgs e)
        {
            try
            {
                BtnListele_Click(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Liste yüklenirken hata oluştu: {ex.Message}", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void InitializeComponent()
        {
            // Kontrolleri oluştur
            this.pnlHeader = new Panel();
            this.lblBaslik = new Label();
            this.grpSiparisGiris = new GroupBox();
            this.grpSiparisListesi = new GroupBox();
            this.grpIstatistikler = new GroupBox();
            this.txtMusteriAdi = new TextBox();
            this.dtpSiparisTarihi = new DateTimePicker();
            this.txtSiparisTutari = new TextBox();
            this.btnKaydet = new Button();
            this.btnListele = new Button();
            this.btnTemizle = new Button();
            this.dgvSiparisler = new DataGridView();
            this.lblMusteriAdi = new Label();
            this.lblSiparisTarihi = new Label();
            this.lblSiparisTutari = new Label();
            this.lblToplamTutar = new Label();
            this.lblToplamSiparis = new Label();
            this.lblOrtalamaTutar = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).BeginInit();
            this.SuspendLayout();

            // pnlHeader - Üst Başlık Paneli
            this.pnlHeader.BackColor = PrimaryColor;
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 80;
            this.pnlHeader.Controls.Add(this.lblBaslik);

            // lblBaslik
            this.lblBaslik.AutoSize = false;
            this.lblBaslik.Dock = DockStyle.Fill;
            this.lblBaslik.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblBaslik.ForeColor = Color.White;
            this.lblBaslik.Text = "📦 Müşteri Sipariş Kayıt Sistemi";
            this.lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            this.lblBaslik.Padding = new Padding(0, 20, 0, 0);

            // grpSiparisGiris
            this.grpSiparisGiris.BackColor = CardColor;
            this.grpSiparisGiris.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.grpSiparisGiris.ForeColor = TextColor;
            this.grpSiparisGiris.Location = new Point(20, 100);
            this.grpSiparisGiris.Size = new Size(360, 220);
            this.grpSiparisGiris.Text = "Yeni Sipariş Girişi";
            this.grpSiparisGiris.Padding = new Padding(15);

            // lblMusteriAdi
            this.lblMusteriAdi.AutoSize = true;
            this.lblMusteriAdi.Font = new Font("Segoe UI", 9F);
            this.lblMusteriAdi.ForeColor = TextColor;
            this.lblMusteriAdi.Location = new Point(20, 35);
            this.lblMusteriAdi.Text = "Müşteri Adı:";
            this.grpSiparisGiris.Controls.Add(this.lblMusteriAdi);

            // txtMusteriAdi
            this.txtMusteriAdi.Font = new Font("Segoe UI", 9F);
            this.txtMusteriAdi.Location = new Point(20, 55);
            this.txtMusteriAdi.Size = new Size(320, 23);
            this.txtMusteriAdi.BorderStyle = BorderStyle.FixedSingle;
            this.txtMusteriAdi.TabIndex = 0;
            this.grpSiparisGiris.Controls.Add(this.txtMusteriAdi);

            // lblSiparisTarihi
            this.lblSiparisTarihi.AutoSize = true;
            this.lblSiparisTarihi.Font = new Font("Segoe UI", 9F);
            this.lblSiparisTarihi.ForeColor = TextColor;
            this.lblSiparisTarihi.Location = new Point(20, 90);
            this.lblSiparisTarihi.Text = "Sipariş Tarihi:";
            this.grpSiparisGiris.Controls.Add(this.lblSiparisTarihi);

            // dtpSiparisTarihi
            this.dtpSiparisTarihi.Font = new Font("Segoe UI", 9F);
            this.dtpSiparisTarihi.Location = new Point(20, 110);
            this.dtpSiparisTarihi.Size = new Size(320, 23);
            this.dtpSiparisTarihi.Format = DateTimePickerFormat.Short;
            this.dtpSiparisTarihi.TabIndex = 1;
            this.grpSiparisGiris.Controls.Add(this.dtpSiparisTarihi);

            // lblSiparisTutari
            this.lblSiparisTutari.AutoSize = true;
            this.lblSiparisTutari.Font = new Font("Segoe UI", 9F);
            this.lblSiparisTutari.ForeColor = TextColor;
            this.lblSiparisTutari.Location = new Point(20, 145);
            this.lblSiparisTutari.Text = "Sipariş Tutarı (₺):";
            this.grpSiparisGiris.Controls.Add(this.lblSiparisTutari);

            // txtSiparisTutari
            this.txtSiparisTutari.Font = new Font("Segoe UI", 9F);
            this.txtSiparisTutari.Location = new Point(20, 165);
            this.txtSiparisTutari.Size = new Size(320, 23);
            this.txtSiparisTutari.BorderStyle = BorderStyle.FixedSingle;
            this.txtSiparisTutari.TabIndex = 2;
            this.grpSiparisGiris.Controls.Add(this.txtSiparisTutari);

            // btnKaydet
            this.btnKaydet.BackColor = SuccessColor;
            this.btnKaydet.FlatStyle = FlatStyle.Flat;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnKaydet.ForeColor = Color.White;
            this.btnKaydet.Location = new Point(20, 200);
            this.btnKaydet.Size = new Size(100, 35);
            this.btnKaydet.TabIndex = 3;
            this.btnKaydet.Text = "💾 Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += BtnKaydet_Click;
            this.btnKaydet.Cursor = Cursors.Hand;
            this.grpSiparisGiris.Controls.Add(this.btnKaydet);

            // btnTemizle
            this.btnTemizle.BackColor = DangerColor;
            this.btnTemizle.FlatStyle = FlatStyle.Flat;
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnTemizle.ForeColor = Color.White;
            this.btnTemizle.Location = new Point(130, 200);
            this.btnTemizle.Size = new Size(100, 35);
            this.btnTemizle.TabIndex = 4;
            this.btnTemizle.Text = "🗑️ Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += BtnTemizle_Click;
            this.btnTemizle.Cursor = Cursors.Hand;
            this.grpSiparisGiris.Controls.Add(this.btnTemizle);

            // btnListele
            this.btnListele.BackColor = SecondaryColor;
            this.btnListele.FlatStyle = FlatStyle.Flat;
            this.btnListele.FlatAppearance.BorderSize = 0;
            this.btnListele.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnListele.ForeColor = Color.White;
            this.btnListele.Location = new Point(240, 200);
            this.btnListele.Size = new Size(100, 35);
            this.btnListele.TabIndex = 5;
            this.btnListele.Text = "📋 Listele";
            this.btnListele.UseVisualStyleBackColor = false;
            this.btnListele.Click += BtnListele_Click;
            this.btnListele.Cursor = Cursors.Hand;
            this.grpSiparisGiris.Controls.Add(this.btnListele);

            // grpIstatistikler
            this.grpIstatistikler.BackColor = CardColor;
            this.grpIstatistikler.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.grpIstatistikler.ForeColor = TextColor;
            this.grpIstatistikler.Location = new Point(400, 100);
            this.grpIstatistikler.Size = new Size(360, 220);
            this.grpIstatistikler.Text = "📊 İstatistikler";
            this.grpIstatistikler.Padding = new Padding(15);

            // lblToplamSiparis
            this.lblToplamSiparis.AutoSize = false;
            this.lblToplamSiparis.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblToplamSiparis.ForeColor = PrimaryColor;
            this.lblToplamSiparis.Location = new Point(20, 35);
            this.lblToplamSiparis.Size = new Size(320, 40);
            this.lblToplamSiparis.Text = "📦 Toplam Sipariş: 0";
            this.lblToplamSiparis.TextAlign = ContentAlignment.MiddleLeft;
            this.grpIstatistikler.Controls.Add(this.lblToplamSiparis);

            // lblToplamTutar
            this.lblToplamTutar.AutoSize = false;
            this.lblToplamTutar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblToplamTutar.ForeColor = SuccessColor;
            this.lblToplamTutar.Location = new Point(20, 85);
            this.lblToplamTutar.Size = new Size(320, 40);
            this.lblToplamTutar.Text = "💰 Toplam Tutar: 0,00 ₺";
            this.lblToplamTutar.TextAlign = ContentAlignment.MiddleLeft;
            this.grpIstatistikler.Controls.Add(this.lblToplamTutar);

            // lblOrtalamaTutar
            this.lblOrtalamaTutar.AutoSize = false;
            this.lblOrtalamaTutar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblOrtalamaTutar.ForeColor = SecondaryColor;
            this.lblOrtalamaTutar.Location = new Point(20, 135);
            this.lblOrtalamaTutar.Size = new Size(320, 40);
            this.lblOrtalamaTutar.Text = "📈 Ortalama Tutar: 0,00 ₺";
            this.lblOrtalamaTutar.TextAlign = ContentAlignment.MiddleLeft;
            this.grpIstatistikler.Controls.Add(this.lblOrtalamaTutar);

            // grpSiparisListesi
            this.grpSiparisListesi.BackColor = CardColor;
            this.grpSiparisListesi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.grpSiparisListesi.ForeColor = TextColor;
            this.grpSiparisListesi.Location = new Point(20, 340);
            this.grpSiparisListesi.Size = new Size(740, 380);
            this.grpSiparisListesi.Text = "📋 Sipariş Listesi";
            this.grpSiparisListesi.Padding = new Padding(15);

            // dgvSiparisler
            this.dgvSiparisler.AllowUserToAddRows = false;
            this.dgvSiparisler.AllowUserToDeleteRows = false;
            this.dgvSiparisler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSiparisler.BackgroundColor = BackgroundColor;
            this.dgvSiparisler.BorderStyle = BorderStyle.None;
            this.dgvSiparisler.ColumnHeadersHeight = 35;
            this.dgvSiparisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSiparisler.EnableHeadersVisualStyles = false;
            this.dgvSiparisler.Font = new Font("Segoe UI", 9F);
            this.dgvSiparisler.GridColor = Color.FromArgb(230, 230, 230);
            this.dgvSiparisler.Location = new Point(20, 35);
            this.dgvSiparisler.MultiSelect = false;
            this.dgvSiparisler.Name = "dgvSiparisler";
            this.dgvSiparisler.ReadOnly = true;
            this.dgvSiparisler.RowHeadersVisible = false;
            this.dgvSiparisler.RowTemplate.Height = 30;
            this.dgvSiparisler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSiparisler.Size = new Size(700, 320);
            this.dgvSiparisler.TabIndex = 0;
            this.dgvSiparisler.DefaultCellStyle.BackColor = Color.White;
            this.dgvSiparisler.DefaultCellStyle.ForeColor = TextColor;
            this.dgvSiparisler.DefaultCellStyle.SelectionBackColor = PrimaryColor;
            this.dgvSiparisler.DefaultCellStyle.SelectionForeColor = Color.White;
            this.dgvSiparisler.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            this.dgvSiparisler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvSiparisler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvSiparisler.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgvSiparisler.AlternatingRowsDefaultCellStyle.BackColor = BackgroundColor;
            this.grpSiparisListesi.Controls.Add(this.dgvSiparisler);

            // AnaForm
            this.BackColor = BackgroundColor;
            this.Size = new Size(820, 780);
            this.Controls.Add(this.grpIstatistikler);
            this.Controls.Add(this.grpSiparisListesi);
            this.Controls.Add(this.grpSiparisGiris);
            this.Controls.Add(this.pnlHeader);
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new Size(820, 780);
            this.Name = "AnaForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Müşteri Sipariş Kayıt Sistemi";
            this.WindowState = FormWindowState.Normal;
            this.Visible = true;
            this.ShowInTaskbar = true;
            this.TopMost = false;
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparisler)).EndInit();
            this.ResumeLayout(false);
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteriAdi.Text))
            {
                MessageBox.Show("Lütfen müşteri adını giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtSiparisTutari.Text, out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir sipariş tutarı giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var siparis = new Siparis
            {
                MusteriAdi = txtMusteriAdi.Text.Trim(),
                SiparisTarihi = dtpSiparisTarihi.Value,
                SiparisTutari = tutar
            };

            try
            {
                DatabaseHelper.SiparisEkle(siparis);
                MessageBox.Show("Sipariş başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Formu temizle
                BtnTemizle_Click(null, EventArgs.Empty);
                
                // Listeyi otomatik güncelle
                BtnListele_Click(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnListele_Click(object? sender, EventArgs e)
        {
            try
            {
                var siparisler = DatabaseHelper.TumSiparisleriGetir();
                
                dgvSiparisler.DataSource = siparisler.Select(s => new
                {
                    s.Id,
                    Müşteri_Adı = s.MusteriAdi,
                    Sipariş_Tarihi = s.SiparisTarihi.ToShortDateString(),
                    Sipariş_Tutarı = s.SiparisTutari.ToString("C")
                }).ToList();

                // İstatistikleri güncelle
                GuncelleIstatistikler(siparisler);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            txtMusteriAdi.Clear();
            txtSiparisTutari.Clear();
            dtpSiparisTarihi.Value = DateTime.Now;
            txtMusteriAdi.Focus();
        }

        private void GuncelleIstatistikler(List<Siparis> siparisler)
        {
            int toplamSiparis = siparisler.Count;
            decimal toplamTutar = siparisler.Sum(s => s.SiparisTutari);
            decimal ortalamaTutar = toplamSiparis > 0 ? toplamTutar / toplamSiparis : 0;

            lblToplamSiparis.Text = $"📦 Toplam Sipariş: {toplamSiparis}";
            lblToplamTutar.Text = $"💰 Toplam Tutar: {toplamTutar:C}";
            lblOrtalamaTutar.Text = $"📈 Ortalama Tutar: {ortalamaTutar:C}";
        }
    }
}


