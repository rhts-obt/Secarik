namespace AppPerpustakaan
{
    partial class UC_Dashbord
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
            label1 = new Label();
            lblSub = new Label();
            btnTambahBuku = new RoundedButton();
            pnlHeader = new Panel();
            pnlHeaderLeft = new Panel();
            pnlHeaderRight = new Panel();
            tblCards = new TableLayoutPanel();
            cardTotal = new StatCard();
            cardSedang = new StatCard();
            cardSelesai = new StatCard();
            cardCatatan = new StatCard();
            pnlRecentWrap = new Panel();
            pnlRecent = new RoundedPanel();
            dgvRecent = new DataGridView();
            colJudul = new DataGridViewTextBoxColumn();
            colPenulis = new DataGridViewTextBoxColumn();
            colKategori = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblKosong = new Label();
            lblRecent = new Label();
            pnlHeader.SuspendLayout();
            pnlHeaderLeft.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            tblCards.SuspendLayout();
            pnlRecentWrap.SuspendLayout();
            pnlRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoEllipsis = true;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Georgia", 21F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(35, 32, 29);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(700, 48);
            label1.TabIndex = 0;
            label1.Text = "Selamat Datang di Dashbord Secarik";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSub
            // 
            lblSub.Dock = DockStyle.Top;
            lblSub.Font = new Font("Segoe UI", 9.75F);
            lblSub.ForeColor = Color.FromArgb(110, 103, 95);
            lblSub.Location = new Point(0, 48);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(700, 28);
            lblSub.TabIndex = 1;
            lblSub.Text = "Ringkasan koleksi buku dan aktivitas membacamu.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnTambahBuku
            // 
            btnTambahBuku.Dock = DockStyle.Top;
            btnTambahBuku.Location = new Point(0, 8);
            btnTambahBuku.Name = "btnTambahBuku";
            btnTambahBuku.Size = new Size(190, 42);
            btnTambahBuku.TabIndex = 0;
            btnTambahBuku.Text = "+ Tambah Buku";
            btnTambahBuku.Click += btnTambahBuku_Click;
            // 
            // pnlHeaderLeft
            // 
            pnlHeaderLeft.Controls.Add(lblSub);
            pnlHeaderLeft.Controls.Add(label1);
            pnlHeaderLeft.Dock = DockStyle.Fill;
            pnlHeaderLeft.Location = new Point(0, 0);
            pnlHeaderLeft.Name = "pnlHeaderLeft";
            pnlHeaderLeft.Size = new Size(700, 84);
            pnlHeaderLeft.TabIndex = 0;
            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.Controls.Add(btnTambahBuku);
            pnlHeaderRight.Dock = DockStyle.Right;
            pnlHeaderRight.Location = new Point(700, 0);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Padding = new Padding(0, 8, 0, 0);
            pnlHeaderRight.Size = new Size(190, 84);
            pnlHeaderRight.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(pnlHeaderLeft);
            pnlHeader.Controls.Add(pnlHeaderRight);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(28, 24);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(890, 84);
            pnlHeader.TabIndex = 2;
            // 
            // tblCards
            // 
            tblCards.ColumnCount = 4;
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblCards.Controls.Add(cardTotal, 0, 0);
            tblCards.Controls.Add(cardSedang, 1, 0);
            tblCards.Controls.Add(cardSelesai, 2, 0);
            tblCards.Controls.Add(cardCatatan, 3, 0);
            tblCards.Dock = DockStyle.Top;
            tblCards.Location = new Point(28, 108);
            tblCards.Name = "tblCards";
            tblCards.RowCount = 1;
            tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblCards.Size = new Size(890, 120);
            tblCards.TabIndex = 1;
            // 
            // cardTotal
            // 
            cardTotal.Dock = DockStyle.Fill;
            cardTotal.Hint = "Seluruh e-book";
            cardTotal.Margin = new Padding(0, 0, 14, 0);
            cardTotal.Name = "cardTotal";
            cardTotal.Title = "TOTAL KOLEKSI";
            cardTotal.ValueText = "0";
            // 
            // cardSedang
            // 
            cardSedang.Dock = DockStyle.Fill;
            cardSedang.Hint = "Prioritas aktif";
            cardSedang.Margin = new Padding(0, 0, 14, 0);
            cardSedang.Name = "cardSedang";
            cardSedang.Title = "SEDANG DIBACA";
            cardSedang.ValueColor = Color.FromArgb(184, 93, 59);
            cardSedang.ValueText = "0";
            // 
            // cardSelesai
            // 
            cardSelesai.Dock = DockStyle.Fill;
            cardSelesai.Hint = "Target belum diatur";
            cardSelesai.Margin = new Padding(0, 0, 14, 0);
            cardSelesai.Name = "cardSelesai";
            cardSelesai.Title = "SELESAI DIBACA";
            cardSelesai.ValueText = "0";
            // 
            // cardCatatan
            // 
            cardCatatan.Dock = DockStyle.Fill;
            cardCatatan.Hint = "Catatan riset tersimpan";
            cardCatatan.Margin = new Padding(0);
            cardCatatan.Name = "cardCatatan";
            cardCatatan.Title = "TOTAL CATATAN";
            cardCatatan.ValueColor = Color.FromArgb(95, 122, 138);
            cardCatatan.ValueText = "0";
            // 
            // pnlRecentWrap
            // 
            pnlRecentWrap.Controls.Add(pnlRecent);
            pnlRecentWrap.Dock = DockStyle.Fill;
            pnlRecentWrap.Location = new Point(28, 228);
            pnlRecentWrap.Name = "pnlRecentWrap";
            pnlRecentWrap.Padding = new Padding(0, 20, 0, 0);
            pnlRecentWrap.Size = new Size(890, 428);
            pnlRecentWrap.TabIndex = 0;
            // 
            // pnlRecent
            // 
            pnlRecent.Controls.Add(dgvRecent);
            pnlRecent.Controls.Add(lblKosong);
            pnlRecent.Controls.Add(lblRecent);
            pnlRecent.Dock = DockStyle.Fill;
            pnlRecent.Location = new Point(0, 20);
            pnlRecent.Name = "pnlRecent";
            pnlRecent.Padding = new Padding(20, 16, 20, 16);
            pnlRecent.Size = new Size(890, 408);
            pnlRecent.TabIndex = 0;
            // 
            // dgvRecent
            // 
            dgvRecent.Columns.AddRange(new DataGridViewColumn[] { colJudul, colPenulis, colKategori, colStatus });
            dgvRecent.Dock = DockStyle.Fill;
            dgvRecent.Location = new Point(20, 52);
            dgvRecent.Name = "dgvRecent";
            dgvRecent.TabIndex = 1;
            // 
            // colJudul
            // 
            colJudul.FillWeight = 40F;
            colJudul.HeaderText = "Judul Buku";
            colJudul.MinimumWidth = 8;
            colJudul.Name = "colJudul";
            // 
            // colPenulis
            // 
            colPenulis.FillWeight = 25F;
            colPenulis.HeaderText = "Penulis";
            colPenulis.MinimumWidth = 8;
            colPenulis.Name = "colPenulis";
            // 
            // colKategori
            // 
            colKategori.FillWeight = 20F;
            colKategori.HeaderText = "Kategori";
            colKategori.MinimumWidth = 8;
            colKategori.Name = "colKategori";
            // 
            // colStatus
            // 
            colStatus.FillWeight = 15F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            // 
            // lblKosong
            // 
            lblKosong.Dock = DockStyle.Fill;
            lblKosong.Font = new Font("Segoe UI", 10.5F);
            lblKosong.ForeColor = Color.FromArgb(110, 103, 95);
            lblKosong.Location = new Point(20, 52);
            lblKosong.Name = "lblKosong";
            lblKosong.TabIndex = 2;
            lblKosong.Text = "Belum ada buku di perpustakaanmu.\r\nKlik \"+ Tambah Buku\" untuk memulai koleksi.";
            lblKosong.TextAlign = ContentAlignment.MiddleCenter;
            lblKosong.Visible = false;
            // 
            // lblRecent
            // 
            lblRecent.Dock = DockStyle.Top;
            lblRecent.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblRecent.ForeColor = Color.FromArgb(30, 77, 59);
            lblRecent.Location = new Point(20, 16);
            lblRecent.Name = "lblRecent";
            lblRecent.Size = new Size(850, 36);
            lblRecent.TabIndex = 0;
            lblRecent.Text = "Buku Terbaru";
            lblRecent.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UC_Dashbord
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(251, 249, 245);
            Controls.Add(pnlRecentWrap);
            Controls.Add(tblCards);
            Controls.Add(pnlHeader);
            Name = "UC_Dashbord";
            Padding = new Padding(28, 24, 28, 24);
            Size = new Size(946, 680);
            pnlHeader.ResumeLayout(false);
            pnlHeaderLeft.ResumeLayout(false);
            pnlHeaderRight.ResumeLayout(false);
            tblCards.ResumeLayout(false);
            pnlRecentWrap.ResumeLayout(false);
            pnlRecent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label lblSub;
        private RoundedButton btnTambahBuku;
        private Panel pnlHeader;
        private Panel pnlHeaderLeft;
        private Panel pnlHeaderRight;
        private TableLayoutPanel tblCards;
        private StatCard cardTotal;
        private StatCard cardSedang;
        private StatCard cardSelesai;
        private StatCard cardCatatan;
        private Panel pnlRecentWrap;
        private RoundedPanel pnlRecent;
        private Label lblRecent;
        private Label lblKosong;
        private DataGridView dgvRecent;
        private DataGridViewTextBoxColumn colJudul;
        private DataGridViewTextBoxColumn colPenulis;
        private DataGridViewTextBoxColumn colKategori;
        private DataGridViewTextBoxColumn colStatus;
    }
}
