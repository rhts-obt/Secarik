namespace AppPerpustakaan
{
    partial class UC_About
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            pnlHeaderLeft = new Panel();
            lblHeader = new Label();
            lblSub = new Label();
            pnlHeaderRight = new Panel();
            btnKembaliSetting = new RoundedButton();
            pnlKartuUtama = new RoundedPanel();
            lblNamaApp = new Label();
            lblDeskripsi = new Label();
            tblFitur = new TableLayoutPanel();
            pnlFitur1 = new RoundedPanel();
            lblF1Isi = new Label();
            lblF1Judul = new Label();
            pnlFitur2 = new RoundedPanel();
            lblF2Isi = new Label();
            lblF2Judul = new Label();
            pnlFitur3 = new RoundedPanel();
            lblF3Isi = new Label();
            lblF3Judul = new Label();
            pnlFitur4 = new RoundedPanel();
            lblF4Isi = new Label();
            lblF4Judul = new Label();
            pnlHeader.SuspendLayout();
            pnlHeaderLeft.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            pnlKartuUtama.SuspendLayout();
            tblFitur.SuspendLayout();
            pnlFitur1.SuspendLayout();
            pnlFitur2.SuspendLayout();
            pnlFitur3.SuspendLayout();
            pnlFitur4.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(pnlHeaderLeft);
            pnlHeader.Controls.Add(pnlHeaderRight);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(36, 18);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(0, 0, 0, 12);
            pnlHeader.Size = new Size(1208, 76);
            pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderLeft
            // 
            pnlHeaderLeft.Controls.Add(lblSub);
            pnlHeaderLeft.Controls.Add(lblHeader);
            pnlHeaderLeft.Dock = DockStyle.Fill;
            pnlHeaderLeft.Size = new Size(1038, 64);
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Font = new Font("Georgia", 22.5F);
            lblHeader.ForeColor = Color.FromArgb(37, 44, 38);
            lblHeader.Size = new Size(1038, 40);
            lblHeader.Text = "Tentang Secarik";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSub
            // 
            lblSub.Dock = DockStyle.Top;
            lblSub.Font = new Font("Segoe UI", 9.75F);
            lblSub.ForeColor = Color.FromArgb(104, 116, 106);
            lblSub.Size = new Size(1038, 24);
            lblSub.Text = "Informasi versi v1.4 dan panduan singkat empat pilar fitur utama.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.Controls.Add(btnKembaliSetting);
            pnlHeaderRight.Dock = DockStyle.Right;
            pnlHeaderRight.Padding = new Padding(0, 8, 0, 0);
            pnlHeaderRight.Size = new Size(170, 64);
            // 
            // btnKembaliSetting
            // 
            btnKembaliSetting.Dock = DockStyle.Top;
            btnKembaliSetting.Icon = IconKind.ArrowLeft;
            btnKembaliSetting.Name = "btnKembaliSetting";
            btnKembaliSetting.Radius = 10;
            btnKembaliSetting.Size = new Size(170, 42);
            btnKembaliSetting.Text = "Pengaturan";
            btnKembaliSetting.Variant = ButtonVariant.Secondary;
            btnKembaliSetting.Click += btnKembaliSetting_Click;
            // 
            // pnlKartuUtama
            // 
            pnlKartuUtama.Controls.Add(lblDeskripsi);
            pnlKartuUtama.Controls.Add(lblNamaApp);
            pnlKartuUtama.Dock = DockStyle.Top;
            pnlKartuUtama.FillColor = Color.FromArgb(255, 254, 250);
            pnlKartuUtama.Location = new Point(36, 94);
            pnlKartuUtama.Name = "pnlKartuUtama";
            pnlKartuUtama.Padding = new Padding(26, 20, 26, 20);
            pnlKartuUtama.Radius = 16;
            pnlKartuUtama.Size = new Size(1208, 148);
            pnlKartuUtama.TabIndex = 1;
            // 
            // lblNamaApp
            // 
            lblNamaApp.Dock = DockStyle.Top;
            lblNamaApp.Font = new Font("Georgia", 17F);
            lblNamaApp.ForeColor = Color.FromArgb(33, 78, 60);
            lblNamaApp.Size = new Size(1156, 36);
            lblNamaApp.Text = "Secarik — Kumpulan Ilmu & Catatan Riset (v1.4)";
            lblNamaApp.TextAlign = ContentAlignment.MiddleLeft;
            lblNamaApp.UseMnemonic = false;
            // 
            // lblDeskripsi
            // 
            lblDeskripsi.Dock = DockStyle.Fill;
            lblDeskripsi.Font = new Font("Segoe UI", 10F);
            lblDeskripsi.ForeColor = Color.FromArgb(37, 44, 38);
            lblDeskripsi.Padding = new Padding(0, 6, 0, 0);
            lblDeskripsi.Text = "Secarik dirancang untuk membantu pengelolaan koleksi e-book PDF lokal, pencatatan ide dan korelasi pemikiran antar-catatan ([[Judul Catatan]]), pelacakan target membaca tahunan, serta pemetaan hubungan pengetahuan (Knowledge Graph) menggunakan basis data lokal SQLite tanpa koneksi internet.";
            lblDeskripsi.UseMnemonic = false;
            // 
            // tblFitur
            // 
            tblFitur.ColumnCount = 2;
            tblFitur.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFitur.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblFitur.Controls.Add(pnlFitur1, 0, 0);
            tblFitur.Controls.Add(pnlFitur2, 1, 0);
            tblFitur.Controls.Add(pnlFitur3, 0, 1);
            tblFitur.Controls.Add(pnlFitur4, 1, 1);
            tblFitur.Dock = DockStyle.Fill;
            tblFitur.Location = new Point(36, 242);
            tblFitur.Name = "tblFitur";
            tblFitur.Padding = new Padding(0, 16, 0, 0);
            tblFitur.RowCount = 2;
            tblFitur.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblFitur.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblFitur.Size = new Size(1208, 422);
            tblFitur.TabIndex = 2;
            // 
            // pnlFitur1
            // 
            pnlFitur1.Controls.Add(lblF1Isi);
            pnlFitur1.Controls.Add(lblF1Judul);
            pnlFitur1.Dock = DockStyle.Fill;
            pnlFitur1.FillColor = Color.FromArgb(255, 254, 250);
            pnlFitur1.Margin = new Padding(0, 0, 8, 8);
            pnlFitur1.Name = "pnlFitur1";
            pnlFitur1.Padding = new Padding(24, 18, 24, 18);
            pnlFitur1.Radius = 16;
            // 
            // lblF1Judul
            // 
            lblF1Judul.Dock = DockStyle.Top;
            lblF1Judul.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblF1Judul.ForeColor = Color.FromArgb(33, 78, 60);
            lblF1Judul.Height = 32;
            lblF1Judul.Text = "1. Koleksi Grid, Daftar & Pembaca PDF";
            lblF1Judul.UseMnemonic = false;
            // 
            // lblF1Isi
            // 
            lblF1Isi.Dock = DockStyle.Fill;
            lblF1Isi.Font = new Font("Segoe UI", 9.75F);
            lblF1Isi.ForeColor = Color.FromArgb(104, 116, 106);
            lblF1Isi.Text = "Unggah PDF dengan tarik-lepas (drag & drop), jelajahi koleksi dalam tampilan Grid kartu maupun Daftar tabel, klik kartu untuk melihat Detail buku utuh, atau baca PDF langsung berdampingan dengan jendela utama.";
            lblF1Isi.UseMnemonic = false;
            // 
            // pnlFitur2
            // 
            pnlFitur2.Controls.Add(lblF2Isi);
            pnlFitur2.Controls.Add(lblF2Judul);
            pnlFitur2.Dock = DockStyle.Fill;
            pnlFitur2.FillColor = Color.FromArgb(255, 254, 250);
            pnlFitur2.Margin = new Padding(8, 0, 0, 8);
            pnlFitur2.Name = "pnlFitur2";
            pnlFitur2.Padding = new Padding(24, 18, 24, 18);
            pnlFitur2.Radius = 16;
            // 
            // lblF2Judul
            // 
            lblF2Judul.Dock = DockStyle.Top;
            lblF2Judul.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblF2Judul.ForeColor = Color.FromArgb(33, 78, 60);
            lblF2Judul.Height = 32;
            lblF2Judul.Text = "2. Catatan Membaca & Korelasi Ide";
            lblF2Judul.UseMnemonic = false;
            // 
            // lblF2Isi
            // 
            lblF2Isi.Dock = DockStyle.Fill;
            lblF2Isi.Font = new Font("Segoe UI", 9.75F);
            lblF2Isi.ForeColor = Color.FromArgb(104, 116, 106);
            lblF2Isi.Text = "Setiap catatan terikat ke buku sumbernya dan mendukung tautan antar-catatan [[Judul Catatan]] beserta pelacakan rujukan balik (Backlinks) dua arah.";
            lblF2Isi.UseMnemonic = false;
            // 
            // pnlFitur3
            // 
            pnlFitur3.Controls.Add(lblF3Isi);
            pnlFitur3.Controls.Add(lblF3Judul);
            pnlFitur3.Dock = DockStyle.Fill;
            pnlFitur3.FillColor = Color.FromArgb(255, 254, 250);
            pnlFitur3.Margin = new Padding(0, 8, 8, 0);
            pnlFitur3.Name = "pnlFitur3";
            pnlFitur3.Padding = new Padding(24, 18, 24, 18);
            pnlFitur3.Radius = 16;
            // 
            // lblF3Judul
            // 
            lblF3Judul.Dock = DockStyle.Top;
            lblF3Judul.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblF3Judul.ForeColor = Color.FromArgb(33, 78, 60);
            lblF3Judul.Height = 32;
            lblF3Judul.Text = "3. Target Membaca Tahunan Otomatis";
            lblF3Judul.UseMnemonic = false;
            // 
            // lblF3Isi
            // 
            lblF3Isi.Dock = DockStyle.Fill;
            lblF3Isi.Font = new Font("Segoe UI", 9.75F);
            lblF3Isi.ForeColor = Color.FromArgb(104, 116, 106);
            lblF3Isi.Text = "Tetapkan target 1–1000 buku per tahun. Saat status buku diubah menjadi \"Selesai\", indikator cincin pada halaman Target dan Beranda otomatis diperbarui beserta saran laju baca per bulan.";
            lblF3Isi.UseMnemonic = false;
            // 
            // pnlFitur4
            // 
            pnlFitur4.Controls.Add(lblF4Isi);
            pnlFitur4.Controls.Add(lblF4Judul);
            pnlFitur4.Dock = DockStyle.Fill;
            pnlFitur4.FillColor = Color.FromArgb(255, 254, 250);
            pnlFitur4.Margin = new Padding(8, 8, 0, 0);
            pnlFitur4.Name = "pnlFitur4";
            pnlFitur4.Padding = new Padding(24, 18, 24, 18);
            pnlFitur4.Radius = 16;
            // 
            // lblF4Judul
            // 
            lblF4Judul.Dock = DockStyle.Top;
            lblF4Judul.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblF4Judul.ForeColor = Color.FromArgb(33, 78, 60);
            lblF4Judul.Height = 32;
            lblF4Judul.Text = "4. Statistik & Knowledge Graph Offline";
            lblF4Judul.UseMnemonic = false;
            // 
            // lblF4Isi
            // 
            lblF4Isi.Dock = DockStyle.Fill;
            lblF4Isi.Font = new Font("Segoe UI", 9.75F);
            lblF4Isi.ForeColor = Color.FromArgb(104, 116, 106);
            lblF4Isi.Text = "Visualisasi distribusi status, kategori, aktivitas 12 bulan, serta peta jaringan interaktif antara buku, penulis, kategori, dan catatan yang dapat diperbesar di dalam aplikasi.";
            lblF4Isi.UseMnemonic = false;
            // 
            // UC_About
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            Controls.Add(tblFitur);
            Controls.Add(pnlKartuUtama);
            Controls.Add(pnlHeader);
            Name = "UC_About";
            Padding = new Padding(36, 18, 36, 18);
            Size = new Size(1280, 682);
            pnlHeader.ResumeLayout(false);
            pnlHeaderLeft.ResumeLayout(false);
            pnlHeaderRight.ResumeLayout(false);
            pnlKartuUtama.ResumeLayout(false);
            tblFitur.ResumeLayout(false);
            pnlFitur1.ResumeLayout(false);
            pnlFitur2.ResumeLayout(false);
            pnlFitur3.ResumeLayout(false);
            pnlFitur4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlHeaderLeft;
        private Label lblHeader;
        private Label lblSub;
        private Panel pnlHeaderRight;
        private RoundedButton btnKembaliSetting;
        private RoundedPanel pnlKartuUtama;
        private Label lblNamaApp;
        private Label lblDeskripsi;
        private TableLayoutPanel tblFitur;
        private RoundedPanel pnlFitur1;
        private Label lblF1Judul;
        private Label lblF1Isi;
        private RoundedPanel pnlFitur2;
        private Label lblF2Judul;
        private Label lblF2Isi;
        private RoundedPanel pnlFitur3;
        private Label lblF3Judul;
        private Label lblF3Isi;
        private RoundedPanel pnlFitur4;
        private Label lblF4Judul;
        private Label lblF4Isi;
    }
}
