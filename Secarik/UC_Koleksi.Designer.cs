namespace AppPerpustakaan
{
    partial class UC_Koleksi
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
            tipKoleksi = new ToolTip(components);
            label1 = new Label();
            lblSub = new Label();
            btnTambahBuku = new RoundedButton();
            pnlHeader = new Panel();
            pnlHeaderLeft = new Panel();
            pnlHeaderRight = new Panel();
            pnlToolbar = new TableLayoutPanel();
            txtCari = new InputBox();
            cmbKategori = new InputCombo();
            cmbStatus = new InputCombo();
            pnlViewToggle = new RoundedPanel();
            btnViewGrid = new TabButton();
            btnViewList = new TabButton();
            pnlViewport = new Panel();
            pnlGrid = new RoundedPanel();
            dgvBuku = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colJudul = new DataGridViewTextBoxColumn();
            colKategori = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colAksi = new DataGridViewTextBoxColumn();
            lblKosong = new Label();
            ctxStatus = new ContextMenuStrip(components);
            pnlHeader.SuspendLayout();
            pnlHeaderLeft.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlViewToggle.SuspendLayout();
            pnlViewport.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBuku).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Georgia", 22.5F);
            label1.ForeColor = Color.FromArgb(37, 44, 38);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(700, 40);
            label1.TabIndex = 0;
            label1.Text = "Koleksi buku";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSub
            // 
            lblSub.Dock = DockStyle.Top;
            lblSub.Font = new Font("Segoe UI", 9.75F);
            lblSub.ForeColor = Color.FromArgb(104, 116, 106);
            lblSub.Location = new Point(0, 40);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(700, 24);
            lblSub.TabIndex = 1;
            lblSub.Text = "Secarik Ilmu   /   0 buku";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnTambahBuku
            // 
            btnTambahBuku.Dock = DockStyle.Top;
            btnTambahBuku.Icon = IconKind.Plus;
            btnTambahBuku.Location = new Point(0, 8);
            btnTambahBuku.Name = "btnTambahBuku";
            btnTambahBuku.Radius = 11;
            btnTambahBuku.Size = new Size(170, 42);
            btnTambahBuku.TabIndex = 0;
            btnTambahBuku.Text = "Tambah buku";
            btnTambahBuku.Click += btnTambahBuku_Click;
            // 
            // pnlHeaderLeft
            // 
            pnlHeaderLeft.Controls.Add(lblSub);
            pnlHeaderLeft.Controls.Add(label1);
            pnlHeaderLeft.Dock = DockStyle.Fill;
            pnlHeaderLeft.Location = new Point(0, 0);
            pnlHeaderLeft.Name = "pnlHeaderLeft";
            pnlHeaderLeft.Size = new Size(1038, 72);
            pnlHeaderLeft.TabIndex = 0;
            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.Controls.Add(btnTambahBuku);
            pnlHeaderRight.Dock = DockStyle.Right;
            pnlHeaderRight.Location = new Point(1038, 0);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Padding = new Padding(0, 8, 0, 0);
            pnlHeaderRight.Size = new Size(170, 72);
            pnlHeaderRight.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(pnlHeaderLeft);
            pnlHeader.Controls.Add(pnlHeaderRight);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(36, 18);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1208, 72);
            pnlHeader.TabIndex = 3;
            // 
            // txtCari
            // 
            txtCari.Dock = DockStyle.Fill;
            txtCari.Margin = new Padding(0, 0, 12, 0);
            txtCari.Name = "txtCari";
            txtCari.PlaceholderText = "Cari judul, penulis, tag, ISBN, atau penerbit...";
            txtCari.TabIndex = 0;
            txtCari.TrailingIcon = IconKind.Search;
            // 
            // cmbKategori
            // 
            cmbKategori.Dock = DockStyle.Fill;
            cmbKategori.Margin = new Padding(0, 0, 12, 0);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.TabIndex = 1;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.Margin = new Padding(0, 0, 12, 0);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.TabIndex = 2;
            // 
            // pnlViewToggle
            // 
            pnlViewToggle.Controls.Add(btnViewList);
            pnlViewToggle.Controls.Add(btnViewGrid);
            pnlViewToggle.Dock = DockStyle.Fill;
            pnlViewToggle.FillColor = Color.FromArgb(255, 254, 250);
            pnlViewToggle.Margin = new Padding(0);
            pnlViewToggle.Name = "pnlViewToggle";
            pnlViewToggle.Padding = new Padding(4);
            pnlViewToggle.Radius = 10;
            pnlViewToggle.TabIndex = 3;
            // 
            // btnViewGrid
            // 
            btnViewGrid.Dock = DockStyle.Left;
            btnViewGrid.Icon = IconKind.Grid;
            btnViewGrid.Name = "btnViewGrid";
            btnViewGrid.PillStyle = true;
            btnViewGrid.Selected = true;
            btnViewGrid.Size = new Size(40, 34);
            btnViewGrid.TabIndex = 0;
            btnViewGrid.Text = "";
            // 
            // btnViewList
            // 
            btnViewList.Dock = DockStyle.Fill;
            btnViewList.Icon = IconKind.List;
            btnViewList.Name = "btnViewList";
            btnViewList.PillStyle = true;
            btnViewList.Size = new Size(40, 34);
            btnViewList.TabIndex = 1;
            btnViewList.Text = "";
            // 
            // pnlToolbar
            // 
            pnlToolbar.ColumnCount = 4;
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230F));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            pnlToolbar.Controls.Add(txtCari, 0, 0);
            pnlToolbar.Controls.Add(cmbKategori, 1, 0);
            pnlToolbar.Controls.Add(cmbStatus, 2, 0);
            pnlToolbar.Controls.Add(pnlViewToggle, 3, 0);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(36, 90);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(0, 4, 0, 14);
            pnlToolbar.RowCount = 1;
            pnlToolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlToolbar.Size = new Size(1208, 60);
            pnlToolbar.TabIndex = 2;
            // 
            // pnlViewport
            // 
            pnlViewport.Controls.Add(lblKosong);
            pnlViewport.Controls.Add(pnlGrid);
            pnlViewport.Dock = DockStyle.Fill;
            pnlViewport.Location = new Point(36, 150);
            pnlViewport.Name = "pnlViewport";
            pnlViewport.Size = new Size(1208, 514);
            pnlViewport.TabIndex = 0;
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(dgvBuku);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.FillColor = Color.FromArgb(255, 254, 250);
            pnlGrid.Location = new Point(0, 0);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(12, 8, 12, 10);
            pnlGrid.Radius = 16;
            pnlGrid.Size = new Size(1208, 514);
            pnlGrid.TabIndex = 0;
            pnlGrid.Visible = false;
            // 
            // dgvBuku
            // 
            dgvBuku.Columns.AddRange(new DataGridViewColumn[] { colId, colJudul, colKategori, colStatus, colAksi });
            dgvBuku.Dock = DockStyle.Fill;
            dgvBuku.Location = new Point(12, 8);
            dgvBuku.Name = "dgvBuku";
            dgvBuku.TabIndex = 0;
            dgvBuku.CellDoubleClick += dgvBuku_CellDoubleClick;
            dgvBuku.KeyDown += dgvBuku_KeyDown;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.Visible = false;
            // 
            // colJudul
            // 
            colJudul.FillWeight = 46F;
            colJudul.HeaderText = "Judul dan penulis";
            colJudul.MinimumWidth = 120;
            colJudul.Name = "colJudul";
            // 
            // colKategori
            // 
            colKategori.FillWeight = 22F;
            colKategori.HeaderText = "Kategori";
            colKategori.MinimumWidth = 80;
            colKategori.Name = "colKategori";
            // 
            // colStatus
            // 
            colStatus.FillWeight = 18F;
            colStatus.HeaderText = "Status baca";
            colStatus.MinimumWidth = 90;
            colStatus.Name = "colStatus";
            // 
            // colAksi
            // 
            colAksi.FillWeight = 14F;
            colAksi.HeaderText = "Aksi";
            colAksi.MinimumWidth = 100;
            colAksi.Name = "colAksi";
            // 
            // lblKosong
            // 
            lblKosong.BackColor = Color.FromArgb(255, 254, 250);
            lblKosong.Dock = DockStyle.Fill;
            lblKosong.Font = new Font("Segoe UI", 10F);
            lblKosong.ForeColor = Color.FromArgb(104, 116, 106);
            lblKosong.Location = new Point(0, 0);
            lblKosong.Name = "lblKosong";
            lblKosong.Size = new Size(1208, 514);
            lblKosong.TabIndex = 1;
            lblKosong.Text = "Tidak ada buku yang cocok dengan pencarian atau filter ini.";
            lblKosong.TextAlign = ContentAlignment.MiddleCenter;
            lblKosong.Visible = false;
            // 
            // ctxStatus
            // 
            ctxStatus.Name = "ctxStatus";
            ctxStatus.Size = new Size(61, 4);
            // 
            // UC_Koleksi
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            Controls.Add(pnlViewport);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Name = "UC_Koleksi";
            Padding = new Padding(36, 18, 36, 18);
            Size = new Size(1280, 682);
            pnlHeader.ResumeLayout(false);
            pnlHeaderLeft.ResumeLayout(false);
            pnlHeaderRight.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlViewToggle.ResumeLayout(false);
            pnlViewport.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBuku).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip tipKoleksi;
        private Label label1;
        private Label lblSub;
        private RoundedButton btnTambahBuku;
        private Panel pnlHeader;
        private Panel pnlHeaderLeft;
        private Panel pnlHeaderRight;
        private TableLayoutPanel pnlToolbar;
        private InputBox txtCari;
        private InputCombo cmbKategori;
        private InputCombo cmbStatus;
        private RoundedPanel pnlViewToggle;
        private TabButton btnViewGrid;
        private TabButton btnViewList;
        private Panel pnlViewport;
        private RoundedPanel pnlGrid;
        private DataGridView dgvBuku;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colJudul;
        private DataGridViewTextBoxColumn colKategori;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colAksi;
        private Label lblKosong;
        private ContextMenuStrip ctxStatus;
    }
}
