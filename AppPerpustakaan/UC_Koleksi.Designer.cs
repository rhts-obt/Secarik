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
            lblJumlah = new Label();
            pnlGrid = new RoundedPanel();
            dgvBuku = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colJudul = new DataGridViewTextBoxColumn();
            colPenulis = new DataGridViewTextBoxColumn();
            colKategori = new DataGridViewTextBoxColumn();
            colTahun = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colPath = new DataGridViewTextBoxColumn();
            pnlActions = new Panel();
            flowActions = new FlowLayoutPanel();
            btnBaca = new RoundedButton();
            btnUbah = new RoundedButton();
            btnStatus = new RoundedButton();
            btnHapus = new RoundedButton();
            lblPetunjuk = new Label();
            ctxStatus = new ContextMenuStrip(components);
            pnlHeader.SuspendLayout();
            pnlHeaderLeft.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBuku).BeginInit();
            pnlActions.SuspendLayout();
            flowActions.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Georgia", 21F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(35, 32, 29);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(600, 48);
            label1.TabIndex = 0;
            label1.Text = "Koleksi Buku PDF";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSub
            // 
            lblSub.Dock = DockStyle.Top;
            lblSub.Font = new Font("Segoe UI", 9.75F);
            lblSub.ForeColor = Color.FromArgb(110, 103, 95);
            lblSub.Location = new Point(0, 48);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(600, 26);
            lblSub.TabIndex = 1;
            lblSub.Text = "Kelola e-book, kategori, dan status bacaanmu di satu tempat.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnTambahBuku
            // 
            btnTambahBuku.Dock = DockStyle.Top;
            btnTambahBuku.Location = new Point(0, 6);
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
            pnlHeaderLeft.Size = new Size(700, 80);
            pnlHeaderLeft.TabIndex = 0;
            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.Controls.Add(btnTambahBuku);
            pnlHeaderRight.Dock = DockStyle.Right;
            pnlHeaderRight.Location = new Point(700, 0);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Padding = new Padding(0, 6, 0, 0);
            pnlHeaderRight.Size = new Size(190, 80);
            pnlHeaderRight.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(pnlHeaderLeft);
            pnlHeader.Controls.Add(pnlHeaderRight);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(28, 20);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(890, 80);
            pnlHeader.TabIndex = 3;
            // 
            // txtCari
            // 
            txtCari.Dock = DockStyle.Fill;
            txtCari.Margin = new Padding(0, 0, 10, 0);
            txtCari.Name = "txtCari";
            txtCari.PlaceholderText = "Cari judul, penulis, penerbit, ISBN, atau tag...";
            txtCari.TabIndex = 0;
            // 
            // cmbKategori
            // 
            cmbKategori.Dock = DockStyle.Fill;
            cmbKategori.Margin = new Padding(0, 0, 10, 0);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.TabIndex = 1;
            // 
            // cmbStatus
            // 
            cmbStatus.Dock = DockStyle.Fill;
            cmbStatus.Margin = new Padding(0, 0, 10, 0);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.TabIndex = 2;
            // 
            // lblJumlah
            // 
            lblJumlah.Dock = DockStyle.Fill;
            lblJumlah.Font = new Font("Segoe UI", 9F);
            lblJumlah.ForeColor = Color.FromArgb(110, 103, 95);
            lblJumlah.Margin = new Padding(0);
            lblJumlah.Name = "lblJumlah";
            lblJumlah.TabIndex = 3;
            lblJumlah.Text = "0 buku";
            lblJumlah.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlToolbar
            // 
            pnlToolbar.ColumnCount = 4;
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            pnlToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            pnlToolbar.Controls.Add(txtCari, 0, 0);
            pnlToolbar.Controls.Add(cmbKategori, 1, 0);
            pnlToolbar.Controls.Add(cmbStatus, 2, 0);
            pnlToolbar.Controls.Add(lblJumlah, 3, 0);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(28, 100);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(0, 6, 0, 8);
            pnlToolbar.RowCount = 1;
            pnlToolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlToolbar.Size = new Size(890, 58);
            pnlToolbar.TabIndex = 2;
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(dgvBuku);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(28, 158);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(6);
            pnlGrid.Size = new Size(890, 428);
            pnlGrid.TabIndex = 0;
            // 
            // dgvBuku
            // 
            dgvBuku.Columns.AddRange(new DataGridViewColumn[] { colId, colJudul, colPenulis, colKategori, colTahun, colStatus, colPath });
            dgvBuku.Dock = DockStyle.Fill;
            dgvBuku.Location = new Point(6, 6);
            dgvBuku.Name = "dgvBuku";
            dgvBuku.TabIndex = 0;
            dgvBuku.CellContentClick += dgvBuku_CellContentClick;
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
            colJudul.FillWeight = 38F;
            colJudul.HeaderText = "Judul Buku";
            colJudul.MinimumWidth = 8;
            colJudul.Name = "colJudul";
            // 
            // colPenulis
            // 
            colPenulis.FillWeight = 24F;
            colPenulis.HeaderText = "Penulis";
            colPenulis.MinimumWidth = 8;
            colPenulis.Name = "colPenulis";
            // 
            // colKategori
            // 
            colKategori.FillWeight = 18F;
            colKategori.HeaderText = "Kategori";
            colKategori.MinimumWidth = 8;
            colKategori.Name = "colKategori";
            // 
            // colTahun
            // 
            colTahun.FillWeight = 9F;
            colTahun.HeaderText = "Tahun";
            colTahun.MinimumWidth = 8;
            colTahun.Name = "colTahun";
            // 
            // colStatus
            // 
            colStatus.FillWeight = 15F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 8;
            colStatus.Name = "colStatus";
            // 
            // colPath
            // 
            colPath.HeaderText = "Path File";
            colPath.MinimumWidth = 8;
            colPath.Name = "colPath";
            colPath.Visible = false;
            // 
            // btnBaca
            // 
            btnBaca.Margin = new Padding(0, 0, 10, 0);
            btnBaca.Name = "btnBaca";
            btnBaca.Size = new Size(140, 40);
            btnBaca.TabIndex = 0;
            btnBaca.Text = "Baca PDF";
            btnBaca.Click += btnBaca_Click;
            // 
            // btnUbah
            // 
            btnUbah.Margin = new Padding(0, 0, 10, 0);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(110, 40);
            btnUbah.TabIndex = 1;
            btnUbah.Text = "Ubah";
            btnUbah.Variant = ButtonVariant.Secondary;
            btnUbah.Click += btnUbah_Click;
            // 
            // btnStatus
            // 
            btnStatus.Margin = new Padding(0, 0, 10, 0);
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(150, 40);
            btnStatus.TabIndex = 2;
            btnStatus.Text = "Ubah Status  ▾";
            btnStatus.Variant = ButtonVariant.Secondary;
            btnStatus.Click += btnStatus_Click;
            // 
            // btnHapus
            // 
            btnHapus.Margin = new Padding(0, 0, 14, 0);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(110, 40);
            btnHapus.TabIndex = 3;
            btnHapus.Text = "Hapus";
            btnHapus.Variant = ButtonVariant.Danger;
            btnHapus.Click += btnHapus_Click;
            // 
            // lblPetunjuk
            // 
            lblPetunjuk.AutoSize = true;
            lblPetunjuk.Font = new Font("Segoe UI", 8.75F);
            lblPetunjuk.ForeColor = Color.FromArgb(110, 103, 95);
            lblPetunjuk.Margin = new Padding(0, 12, 0, 0);
            lblPetunjuk.Name = "lblPetunjuk";
            lblPetunjuk.TabIndex = 4;
            lblPetunjuk.Text = "Klik dua kali untuk membaca  ·  tekan Delete untuk menghapus";
            // 
            // flowActions
            // 
            flowActions.Controls.Add(btnBaca);
            flowActions.Controls.Add(btnUbah);
            flowActions.Controls.Add(btnStatus);
            flowActions.Controls.Add(btnHapus);
            flowActions.Controls.Add(lblPetunjuk);
            flowActions.Dock = DockStyle.Fill;
            flowActions.Location = new Point(0, 14);
            flowActions.Name = "flowActions";
            flowActions.Size = new Size(890, 46);
            flowActions.TabIndex = 0;
            flowActions.WrapContents = false;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(flowActions);
            pnlActions.Dock = DockStyle.Bottom;
            pnlActions.Location = new Point(28, 586);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(0, 14, 0, 0);
            pnlActions.Size = new Size(890, 60);
            pnlActions.TabIndex = 1;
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
            BackColor = Color.FromArgb(251, 249, 245);
            Controls.Add(pnlGrid);
            Controls.Add(pnlActions);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Name = "UC_Koleksi";
            Padding = new Padding(28, 20, 28, 20);
            Size = new Size(946, 666);
            pnlHeader.ResumeLayout(false);
            pnlHeaderLeft.ResumeLayout(false);
            pnlHeaderRight.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBuku).EndInit();
            pnlActions.ResumeLayout(false);
            flowActions.ResumeLayout(false);
            flowActions.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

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
        private Label lblJumlah;
        private RoundedPanel pnlGrid;
        private DataGridView dgvBuku;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colJudul;
        private DataGridViewTextBoxColumn colPenulis;
        private DataGridViewTextBoxColumn colKategori;
        private DataGridViewTextBoxColumn colTahun;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colPath;
        private Panel pnlActions;
        private FlowLayoutPanel flowActions;
        private RoundedButton btnBaca;
        private RoundedButton btnUbah;
        private RoundedButton btnStatus;
        private RoundedButton btnHapus;
        private Label lblPetunjuk;
        private ContextMenuStrip ctxStatus;
    }
}
