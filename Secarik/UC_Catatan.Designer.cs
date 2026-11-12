namespace AppPerpustakaan
{
    partial class UC_Catatan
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblSub = new Label();
            pnlHeader = new Panel();
            pnlBody = new Panel();
            pnlKiri = new Panel();
            pnlForm = new RoundedPanel();
            tblForm = new TableLayoutPanel();
            lblKategori = new Label();
            cmbKategori = new InputCombo();
            lblBuku = new Label();
            cmbBuku = new InputCombo();
            lblJudulCatatan = new Label();
            txtJudulCatatan = new InputBox();
            lblIsiCatatan = new Label();
            txtIsiCatatan = new InputBox();
            pnlButtons = new Panel();
            btnSimpanCatatan = new RoundedButton();
            pnlBatal = new Panel();
            btnBatalEdit = new RoundedButton();
            pnlKanan = new Panel();
            pnlDaftar = new RoundedPanel();
            dgvCatatan = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colBuku = new DataGridViewTextBoxColumn();
            colKategori = new DataGridViewTextBoxColumn();
            colJudul = new DataGridViewTextBoxColumn();
            colIsi = new DataGridViewTextBoxColumn();
            colTanggal = new DataGridViewTextBoxColumn();
            pnlDetailWrap = new Panel();
            pnlDetail = new RoundedPanel();
            txtDetail = new TextBox();
            lblDetailJudul = new Label();
            pnlDaftarTop = new Panel();
            lblDaftar = new Label();
            pnlDaftarAksi = new FlowLayoutPanel();
            btnUbahCatatan = new RoundedButton();
            btnHapusCatatan = new RoundedButton();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlKiri.SuspendLayout();
            pnlForm.SuspendLayout();
            tblForm.SuspendLayout();
            pnlButtons.SuspendLayout();
            pnlBatal.SuspendLayout();
            pnlKanan.SuspendLayout();
            pnlDaftar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCatatan).BeginInit();
            pnlDetailWrap.SuspendLayout();
            pnlDetail.SuspendLayout();
            pnlDaftarTop.SuspendLayout();
            pnlDaftarAksi.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Georgia", 21F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(35, 32, 29);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(890, 48);
            label1.TabIndex = 0;
            label1.Text = "Catatan Buku";
            label1.TextAlign = ContentAlignment.MiddleLeft;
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
            lblSub.Text = "Tulis ide, kutipan, dan refleksi dari setiap buku yang kamu baca.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(label1);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(28, 20);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(890, 80);
            pnlHeader.TabIndex = 1;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(pnlKanan);
            pnlBody.Controls.Add(pnlKiri);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(28, 100);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(0, 8, 0, 0);
            pnlBody.Size = new Size(890, 546);
            pnlBody.TabIndex = 0;
            // 
            // pnlKiri
            // 
            pnlKiri.Controls.Add(pnlForm);
            pnlKiri.Dock = DockStyle.Left;
            pnlKiri.Location = new Point(0, 8);
            pnlKiri.Name = "pnlKiri";
            pnlKiri.Padding = new Padding(0, 0, 18, 0);
            pnlKiri.Size = new Size(390, 538);
            pnlKiri.TabIndex = 1;
            // 
            // pnlForm
            // 
            pnlForm.Controls.Add(tblForm);
            pnlForm.Controls.Add(pnlButtons);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(0, 0);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(22, 18, 22, 18);
            pnlForm.Size = new Size(372, 538);
            pnlForm.TabIndex = 0;
            // 
            // tblForm
            // 
            tblForm.ColumnCount = 1;
            tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblForm.Controls.Add(lblBuku, 0, 0);
            tblForm.Controls.Add(cmbBuku, 0, 1);
            tblForm.Controls.Add(lblKategori, 0, 2);
            tblForm.Controls.Add(cmbKategori, 0, 3);
            tblForm.Controls.Add(lblJudulCatatan, 0, 4);
            tblForm.Controls.Add(txtJudulCatatan, 0, 5);
            tblForm.Controls.Add(lblIsiCatatan, 0, 6);
            tblForm.Controls.Add(txtIsiCatatan, 0, 7);
            tblForm.Dock = DockStyle.Fill;
            tblForm.Location = new Point(22, 18);
            tblForm.Name = "tblForm";
            tblForm.RowCount = 8;
            tblForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tblForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tblForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblForm.Size = new Size(328, 446);
            tblForm.TabIndex = 0;
            // 
            // lblBuku
            // 
            lblBuku.Dock = DockStyle.Fill;
            lblBuku.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblBuku.ForeColor = Color.FromArgb(35, 32, 29);
            lblBuku.Margin = new Padding(0);
            lblBuku.Name = "lblBuku";
            lblBuku.Text = "Buku";
            lblBuku.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbBuku
            // 
            cmbBuku.Dock = DockStyle.Fill;
            cmbBuku.Margin = new Padding(0, 4, 0, 2);
            cmbBuku.Name = "cmbBuku";
            cmbBuku.TabIndex = 0;
            // 
            // lblKategori
            // 
            lblKategori.Dock = DockStyle.Fill;
            lblKategori.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblKategori.ForeColor = Color.FromArgb(35, 32, 29);
            lblKategori.Margin = new Padding(0);
            lblKategori.Name = "lblKategori";
            lblKategori.Text = "Kategori";
            lblKategori.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbKategori
            // 
            cmbKategori.Dock = DockStyle.Fill;
            cmbKategori.Margin = new Padding(0, 4, 0, 2);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.TabIndex = 1;
            // 
            // lblJudulCatatan
            // 
            lblJudulCatatan.Dock = DockStyle.Fill;
            lblJudulCatatan.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblJudulCatatan.ForeColor = Color.FromArgb(35, 32, 29);
            lblJudulCatatan.Margin = new Padding(0);
            lblJudulCatatan.Name = "lblJudulCatatan";
            lblJudulCatatan.Text = "Judul Catatan";
            lblJudulCatatan.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtJudulCatatan
            // 
            txtJudulCatatan.Dock = DockStyle.Fill;
            txtJudulCatatan.Margin = new Padding(0, 4, 0, 2);
            txtJudulCatatan.Name = "txtJudulCatatan";
            txtJudulCatatan.PlaceholderText = "Contoh: Ringkasan Bab 3";
            txtJudulCatatan.TabIndex = 2;
            // 
            // lblIsiCatatan
            // 
            lblIsiCatatan.Dock = DockStyle.Fill;
            lblIsiCatatan.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblIsiCatatan.ForeColor = Color.FromArgb(35, 32, 29);
            lblIsiCatatan.Margin = new Padding(0);
            lblIsiCatatan.Name = "lblIsiCatatan";
            lblIsiCatatan.Text = "Isi Catatan";
            lblIsiCatatan.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtIsiCatatan
            // 
            txtIsiCatatan.Dock = DockStyle.Fill;
            txtIsiCatatan.Margin = new Padding(0, 4, 0, 0);
            txtIsiCatatan.Multiline = true;
            txtIsiCatatan.Name = "txtIsiCatatan";
            txtIsiCatatan.PlaceholderText = "Tulis ide, kutipan, atau refleksi dari bacaanmu...";
            txtIsiCatatan.TabIndex = 3;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnSimpanCatatan);
            pnlButtons.Controls.Add(pnlBatal);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(22, 464);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Padding = new Padding(0, 14, 0, 0);
            pnlButtons.Size = new Size(328, 56);
            pnlButtons.TabIndex = 1;
            // 
            // btnSimpanCatatan
            // 
            btnSimpanCatatan.Dock = DockStyle.Fill;
            btnSimpanCatatan.Name = "btnSimpanCatatan";
            btnSimpanCatatan.TabIndex = 4;
            btnSimpanCatatan.Text = "Simpan Catatan";
            btnSimpanCatatan.Click += btnSimpanCatatan_Click;
            // 
            // pnlBatal
            // 
            pnlBatal.Controls.Add(btnBatalEdit);
            pnlBatal.Dock = DockStyle.Right;
            pnlBatal.Name = "pnlBatal";
            pnlBatal.Padding = new Padding(10, 0, 0, 0);
            pnlBatal.Size = new Size(120, 42);
            pnlBatal.TabIndex = 5;
            pnlBatal.Visible = false;
            // 
            // btnBatalEdit
            // 
            btnBatalEdit.Dock = DockStyle.Fill;
            btnBatalEdit.Name = "btnBatalEdit";
            btnBatalEdit.TabIndex = 0;
            btnBatalEdit.Text = "Batal";
            btnBatalEdit.Variant = ButtonVariant.Secondary;
            btnBatalEdit.Click += btnBatalEdit_Click;
            // 
            // pnlKanan
            // 
            pnlKanan.Controls.Add(pnlDaftar);
            pnlKanan.Dock = DockStyle.Fill;
            pnlKanan.Location = new Point(390, 8);
            pnlKanan.Name = "pnlKanan";
            pnlKanan.Size = new Size(500, 538);
            pnlKanan.TabIndex = 0;
            // 
            // pnlDaftar
            // 
            pnlDaftar.Controls.Add(dgvCatatan);
            pnlDaftar.Controls.Add(pnlDetailWrap);
            pnlDaftar.Controls.Add(pnlDaftarTop);
            pnlDaftar.Dock = DockStyle.Fill;
            pnlDaftar.Location = new Point(0, 0);
            pnlDaftar.Name = "pnlDaftar";
            pnlDaftar.Padding = new Padding(20, 14, 20, 18);
            pnlDaftar.Size = new Size(500, 538);
            pnlDaftar.TabIndex = 0;
            // 
            // dgvCatatan
            // 
            dgvCatatan.Columns.AddRange(new DataGridViewColumn[] { colId, colBuku, colKategori, colJudul, colIsi, colTanggal });
            dgvCatatan.Dock = DockStyle.Fill;
            dgvCatatan.Name = "dgvCatatan";
            dgvCatatan.TabIndex = 1;
            dgvCatatan.CellDoubleClick += dgvCatatan_CellDoubleClick;
            dgvCatatan.SelectionChanged += dgvCatatan_SelectionChanged;
            dgvCatatan.KeyDown += dgvCatatan_KeyDown;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.MinimumWidth = 8;
            colId.Name = "colId";
            colId.Visible = false;
            // 
            // colBuku
            // 
            colBuku.FillWeight = 22F;
            colBuku.HeaderText = "Buku";
            colBuku.MinimumWidth = 8;
            colBuku.Name = "colBuku";
            // 
            // colKategori
            // 
            colKategori.FillWeight = 16F;
            colKategori.HeaderText = "Kategori";
            colKategori.MinimumWidth = 8;
            colKategori.Name = "colKategori";
            // 
            // colJudul
            // 
            colJudul.FillWeight = 20F;
            colJudul.HeaderText = "Judul Catatan";
            colJudul.MinimumWidth = 8;
            colJudul.Name = "colJudul";
            // 
            // colIsi
            // 
            colIsi.FillWeight = 26F;
            colIsi.HeaderText = "Isi Catatan";
            colIsi.MinimumWidth = 8;
            colIsi.Name = "colIsi";
            // 
            // colTanggal
            // 
            colTanggal.FillWeight = 16F;
            colTanggal.HeaderText = "Tanggal";
            colTanggal.MinimumWidth = 8;
            colTanggal.Name = "colTanggal";
            // 
            // pnlDetailWrap
            // 
            pnlDetailWrap.Controls.Add(pnlDetail);
            pnlDetailWrap.Dock = DockStyle.Bottom;
            pnlDetailWrap.Location = new Point(20, 360);
            pnlDetailWrap.Name = "pnlDetailWrap";
            pnlDetailWrap.Padding = new Padding(0, 12, 0, 0);
            pnlDetailWrap.Size = new Size(460, 160);
            pnlDetailWrap.TabIndex = 2;
            // 
            // pnlDetail
            // 
            pnlDetail.Controls.Add(txtDetail);
            pnlDetail.Controls.Add(lblDetailJudul);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.FillColor = Color.FromArgb(251, 249, 245);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(14, 10, 14, 10);
            pnlDetail.TabIndex = 0;
            // 
            // txtDetail
            // 
            txtDetail.BackColor = Color.FromArgb(251, 249, 245);
            txtDetail.BorderStyle = BorderStyle.None;
            txtDetail.Dock = DockStyle.Fill;
            txtDetail.Font = new Font("Segoe UI", 9.75F);
            txtDetail.ForeColor = Color.FromArgb(35, 32, 29);
            txtDetail.Multiline = true;
            txtDetail.Name = "txtDetail";
            txtDetail.ReadOnly = true;
            txtDetail.ScrollBars = ScrollBars.Vertical;
            txtDetail.TabIndex = 1;
            txtDetail.TabStop = false;
            // 
            // lblDetailJudul
            // 
            lblDetailJudul.Dock = DockStyle.Top;
            lblDetailJudul.Font = new Font("Georgia", 11F, FontStyle.Bold);
            lblDetailJudul.ForeColor = Color.FromArgb(30, 77, 59);
            lblDetailJudul.Height = 28;
            lblDetailJudul.Name = "lblDetailJudul";
            lblDetailJudul.TabIndex = 0;
            lblDetailJudul.Text = "Pilih catatan untuk melihat isinya";
            lblDetailJudul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlDaftarTop
            // 
            pnlDaftarTop.Controls.Add(lblDaftar);
            pnlDaftarTop.Controls.Add(pnlDaftarAksi);
            pnlDaftarTop.Dock = DockStyle.Top;
            pnlDaftarTop.Location = new Point(20, 14);
            pnlDaftarTop.Name = "pnlDaftarTop";
            pnlDaftarTop.Padding = new Padding(0, 0, 0, 8);
            pnlDaftarTop.Size = new Size(460, 50);
            pnlDaftarTop.TabIndex = 0;
            // 
            // lblDaftar
            // 
            lblDaftar.Dock = DockStyle.Fill;
            lblDaftar.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblDaftar.ForeColor = Color.FromArgb(30, 77, 59);
            lblDaftar.Name = "lblDaftar";
            lblDaftar.TabIndex = 0;
            lblDaftar.Text = "Daftar Catatan";
            lblDaftar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlDaftarAksi
            // 
            pnlDaftarAksi.Controls.Add(btnUbahCatatan);
            pnlDaftarAksi.Controls.Add(btnHapusCatatan);
            pnlDaftarAksi.Dock = DockStyle.Right;
            pnlDaftarAksi.Name = "pnlDaftarAksi";
            pnlDaftarAksi.Size = new Size(210, 42);
            pnlDaftarAksi.TabIndex = 1;
            pnlDaftarAksi.WrapContents = false;
            // 
            // btnUbahCatatan
            // 
            btnUbahCatatan.Margin = new Padding(0, 0, 8, 0);
            btnUbahCatatan.Name = "btnUbahCatatan";
            btnUbahCatatan.Size = new Size(96, 34);
            btnUbahCatatan.TabIndex = 0;
            btnUbahCatatan.Text = "Ubah";
            btnUbahCatatan.Variant = ButtonVariant.Secondary;
            btnUbahCatatan.Click += btnUbahCatatan_Click;
            // 
            // btnHapusCatatan
            // 
            btnHapusCatatan.Margin = new Padding(0);
            btnHapusCatatan.Name = "btnHapusCatatan";
            btnHapusCatatan.Size = new Size(96, 34);
            btnHapusCatatan.TabIndex = 1;
            btnHapusCatatan.Text = "Hapus";
            btnHapusCatatan.Variant = ButtonVariant.Danger;
            btnHapusCatatan.Click += btnHapusCatatan_Click;
            // 
            // UC_Catatan
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(251, 249, 245);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "UC_Catatan";
            Padding = new Padding(28, 20, 28, 20);
            Size = new Size(946, 666);
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlKiri.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            tblForm.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            pnlBatal.ResumeLayout(false);
            pnlKanan.ResumeLayout(false);
            pnlDaftar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCatatan).EndInit();
            pnlDetailWrap.ResumeLayout(false);
            pnlDetail.ResumeLayout(false);
            pnlDetail.PerformLayout();
            pnlDaftarTop.ResumeLayout(false);
            pnlDaftarAksi.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label lblSub;
        private Panel pnlHeader;
        private Panel pnlBody;
        private Panel pnlKiri;
        private RoundedPanel pnlForm;
        private TableLayoutPanel tblForm;
        private Label lblKategori;
        private InputCombo cmbKategori;
        private Label lblBuku;
        private InputCombo cmbBuku;
        private Label lblJudulCatatan;
        private InputBox txtJudulCatatan;
        private Label lblIsiCatatan;
        private InputBox txtIsiCatatan;
        private Panel pnlButtons;
        private RoundedButton btnSimpanCatatan;
        private Panel pnlBatal;
        private RoundedButton btnBatalEdit;
        private Panel pnlKanan;
        private RoundedPanel pnlDaftar;
        private DataGridView dgvCatatan;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colBuku;
        private DataGridViewTextBoxColumn colKategori;
        private DataGridViewTextBoxColumn colJudul;
        private DataGridViewTextBoxColumn colIsi;
        private DataGridViewTextBoxColumn colTanggal;
        private Panel pnlDetailWrap;
        private RoundedPanel pnlDetail;
        private TextBox txtDetail;
        private Label lblDetailJudul;
        private Panel pnlDaftarTop;
        private Label lblDaftar;
        private FlowLayoutPanel pnlDaftarAksi;
        private RoundedButton btnUbahCatatan;
        private RoundedButton btnHapusCatatan;
    }
}
