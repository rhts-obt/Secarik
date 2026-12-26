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
            UnsubscribeEvents();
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
            components = new System.ComponentModel.Container();
            tipSetting = new ToolTip(components);
            lblHeader = new Label();
            lblSub = new Label();
            pnlHeader = new Panel();
            tblMain = new TableLayoutPanel();
            pnlKategoriCard = new RoundedPanel();
            lblJudulKartu = new Label();
            pnlInputBar = new Panel();
            textnamaTag = new InputBox();
            pnlTambahWrap = new Panel();
            btnTambahTag = new RoundedButton();
            pnlDivider = new Panel();
            lstDaftarTag = new ListBox();
            tblRight = new TableLayoutPanel();
            pnlInfoDb = new RoundedPanel();
            lblDbTitle = new Label();
            lblDbLokasi = new Label();
            lblDbPathValue = new Label();
            btnBukaFolderDb = new RoundedButton();
            btnCadangkanDb = new RoundedButton();
            btnPulihkanDb = new RoundedButton();
            pnlAboutCard = new RoundedPanel();
            pnlAboutBrand = new Panel();
            lblAboutDesc = new Label();
            pnlAboutFooter = new Panel();
            lblTechStack = new Label();
            btnPanduan = new RoundedButton();
            pnlHeader.SuspendLayout();
            tblMain.SuspendLayout();
            pnlKategoriCard.SuspendLayout();
            pnlInputBar.SuspendLayout();
            pnlTambahWrap.SuspendLayout();
            tblRight.SuspendLayout();
            pnlInfoDb.SuspendLayout();
            pnlAboutCard.SuspendLayout();
            pnlAboutFooter.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Font = new Font("Georgia", 22.5F);
            lblHeader.ForeColor = Color.FromArgb(37, 44, 38);
            lblHeader.Location = new Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(1208, 40);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Pengaturan";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Click += lblHeader_Click;
            // 
            // lblSub
            // 
            lblSub.Dock = DockStyle.Top;
            lblSub.Font = new Font("Segoe UI", 9.75F);
            lblSub.ForeColor = Color.FromArgb(104, 116, 106);
            lblSub.Location = new Point(0, 40);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(1208, 24);
            lblSub.TabIndex = 1;
            lblSub.Text = "Kelola kategori dan informasi aplikasi.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(36, 18);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(0, 0, 0, 12);
            pnlHeader.Size = new Size(1208, 76);
            pnlHeader.TabIndex = 1;
            // 
            // tblMain
            // 
            tblMain.ColumnCount = 2;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tblMain.Controls.Add(pnlKategoriCard, 0, 0);
            tblMain.Controls.Add(tblRight, 1, 0);
            tblMain.Dock = DockStyle.Fill;
            tblMain.Location = new Point(36, 94);
            tblMain.Name = "tblMain";
            tblMain.RowCount = 1;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMain.Size = new Size(1208, 570);
            tblMain.TabIndex = 0;
            // 
            // pnlKategoriCard
            // 
            pnlKategoriCard.Controls.Add(lstDaftarTag);
            pnlKategoriCard.Controls.Add(pnlDivider);
            pnlKategoriCard.Controls.Add(pnlInputBar);
            pnlKategoriCard.Controls.Add(lblJudulKartu);
            pnlKategoriCard.Dock = DockStyle.Fill;
            pnlKategoriCard.FillColor = Color.FromArgb(255, 254, 250);
            pnlKategoriCard.Location = new Point(0, 0);
            pnlKategoriCard.Margin = new Padding(0, 0, 8, 0);
            pnlKategoriCard.Name = "pnlKategoriCard";
            pnlKategoriCard.Padding = new Padding(24, 20, 24, 20);
            pnlKategoriCard.Radius = 16;
            pnlKategoriCard.Size = new Size(656, 570);
            pnlKategoriCard.TabIndex = 0;
            // 
            // lblJudulKartu
            // 
            lblJudulKartu.Dock = DockStyle.Top;
            lblJudulKartu.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblJudulKartu.ForeColor = Color.FromArgb(37, 44, 38);
            lblJudulKartu.Height = 36;
            lblJudulKartu.Location = new Point(24, 20);
            lblJudulKartu.Name = "lblJudulKartu";
            lblJudulKartu.TabIndex = 0;
            lblJudulKartu.Text = "Kategori buku";
            lblJudulKartu.TextAlign = ContentAlignment.TopLeft;
            // 
            // pnlInputBar
            // 
            pnlInputBar.BackColor = Color.FromArgb(255, 254, 250);
            pnlInputBar.Controls.Add(textnamaTag);
            pnlInputBar.Controls.Add(pnlTambahWrap);
            pnlInputBar.Dock = DockStyle.Top;
            pnlInputBar.Height = 60;
            pnlInputBar.Location = new Point(24, 56);
            pnlInputBar.Name = "pnlInputBar";
            pnlInputBar.Padding = new Padding(0, 2, 0, 16);
            pnlInputBar.TabIndex = 1;
            // 
            // textnamaTag
            // 
            textnamaTag.Dock = DockStyle.Fill;
            textnamaTag.Name = "textnamaTag";
            textnamaTag.PlaceholderText = "Nama kategori baru";
            textnamaTag.TabIndex = 0;
            textnamaTag.TrailingIcon = IconKind.Tag;
            // 
            // pnlTambahWrap
            // 
            pnlTambahWrap.Controls.Add(btnTambahTag);
            pnlTambahWrap.Dock = DockStyle.Right;
            pnlTambahWrap.Name = "pnlTambahWrap";
            pnlTambahWrap.Padding = new Padding(12, 0, 0, 0);
            pnlTambahWrap.Size = new Size(134, 42);
            pnlTambahWrap.TabIndex = 1;
            // 
            // btnTambahTag
            // 
            btnTambahTag.Dock = DockStyle.Fill;
            btnTambahTag.Icon = IconKind.Plus;
            btnTambahTag.Name = "btnTambahTag";
            btnTambahTag.Radius = 10;
            btnTambahTag.TabIndex = 0;
            btnTambahTag.Text = "Tambah";
            btnTambahTag.Click += btnTambahTag_Click;
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(227, 229, 220);
            pnlDivider.Dock = DockStyle.Top;
            pnlDivider.Height = 1;
            pnlDivider.Location = new Point(24, 116);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.TabIndex = 2;
            // 
            // lstDaftarTag
            // 
            lstDaftarTag.BackColor = Color.FromArgb(255, 254, 250);
            lstDaftarTag.BorderStyle = BorderStyle.None;
            lstDaftarTag.Dock = DockStyle.Fill;
            lstDaftarTag.DrawMode = DrawMode.OwnerDrawFixed;
            lstDaftarTag.Font = new Font("Segoe UI", 10F);
            lstDaftarTag.ForeColor = Color.FromArgb(37, 44, 38);
            lstDaftarTag.IntegralHeight = false;
            lstDaftarTag.ItemHeight = 68;
            lstDaftarTag.Location = new Point(24, 117);
            lstDaftarTag.Name = "lstDaftarTag";
            lstDaftarTag.Size = new Size(608, 433);
            lstDaftarTag.TabIndex = 3;
            // 
            // tblRight
            // 
            tblRight.ColumnCount = 1;
            tblRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRight.Controls.Add(pnlInfoDb, 0, 0);
            tblRight.Controls.Add(pnlAboutCard, 0, 1);
            tblRight.Dock = DockStyle.Fill;
            tblRight.Location = new Point(672, 0);
            tblRight.Margin = new Padding(8, 0, 0, 0);
            tblRight.Name = "tblRight";
            tblRight.RowCount = 2;
            tblRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 246F));
            tblRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblRight.Size = new Size(536, 570);
            tblRight.TabIndex = 1;
            // 
            // pnlInfoDb
            // 
            pnlInfoDb.Controls.Add(btnPulihkanDb);
            pnlInfoDb.Controls.Add(btnCadangkanDb);
            pnlInfoDb.Controls.Add(btnBukaFolderDb);
            pnlInfoDb.Controls.Add(lblDbPathValue);
            pnlInfoDb.Controls.Add(lblDbLokasi);
            pnlInfoDb.Controls.Add(lblDbTitle);
            pnlInfoDb.Dock = DockStyle.Fill;
            pnlInfoDb.FillColor = Color.FromArgb(255, 254, 250);
            pnlInfoDb.Location = new Point(0, 0);
            pnlInfoDb.Margin = new Padding(0, 0, 0, 16);
            pnlInfoDb.Name = "pnlInfoDb";
            pnlInfoDb.Padding = new Padding(24, 18, 24, 18);
            pnlInfoDb.Radius = 16;
            pnlInfoDb.Size = new Size(536, 230);
            pnlInfoDb.TabIndex = 0;
            pnlInfoDb.Paint += pnlInfoDb_Paint;
            // 
            // lblDbTitle
            // 
            lblDbTitle.Dock = DockStyle.Top;
            lblDbTitle.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblDbTitle.ForeColor = Color.FromArgb(37, 44, 38);
            lblDbTitle.Height = 36;
            lblDbTitle.Name = "lblDbTitle";
            lblDbTitle.Text = "Penyimpanan lokal";
            lblDbTitle.TextAlign = ContentAlignment.TopLeft;
            // 
            // lblDbLokasi
            // 
            lblDbLokasi.Dock = DockStyle.Top;
            lblDbLokasi.Font = new Font("Segoe UI", 9F);
            lblDbLokasi.ForeColor = Color.FromArgb(104, 116, 106);
            lblDbLokasi.Height = 36;
            lblDbLokasi.Name = "lblDbLokasi";
            lblDbLokasi.Text = "Database SQLite (cadangan mencakup buku, catatan, tag, tautan & proyek; berkas PDF eksternal tidak termasuk)";
            lblDbLokasi.TextAlign = ContentAlignment.MiddleLeft;
            lblDbLokasi.UseMnemonic = false;
            // 
            // lblDbPathValue
            // 
            lblDbPathValue.AutoEllipsis = true;
            lblDbPathValue.Dock = DockStyle.Top;
            lblDbPathValue.Font = new Font("Segoe UI", 10F);
            lblDbPathValue.ForeColor = Color.FromArgb(37, 44, 38);
            lblDbPathValue.Height = 32;
            lblDbPathValue.Name = "lblDbPathValue";
            lblDbPathValue.Padding = new Padding(0, 2, 0, 6);
            lblDbPathValue.Text = "-";
            lblDbPathValue.TextAlign = ContentAlignment.MiddleLeft;
            lblDbPathValue.UseMnemonic = false;
            // 
            // btnBukaFolderDb
            // 
            btnBukaFolderDb.AccessibleName = "Buka folder database";
            btnBukaFolderDb.Icon = IconKind.Folder;
            btnBukaFolderDb.Location = new Point(24, 152);
            btnBukaFolderDb.Name = "btnBukaFolderDb";
            btnBukaFolderDb.Radius = 10;
            btnBukaFolderDb.Size = new Size(138, 40);
            btnBukaFolderDb.TabIndex = 3;
            btnBukaFolderDb.Text = "Buka folder";
            btnBukaFolderDb.Variant = ButtonVariant.Secondary;
            btnBukaFolderDb.Click += btnBukaFolderDb_Click;
            // 
            // btnCadangkanDb
            // 
            btnCadangkanDb.AccessibleName = "Cadangkan database";
            btnCadangkanDb.Icon = IconKind.SaveFloppy;
            btnCadangkanDb.Location = new Point(170, 152);
            btnCadangkanDb.Name = "btnCadangkanDb";
            btnCadangkanDb.Radius = 10;
            btnCadangkanDb.Size = new Size(138, 40);
            btnCadangkanDb.TabIndex = 4;
            btnCadangkanDb.Text = "Cadangkan";
            btnCadangkanDb.Variant = ButtonVariant.Primary;
            btnCadangkanDb.Click += btnCadangkanDb_Click;
            // 
            // btnPulihkanDb
            // 
            btnPulihkanDb.AccessibleName = "Pulihkan cadangan database";
            btnPulihkanDb.Icon = IconKind.Database;
            btnPulihkanDb.Location = new Point(316, 152);
            btnPulihkanDb.Name = "btnPulihkanDb";
            btnPulihkanDb.Radius = 10;
            btnPulihkanDb.Size = new Size(132, 40);
            btnPulihkanDb.TabIndex = 5;
            btnPulihkanDb.Text = "Pulihkan";
            btnPulihkanDb.Variant = ButtonVariant.Secondary;
            btnPulihkanDb.Click += btnPulihkanDb_Click;
            // 
            // pnlAboutCard
            // 
            pnlAboutCard.Controls.Add(lblAboutDesc);
            pnlAboutCard.Controls.Add(pnlAboutFooter);
            pnlAboutCard.Controls.Add(pnlAboutBrand);
            pnlAboutCard.Dock = DockStyle.Fill;
            pnlAboutCard.FillColor = Color.FromArgb(255, 254, 250);
            pnlAboutCard.Location = new Point(0, 218);
            pnlAboutCard.Margin = new Padding(0);
            pnlAboutCard.Name = "pnlAboutCard";
            pnlAboutCard.Padding = new Padding(24, 22, 24, 18);
            pnlAboutCard.Radius = 16;
            pnlAboutCard.Size = new Size(536, 352);
            pnlAboutCard.TabIndex = 1;
            // 
            // pnlAboutBrand
            // 
            pnlAboutBrand.BackColor = Color.FromArgb(255, 254, 250);
            pnlAboutBrand.Dock = DockStyle.Top;
            pnlAboutBrand.Height = 48;
            pnlAboutBrand.Name = "pnlAboutBrand";
            pnlAboutBrand.Paint += pnlAboutBrand_Paint;
            // 
            // lblAboutDesc
            // 
            lblAboutDesc.Dock = DockStyle.Fill;
            lblAboutDesc.Font = new Font("Segoe UI", 10.5F);
            lblAboutDesc.ForeColor = Color.FromArgb(37, 44, 38);
            lblAboutDesc.Name = "lblAboutDesc";
            lblAboutDesc.Padding = new Padding(0, 14, 0, 8);
            lblAboutDesc.Text = "Kelola koleksi PDF, susun catatan membaca, dan lihat hubungan antaride dalam satu ruang kerja pribadi yang bisa digunakan tanpa internet.";
            // 
            // pnlAboutFooter
            // 
            pnlAboutFooter.BackColor = Color.FromArgb(255, 254, 250);
            pnlAboutFooter.Controls.Add(lblTechStack);
            pnlAboutFooter.Controls.Add(btnPanduan);
            pnlAboutFooter.Dock = DockStyle.Bottom;
            pnlAboutFooter.Height = 46;
            pnlAboutFooter.Name = "pnlAboutFooter";
            pnlAboutFooter.Padding = new Padding(0, 10, 0, 0);
            pnlAboutFooter.Paint += pnlAboutFooter_Paint;
            // 
            // lblTechStack
            // 
            lblTechStack.Dock = DockStyle.Fill;
            lblTechStack.Font = new Font("Segoe UI", 9.25F);
            lblTechStack.ForeColor = Color.FromArgb(104, 116, 106);
            lblTechStack.Name = "lblTechStack";
            lblTechStack.Text = "C#   ·   .NET 8   ·   WinForms   ·   SQLite   ·   WebView2";
            lblTechStack.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPanduan
            // 
            btnPanduan.Dock = DockStyle.Right;
            btnPanduan.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnPanduan.Icon = IconKind.ArrowRight;
            btnPanduan.IconRight = true;
            btnPanduan.Name = "btnPanduan";
            btnPanduan.Radius = 8;
            btnPanduan.Size = new Size(134, 34);
            btnPanduan.Text = "Panduan fitur";
            btnPanduan.Variant = ButtonVariant.Ghost;
            btnPanduan.Click += btnPanduan_Click;
            // 
            // UC_Setting
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            Controls.Add(tblMain);
            Controls.Add(pnlHeader);
            Name = "UC_Setting";
            Padding = new Padding(36, 18, 36, 18);
            Size = new Size(1280, 682);
            pnlHeader.ResumeLayout(false);
            tblMain.ResumeLayout(false);
            pnlKategoriCard.ResumeLayout(false);
            pnlInputBar.ResumeLayout(false);
            pnlTambahWrap.ResumeLayout(false);
            tblRight.ResumeLayout(false);
            pnlInfoDb.ResumeLayout(false);
            pnlAboutCard.ResumeLayout(false);
            pnlAboutFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ToolTip tipSetting;
        private Label lblHeader;
        private Label lblSub;
        private Panel pnlHeader;
        private TableLayoutPanel tblMain;
        private RoundedPanel pnlKategoriCard;
        private Label lblJudulKartu;
        private Panel pnlInputBar;
        private InputBox textnamaTag;
        private Panel pnlTambahWrap;
        private RoundedButton btnTambahTag;
        private Panel pnlDivider;
        private ListBox lstDaftarTag;
        private TableLayoutPanel tblRight;
        private RoundedPanel pnlInfoDb;
        private Label lblDbTitle;
        private Label lblDbLokasi;
        private Label lblDbPathValue;
        private RoundedButton btnBukaFolderDb;
        private RoundedButton btnCadangkanDb;
        private RoundedButton btnPulihkanDb;
        private RoundedPanel pnlAboutCard;
        private Panel pnlAboutBrand;
        private Label lblAboutDesc;
        private Panel pnlAboutFooter;
        private Label lblTechStack;
        private RoundedButton btnPanduan;
    }
}
