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
            lblHeader = new Label();
            lblSub = new Label();
            pnlHeader = new Panel();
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
            pnlKartuUtama.SuspendLayout();
            tblFitur.SuspendLayout();
            pnlFitur1.SuspendLayout();
            pnlFitur2.SuspendLayout();
            pnlFitur3.SuspendLayout();
            pnlFitur4.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(35, 32, 29);
            lblHeader.Location = new Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(890, 48);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Tentang Aplikasi";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSub
            // 
            lblSub.Dock = DockStyle.Top;
            lblSub.Font = new Font("Segoe UI", 9.75F);
            lblSub.ForeColor = Color.FromArgb(110, 103, 95);
            lblSub.Location = new Point(0, 48);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(890, 26);
            lblSub.TabIndex = 1;
            lblSub.Text = "Informasi mengenai Secarik dan panduan singkat fitur.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(28, 24);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(890, 80);
            pnlHeader.TabIndex = 0;
            // 
            // pnlKartuUtama
            // 
            pnlKartuUtama.Controls.Add(lblDeskripsi);
            pnlKartuUtama.Controls.Add(lblNamaApp);
            pnlKartuUtama.Dock = DockStyle.Top;
            pnlKartuUtama.Location = new Point(28, 104);
            pnlKartuUtama.Name = "pnlKartuUtama";
            pnlKartuUtama.Padding = new Padding(26, 20, 26, 20);
            pnlKartuUtama.Size = new Size(890, 165);
            pnlKartuUtama.TabIndex = 1;
            // 
            // lblNamaApp
            // 
            lblNamaApp.Dock = DockStyle.Top;
            lblNamaApp.Font = new Font("Georgia", 16F, FontStyle.Bold);
            lblNamaApp.ForeColor = Color.FromArgb(30, 77, 59);
            lblNamaApp.Location = new Point(26, 20);
            lblNamaApp.Name = "lblNamaApp";
            lblNamaApp.Size = new Size(838, 38);
            lblNamaApp.TabIndex = 0;
            lblNamaApp.Text = "Secarik — Kumpulan Ilmu & Catatan Riset (v1.4)";
            lblNamaApp.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDeskripsi
            // 
            lblDeskripsi.Dock = DockStyle.Fill;
            lblDeskripsi.Font = new Font("Segoe UI", 10F);
            lblDeskripsi.ForeColor = Color.FromArgb(35, 32, 29);
            lblDeskripsi.Location = new Point(26, 58);
            lblDeskripsi.Name = "lblDeskripsi";
            lblDeskripsi.Padding = new Padding(0, 6, 0, 0);
            lblDeskripsi.Size = new Size(838, 87);
            lblDeskripsi.TabIndex = 1;
            lblDeskripsi.Text = "Secarik dirancang untuk membantu pengelolaan koleksi e-book PDF, pencatatan ide dan kutipan penting, pelacakan target membaca tahunan, serta pemetaan hubungan pengetahuan (Knowledge Graph) menggunakan basis data lokal SQLite.";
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
            tblFitur.Dock = DockStyle.Top;
            tblFitur.Location = new Point(28, 269);
            tblFitur.Name = "tblFitur";
            tblFitur.Padding = new Padding(0, 18, 0, 0);
            tblFitur.RowCount = 2;
            tblFitur.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblFitur.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblFitur.Size = new Size(890, 290);
            tblFitur.TabIndex = 2;
            // 
            // pnlFitur1
            // 
            pnlFitur1.Controls.Add(lblF1Isi);
            pnlFitur1.Controls.Add(lblF1Judul);
            pnlFitur1.Dock = DockStyle.Fill;
            pnlFitur1.Margin = new Padding(0, 0, 9, 9);
            pnlFitur1.Name = "pnlFitur1";
            pnlFitur1.Padding = new Padding(20, 14, 20, 14);
            pnlFitur1.TabIndex = 0;
            // 
            // lblF1Judul
            // 
            lblF1Judul.Dock = DockStyle.Top;
            lblF1Judul.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblF1Judul.ForeColor = Color.FromArgb(30, 77, 59);
            lblF1Judul.Height = 30;
            lblF1Judul.Name = "lblF1Judul";
            lblF1Judul.Text = "1. Koleksi & Pembaca PDF";
            // 
            // lblF1Isi
            // 
            lblF1Isi.Dock = DockStyle.Fill;
            lblF1Isi.Font = new Font("Segoe UI", 9.5F);
            lblF1Isi.ForeColor = Color.FromArgb(110, 103, 95);
            lblF1Isi.Name = "lblF1Isi";
            lblF1Isi.Text = "Unggah buku PDF dengan tarik-lepas (drag & drop), lengkapi metadata katalog, dan klik dua kali baris buku untuk membaca langsung.";
            // 
            // pnlFitur2
            // 
            pnlFitur2.Controls.Add(lblF2Isi);
            pnlFitur2.Controls.Add(lblF2Judul);
            pnlFitur2.Dock = DockStyle.Fill;
            pnlFitur2.Margin = new Padding(9, 0, 0, 9);
            pnlFitur2.Name = "pnlFitur2";
            pnlFitur2.Padding = new Padding(20, 14, 20, 14);
            pnlFitur2.TabIndex = 1;
            // 
            // lblF2Judul
            // 
            lblF2Judul.Dock = DockStyle.Top;
            lblF2Judul.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblF2Judul.ForeColor = Color.FromArgb(30, 77, 59);
            lblF2Judul.Height = 30;
            lblF2Judul.Name = "lblF2Judul";
            lblF2Judul.Text = "2. Catatan Membaca Terintegrasi";
            // 
            // lblF2Isi
            // 
            lblF2Isi.Dock = DockStyle.Fill;
            lblF2Isi.Font = new Font("Segoe UI", 9.5F);
            lblF2Isi.ForeColor = Color.FromArgb(110, 103, 95);
            lblF2Isi.Name = "lblF2Isi";
            lblF2Isi.Text = "Setiap catatan terhubung langsung ke buku sumbernya di database sehingga mudah ditelusuri kembali saat menulis atau riset.";
            // 
            // pnlFitur3
            // 
            pnlFitur3.Controls.Add(lblF3Isi);
            pnlFitur3.Controls.Add(lblF3Judul);
            pnlFitur3.Dock = DockStyle.Fill;
            pnlFitur3.Margin = new Padding(0, 9, 9, 0);
            pnlFitur3.Name = "pnlFitur3";
            pnlFitur3.Padding = new Padding(20, 14, 20, 14);
            pnlFitur3.TabIndex = 2;
            // 
            // lblF3Judul
            // 
            lblF3Judul.Dock = DockStyle.Top;
            lblF3Judul.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblF3Judul.ForeColor = Color.FromArgb(30, 77, 59);
            lblF3Judul.Height = 30;
            lblF3Judul.Name = "lblF3Judul";
            lblF3Judul.Text = "3. Target Membaca Otomatis";
            // 
            // lblF3Isi
            // 
            lblF3Isi.Dock = DockStyle.Fill;
            lblF3Isi.Font = new Font("Segoe UI", 9.5F);
            lblF3Isi.ForeColor = Color.FromArgb(110, 103, 95);
            lblF3Isi.Name = "lblF3Isi";
            lblF3Isi.Text = "Tetapkan target jumlah buku tahunan. Saat status buku diubah menjadi \"Selesai\", progres pada halaman Target dan Sidebar otomatis bertambah.";
            // 
            // pnlFitur4
            // 
            pnlFitur4.Controls.Add(lblF4Isi);
            pnlFitur4.Controls.Add(lblF4Judul);
            pnlFitur4.Dock = DockStyle.Fill;
            pnlFitur4.Margin = new Padding(9, 9, 0, 0);
            pnlFitur4.Name = "pnlFitur4";
            pnlFitur4.Padding = new Padding(20, 14, 20, 14);
            pnlFitur4.TabIndex = 3;
            // 
            // lblF4Judul
            // 
            lblF4Judul.Dock = DockStyle.Top;
            lblF4Judul.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblF4Judul.ForeColor = Color.FromArgb(30, 77, 59);
            lblF4Judul.Height = 30;
            lblF4Judul.Name = "lblF4Judul";
            lblF4Judul.Text = "4. Statistik & Knowledge Graph";
            // 
            // lblF4Isi
            // 
            lblF4Isi.Dock = DockStyle.Fill;
            lblF4Isi.Font = new Font("Segoe UI", 9.5F);
            lblF4Isi.ForeColor = Color.FromArgb(110, 103, 95);
            lblF4Isi.Name = "lblF4Isi";
            lblF4Isi.Text = "Visualisasi grafik distribusi bacaan serta peta jaringan interaktif antara buku, penulis, kategori, dan catatan riset.";
            // 
            // UC_About
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(251, 249, 245);
            Controls.Add(tblFitur);
            Controls.Add(pnlKartuUtama);
            Controls.Add(pnlHeader);
            Name = "UC_About";
            Padding = new Padding(28, 24, 28, 24);
            Size = new Size(946, 680);
            pnlHeader.ResumeLayout(false);
            pnlKartuUtama.ResumeLayout(false);
            tblFitur.ResumeLayout(false);
            pnlFitur1.ResumeLayout(false);
            pnlFitur2.ResumeLayout(false);
            pnlFitur3.ResumeLayout(false);
            pnlFitur4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private Label lblSub;
        private Panel pnlHeader;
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
