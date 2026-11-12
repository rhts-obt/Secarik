namespace AppPerpustakaan
{
    partial class UC_Setting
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
            pnlBody = new Panel();
            pnlKiri = new Panel();
            txtNamaTag = new RoundedPanel();
            tblKategori = new TableLayoutPanel();
            lblJudulKartu = new Label();
            lblKategoriBaru = new Label();
            pnlInputBar = new Panel();
            textnamaTag = new InputBox();
            pnlTambahWrap = new Panel();
            btnTambahTag = new RoundedButton();
            lblDaftarKategori = new Label();
            pnlListWrap = new RoundedPanel();
            lstDaftarTag = new ListBox();
            pnlHapusWrap = new Panel();
            btnHapusTag = new RoundedButton();
            pnlKanan = new Panel();
            pnlInfoDb = new RoundedPanel();
            lblDbTitle = new Label();
            lblDbLokasi = new Label();
            txtDbPath = new InputBox();
            lblDbInfo = new Label();
            btnBukaFolderDb = new RoundedButton();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlKiri.SuspendLayout();
            txtNamaTag.SuspendLayout();
            tblKategori.SuspendLayout();
            pnlInputBar.SuspendLayout();
            pnlTambahWrap.SuspendLayout();
            pnlListWrap.SuspendLayout();
            pnlHapusWrap.SuspendLayout();
            pnlKanan.SuspendLayout();
            pnlInfoDb.SuspendLayout();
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
            lblHeader.Text = "Pengaturan Secarik";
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
            lblSub.Text = "Kelola daftar kategori koleksi buku dan informasi penyimpanan database lokal.";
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
            pnlHeader.TabIndex = 1;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(pnlKanan);
            pnlBody.Controls.Add(pnlKiri);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(28, 104);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(0, 10, 0, 0);
            pnlBody.Size = new Size(890, 552);
            pnlBody.TabIndex = 0;
            // 
            // pnlKiri
            // 
            pnlKiri.Controls.Add(txtNamaTag);
            pnlKiri.Dock = DockStyle.Left;
            pnlKiri.Location = new Point(0, 10);
            pnlKiri.Name = "pnlKiri";
            pnlKiri.Padding = new Padding(0, 0, 20, 0);
            pnlKiri.Size = new Size(440, 542);
            pnlKiri.TabIndex = 0;
            // 
            // txtNamaTag
            // 
            txtNamaTag.Controls.Add(tblKategori);
            txtNamaTag.Dock = DockStyle.Fill;
            txtNamaTag.Location = new Point(0, 0);
            txtNamaTag.Name = "txtNamaTag";
            txtNamaTag.Padding = new Padding(22, 18, 22, 18);
            txtNamaTag.Size = new Size(420, 542);
            txtNamaTag.TabIndex = 0;
            // 
            // tblKategori
            // 
            tblKategori.ColumnCount = 1;
            tblKategori.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblKategori.Controls.Add(lblJudulKartu, 0, 0);
            tblKategori.Controls.Add(lblKategoriBaru, 0, 1);
            tblKategori.Controls.Add(pnlInputBar, 0, 2);
            tblKategori.Controls.Add(lblDaftarKategori, 0, 3);
            tblKategori.Controls.Add(pnlListWrap, 0, 4);
            tblKategori.Controls.Add(pnlHapusWrap, 0, 5);
            tblKategori.Dock = DockStyle.Fill;
            tblKategori.Location = new Point(22, 18);
            tblKategori.Name = "tblKategori";
            tblKategori.RowCount = 6;
            tblKategori.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblKategori.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tblKategori.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tblKategori.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tblKategori.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblKategori.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tblKategori.Size = new Size(376, 506);
            tblKategori.TabIndex = 0;
            // 
            // lblJudulKartu
            // 
            lblJudulKartu.Dock = DockStyle.Fill;
            lblJudulKartu.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblJudulKartu.ForeColor = Color.FromArgb(30, 77, 59);
            lblJudulKartu.Margin = new Padding(0);
            lblJudulKartu.Name = "lblJudulKartu";
            lblJudulKartu.TabIndex = 0;
            lblJudulKartu.Text = "Manajemen Kategori Buku";
            lblJudulKartu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKategoriBaru
            // 
            lblKategoriBaru.Dock = DockStyle.Fill;
            lblKategoriBaru.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKategoriBaru.ForeColor = Color.FromArgb(35, 32, 29);
            lblKategoriBaru.Margin = new Padding(0);
            lblKategoriBaru.Name = "lblKategoriBaru";
            lblKategoriBaru.TabIndex = 1;
            lblKategoriBaru.Text = "Kategori Baru :";
            lblKategoriBaru.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlInputBar
            // 
            pnlInputBar.Controls.Add(textnamaTag);
            pnlInputBar.Controls.Add(pnlTambahWrap);
            pnlInputBar.Dock = DockStyle.Fill;
            pnlInputBar.Margin = new Padding(0, 4, 0, 0);
            pnlInputBar.Name = "pnlInputBar";
            pnlInputBar.TabIndex = 2;
            // 
            // textnamaTag
            // 
            textnamaTag.Dock = DockStyle.Fill;
            textnamaTag.Name = "textnamaTag";
            textnamaTag.PlaceholderText = "Contoh: Arsitektur Perangkat Lunak";
            textnamaTag.TabIndex = 0;
            // 
            // pnlTambahWrap
            // 
            pnlTambahWrap.Controls.Add(btnTambahTag);
            pnlTambahWrap.Dock = DockStyle.Right;
            pnlTambahWrap.Name = "pnlTambahWrap";
            pnlTambahWrap.Padding = new Padding(10, 0, 0, 0);
            pnlTambahWrap.Size = new Size(120, 42);
            pnlTambahWrap.TabIndex = 1;
            // 
            // btnTambahTag
            // 
            btnTambahTag.Dock = DockStyle.Fill;
            btnTambahTag.Name = "btnTambahTag";
            btnTambahTag.TabIndex = 0;
            btnTambahTag.Text = "Tambah";
            btnTambahTag.Click += btnTambahTag_Click;
            // 
            // lblDaftarKategori
            // 
            lblDaftarKategori.Dock = DockStyle.Fill;
            lblDaftarKategori.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDaftarKategori.ForeColor = Color.FromArgb(35, 32, 29);
            lblDaftarKategori.Margin = new Padding(0);
            lblDaftarKategori.Name = "lblDaftarKategori";
            lblDaftarKategori.TabIndex = 3;
            lblDaftarKategori.Text = "Daftar Kategori :";
            lblDaftarKategori.TextAlign = ContentAlignment.BottomLeft;
            // 
            // pnlListWrap
            // 
            pnlListWrap.Controls.Add(lstDaftarTag);
            pnlListWrap.Dock = DockStyle.Fill;
            pnlListWrap.FillColor = Color.FromArgb(251, 249, 245);
            pnlListWrap.Margin = new Padding(0, 6, 0, 0);
            pnlListWrap.Name = "pnlListWrap";
            pnlListWrap.Padding = new Padding(10, 8, 10, 8);
            pnlListWrap.Radius = 8;
            pnlListWrap.TabIndex = 4;
            // 
            // lstDaftarTag
            // 
            lstDaftarTag.BackColor = Color.FromArgb(251, 249, 245);
            lstDaftarTag.BorderStyle = BorderStyle.None;
            lstDaftarTag.Dock = DockStyle.Fill;
            lstDaftarTag.Font = new Font("Segoe UI", 10F);
            lstDaftarTag.ForeColor = Color.FromArgb(35, 32, 29);
            lstDaftarTag.FormattingEnabled = true;
            lstDaftarTag.IntegralHeight = false;
            lstDaftarTag.ItemHeight = 26;
            lstDaftarTag.Name = "lstDaftarTag";
            lstDaftarTag.TabIndex = 0;
            // 
            // pnlHapusWrap
            // 
            pnlHapusWrap.Controls.Add(btnHapusTag);
            pnlHapusWrap.Dock = DockStyle.Fill;
            pnlHapusWrap.Margin = new Padding(0);
            pnlHapusWrap.Name = "pnlHapusWrap";
            pnlHapusWrap.Padding = new Padding(0, 12, 0, 0);
            pnlHapusWrap.TabIndex = 5;
            // 
            // btnHapusTag
            // 
            btnHapusTag.Dock = DockStyle.Fill;
            btnHapusTag.Name = "btnHapusTag";
            btnHapusTag.TabIndex = 0;
            btnHapusTag.Text = "Hapus Kategori Terpilih";
            btnHapusTag.Variant = ButtonVariant.Danger;
            btnHapusTag.Click += btnHapusTag_Click;
            // 
            // pnlKanan
            // 
            pnlKanan.Controls.Add(pnlInfoDb);
            pnlKanan.Dock = DockStyle.Fill;
            pnlKanan.Location = new Point(440, 10);
            pnlKanan.Name = "pnlKanan";
            pnlKanan.Size = new Size(450, 542);
            pnlKanan.TabIndex = 1;
            // 
            // pnlInfoDb
            // 
            pnlInfoDb.Controls.Add(btnBukaFolderDb);
            pnlInfoDb.Controls.Add(lblDbInfo);
            pnlInfoDb.Controls.Add(txtDbPath);
            pnlInfoDb.Controls.Add(lblDbLokasi);
            pnlInfoDb.Controls.Add(lblDbTitle);
            pnlInfoDb.Dock = DockStyle.Top;
            pnlInfoDb.Location = new Point(0, 0);
            pnlInfoDb.Name = "pnlInfoDb";
            pnlInfoDb.Padding = new Padding(22, 18, 22, 20);
            pnlInfoDb.Size = new Size(450, 270);
            pnlInfoDb.TabIndex = 0;
            // 
            // lblDbTitle
            // 
            lblDbTitle.Dock = DockStyle.Top;
            lblDbTitle.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblDbTitle.ForeColor = Color.FromArgb(30, 77, 59);
            lblDbTitle.Location = new Point(22, 18);
            lblDbTitle.Name = "lblDbTitle";
            lblDbTitle.Size = new Size(406, 34);
            lblDbTitle.TabIndex = 0;
            lblDbTitle.Text = "Penyimpanan Database SQLite";
            lblDbTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDbLokasi
            // 
            lblDbLokasi.Dock = DockStyle.Top;
            lblDbLokasi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDbLokasi.ForeColor = Color.FromArgb(35, 32, 29);
            lblDbLokasi.Location = new Point(22, 52);
            lblDbLokasi.Name = "lblDbLokasi";
            lblDbLokasi.Size = new Size(406, 28);
            lblDbLokasi.TabIndex = 1;
            lblDbLokasi.Text = "Lokasi Berkas Database :";
            lblDbLokasi.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtDbPath
            // 
            txtDbPath.Dock = DockStyle.Top;
            txtDbPath.FillColor = Color.FromArgb(251, 249, 245);
            txtDbPath.Location = new Point(22, 80);
            txtDbPath.Name = "txtDbPath";
            txtDbPath.ReadOnly = true;
            txtDbPath.Size = new Size(406, 40);
            txtDbPath.TabIndex = 2;
            // 
            // lblDbInfo
            // 
            lblDbInfo.Dock = DockStyle.Top;
            lblDbInfo.Font = new Font("Segoe UI", 9.25F);
            lblDbInfo.ForeColor = Color.FromArgb(110, 103, 95);
            lblDbInfo.Location = new Point(22, 120);
            lblDbInfo.Name = "lblDbInfo";
            lblDbInfo.Padding = new Padding(0, 10, 0, 10);
            lblDbInfo.Size = new Size(406, 80);
            lblDbInfo.TabIndex = 3;
            lblDbInfo.Text = "Seluruh koleksi buku, catatan membaca, kategori, target tahunan, serta simpul Knowledge Graph disimpan secara lokal di perangkatmu.";
            // 
            // btnBukaFolderDb
            // 
            btnBukaFolderDb.Dock = DockStyle.Top;
            btnBukaFolderDb.Location = new Point(22, 200);
            btnBukaFolderDb.Name = "btnBukaFolderDb";
            btnBukaFolderDb.Size = new Size(406, 40);
            btnBukaFolderDb.TabIndex = 4;
            btnBukaFolderDb.Text = "Buka Folder Penyimpanan di File Explorer";
            btnBukaFolderDb.Variant = ButtonVariant.Secondary;
            btnBukaFolderDb.Click += btnBukaFolderDb_Click;
            // 
            // UC_Setting
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(251, 249, 245);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "UC_Setting";
            Padding = new Padding(28, 24, 28, 24);
            Size = new Size(946, 680);
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlKiri.ResumeLayout(false);
            txtNamaTag.ResumeLayout(false);
            tblKategori.ResumeLayout(false);
            pnlInputBar.ResumeLayout(false);
            pnlTambahWrap.ResumeLayout(false);
            pnlListWrap.ResumeLayout(false);
            pnlHapusWrap.ResumeLayout(false);
            pnlKanan.ResumeLayout(false);
            pnlInfoDb.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeader;
        private Label lblSub;
        private Panel pnlHeader;
        private Panel pnlBody;
        private Panel pnlKiri;
        private RoundedPanel txtNamaTag;
        private TableLayoutPanel tblKategori;
        private Label lblJudulKartu;
        private Label lblKategoriBaru;
        private Panel pnlInputBar;
        private InputBox textnamaTag;
        private Panel pnlTambahWrap;
        private RoundedButton btnTambahTag;
        private Label lblDaftarKategori;
        private RoundedPanel pnlListWrap;
        private ListBox lstDaftarTag;
        private Panel pnlHapusWrap;
        private RoundedButton btnHapusTag;
        private Panel pnlKanan;
        private RoundedPanel pnlInfoDb;
        private Label lblDbTitle;
        private Label lblDbLokasi;
        private InputBox txtDbPath;
        private Label lblDbInfo;
        private RoundedButton btnBukaFolderDb;
    }
}
