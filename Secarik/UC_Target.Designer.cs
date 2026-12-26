namespace AppPerpustakaan
{
    partial class UC_Target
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
            lblJudul = new Label();
            lblSub = new Label();
            pnlHeader = new Panel();
            tblTop = new TableLayoutPanel();
            pnlKartu = new RoundedPanel();
            lblProgres = new Label();
            ringTarget = new RingProgress();
            lblPersen = new Label();
            lblSisa = new Label();
            progressBarTarget = new SlimProgress();
            pnlFormCard = new RoundedPanel();
            lblFormHeading = new Label();
            lblTargetBuku = new Label();
            txtTargetBuku = new InputBox();
            lblPace = new Label();
            btnSimpanTarget = new RoundedButton();
            pnlSelesai = new RoundedPanel();
            lblSelesaiJudul = new Label();
            dgvSelesai = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colJudul = new DataGridViewTextBoxColumn();
            colTanggal = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colBuka = new DataGridViewTextBoxColumn();
            lblKosong = new Label();
            pnlHeader.SuspendLayout();
            tblTop.SuspendLayout();
            pnlKartu.SuspendLayout();
            pnlFormCard.SuspendLayout();
            pnlSelesai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSelesai).BeginInit();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.Dock = DockStyle.Top;
            lblJudul.Font = new Font("Georgia", 22.5F);
            lblJudul.ForeColor = Color.FromArgb(37, 44, 38);
            lblJudul.Location = new Point(0, 0);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(1208, 40);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Target membaca";
            lblJudul.TextAlign = ContentAlignment.MiddleLeft;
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
            lblSub.Text = "Pantau perjalanan membacamu sepanjang tahun.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(lblJudul);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(36, 18);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(0, 0, 0, 12);
            pnlHeader.Size = new Size(1208, 76);
            pnlHeader.TabIndex = 0;
            // 
            // tblTop
            // 
            tblTop.ColumnCount = 2;
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tblTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tblTop.Controls.Add(pnlKartu, 0, 0);
            tblTop.Controls.Add(pnlFormCard, 1, 0);
            tblTop.Dock = DockStyle.Top;
            tblTop.Location = new Point(36, 94);
            tblTop.Name = "tblTop";
            tblTop.Padding = new Padding(0, 0, 0, 16);
            tblTop.RowCount = 1;
            tblTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTop.Size = new Size(1208, 254);
            tblTop.TabIndex = 1;
            // 
            // pnlKartu
            // 
            pnlKartu.Controls.Add(progressBarTarget);
            pnlKartu.Controls.Add(lblSisa);
            pnlKartu.Controls.Add(lblPersen);
            pnlKartu.Controls.Add(ringTarget);
            pnlKartu.Controls.Add(lblProgres);
            pnlKartu.Dock = DockStyle.Fill;
            pnlKartu.FillColor = Color.FromArgb(255, 254, 250);
            pnlKartu.Location = new Point(0, 0);
            pnlKartu.Margin = new Padding(0, 0, 8, 0);
            pnlKartu.Name = "pnlKartu";
            pnlKartu.Radius = 16;
            pnlKartu.Size = new Size(656, 238);
            pnlKartu.TabIndex = 0;
            pnlKartu.Resize += pnlKartu_Resize;
            // 
            // lblProgres
            // 
            lblProgres.AutoSize = true;
            lblProgres.BackColor = Color.FromArgb(255, 254, 250);
            lblProgres.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblProgres.ForeColor = Color.FromArgb(37, 44, 38);
            lblProgres.Location = new Point(26, 20);
            lblProgres.Name = "lblProgres";
            lblProgres.TabIndex = 0;
            lblProgres.Text = "Target tahunan";
            // 
            // ringTarget
            // 
            ringTarget.BackColor = Color.FromArgb(255, 254, 250);
            ringTarget.Location = new Point(44, 64);
            ringTarget.Name = "ringTarget";
            ringTarget.Size = new Size(146, 146);
            ringTarget.TabIndex = 1;
            ringTarget.Thickness = 11;
            // 
            // lblPersen
            // 
            lblPersen.AutoEllipsis = true;
            lblPersen.BackColor = Color.FromArgb(255, 254, 250);
            lblPersen.Font = new Font("Georgia", 21F);
            lblPersen.ForeColor = Color.FromArgb(33, 78, 60);
            lblPersen.Location = new Point(222, 82);
            lblPersen.Name = "lblPersen";
            lblPersen.Size = new Size(400, 38);
            lblPersen.TabIndex = 2;
            lblPersen.Text = "0 dari 0 buku";
            lblPersen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSisa
            // 
            lblSisa.AutoEllipsis = true;
            lblSisa.BackColor = Color.FromArgb(255, 254, 250);
            lblSisa.Font = new Font("Segoe UI", 10F);
            lblSisa.ForeColor = Color.FromArgb(104, 116, 106);
            lblSisa.Location = new Point(224, 124);
            lblSisa.Name = "lblSisa";
            lblSisa.Size = new Size(400, 26);
            lblSisa.TabIndex = 3;
            lblSisa.Text = "Atur target tahunanmu untuk mulai melacak progres.";
            lblSisa.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressBarTarget
            // 
            progressBarTarget.BackColor = Color.FromArgb(255, 254, 250);
            progressBarTarget.Location = new Point(224, 162);
            progressBarTarget.Name = "progressBarTarget";
            progressBarTarget.Size = new Size(340, 18);
            progressBarTarget.TabIndex = 4;
            // 
            // pnlFormCard
            // 
            pnlFormCard.Controls.Add(btnSimpanTarget);
            pnlFormCard.Controls.Add(lblPace);
            pnlFormCard.Controls.Add(txtTargetBuku);
            pnlFormCard.Controls.Add(lblTargetBuku);
            pnlFormCard.Controls.Add(lblFormHeading);
            pnlFormCard.Dock = DockStyle.Fill;
            pnlFormCard.FillColor = Color.FromArgb(255, 254, 250);
            pnlFormCard.Location = new Point(672, 0);
            pnlFormCard.Margin = new Padding(8, 0, 0, 0);
            pnlFormCard.Name = "pnlFormCard";
            pnlFormCard.Radius = 16;
            pnlFormCard.Size = new Size(536, 238);
            pnlFormCard.TabIndex = 1;
            pnlFormCard.Resize += pnlFormCard_Resize;
            // 
            // lblFormHeading
            // 
            lblFormHeading.AutoSize = true;
            lblFormHeading.BackColor = Color.FromArgb(255, 254, 250);
            lblFormHeading.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblFormHeading.ForeColor = Color.FromArgb(37, 44, 38);
            lblFormHeading.Location = new Point(26, 20);
            lblFormHeading.Name = "lblFormHeading";
            lblFormHeading.TabIndex = 0;
            lblFormHeading.Text = "Atur target";
            // 
            // lblTargetBuku
            // 
            lblTargetBuku.AutoSize = true;
            lblTargetBuku.BackColor = Color.FromArgb(255, 254, 250);
            lblTargetBuku.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTargetBuku.ForeColor = Color.FromArgb(37, 44, 38);
            lblTargetBuku.Location = new Point(26, 58);
            lblTargetBuku.Name = "lblTargetBuku";
            lblTargetBuku.TabIndex = 1;
            lblTargetBuku.Text = "Jumlah buku tahun ini";
            // 
            // txtTargetBuku
            // 
            txtTargetBuku.Location = new Point(26, 84);
            txtTargetBuku.MaxLength = 4;
            txtTargetBuku.Name = "txtTargetBuku";
            txtTargetBuku.PlaceholderText = "Mis. 12";
            txtTargetBuku.ShowNumericStepper = true;
            txtTargetBuku.Size = new Size(484, 42);
            txtTargetBuku.TabIndex = 2;
            // 
            // lblPace
            // 
            lblPace.AutoEllipsis = true;
            lblPace.BackColor = Color.FromArgb(255, 254, 250);
            lblPace.Font = new Font("Segoe UI", 9.5F);
            lblPace.ForeColor = Color.FromArgb(104, 116, 106);
            lblPace.Location = new Point(26, 136);
            lblPace.Name = "lblPace";
            lblPace.Size = new Size(484, 24);
            lblPace.TabIndex = 3;
            lblPace.Text = "Saran bulan ini   ·   Atur target 1–1000 buku";
            lblPace.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSimpanTarget
            // 
            btnSimpanTarget.Icon = IconKind.Check;
            btnSimpanTarget.Location = new Point(26, 174);
            btnSimpanTarget.Name = "btnSimpanTarget";
            btnSimpanTarget.Radius = 10;
            btnSimpanTarget.Size = new Size(484, 42);
            btnSimpanTarget.TabIndex = 4;
            btnSimpanTarget.Text = "Simpan target";
            btnSimpanTarget.Click += btnSimpanTarget_Click;
            // 
            // pnlSelesai
            // 
            pnlSelesai.Controls.Add(dgvSelesai);
            pnlSelesai.Controls.Add(lblKosong);
            pnlSelesai.Controls.Add(lblSelesaiJudul);
            pnlSelesai.Dock = DockStyle.Fill;
            pnlSelesai.FillColor = Color.FromArgb(255, 254, 250);
            pnlSelesai.Location = new Point(36, 348);
            pnlSelesai.Name = "pnlSelesai";
            pnlSelesai.Padding = new Padding(24, 16, 24, 16);
            pnlSelesai.Radius = 16;
            pnlSelesai.Size = new Size(1208, 316);
            pnlSelesai.TabIndex = 2;
            // 
            // lblSelesaiJudul
            // 
            lblSelesaiJudul.Dock = DockStyle.Top;
            lblSelesaiJudul.Font = new Font("Segoe UI Semibold", 13.5F, FontStyle.Bold);
            lblSelesaiJudul.ForeColor = Color.FromArgb(37, 44, 38);
            lblSelesaiJudul.Height = 38;
            lblSelesaiJudul.Location = new Point(24, 16);
            lblSelesaiJudul.Name = "lblSelesaiJudul";
            lblSelesaiJudul.TabIndex = 0;
            lblSelesaiJudul.Text = "Buku selesai tahun ini";
            lblSelesaiJudul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvSelesai
            // 
            dgvSelesai.Columns.AddRange(new DataGridViewColumn[] { colId, colJudul, colTanggal, colStatus, colBuka });
            dgvSelesai.Dock = DockStyle.Fill;
            dgvSelesai.Location = new Point(24, 54);
            dgvSelesai.Name = "dgvSelesai";
            dgvSelesai.TabIndex = 1;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.Name = "colId";
            colId.Visible = false;
            // 
            // colJudul
            // 
            colJudul.FillWeight = 56F;
            colJudul.HeaderText = "Judul buku";
            colJudul.Name = "colJudul";
            // 
            // colTanggal
            // 
            colTanggal.FillWeight = 20F;
            colTanggal.HeaderText = "Tanggal selesai";
            colTanggal.Name = "colTanggal";
            // 
            // colStatus
            // 
            colStatus.FillWeight = 16F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            // 
            // colBuka
            // 
            colBuka.FillWeight = 8F;
            colBuka.HeaderText = "";
            colBuka.Name = "colBuka";
            // 
            // lblKosong
            // 
            lblKosong.Dock = DockStyle.Fill;
            lblKosong.Font = new Font("Segoe UI", 10F);
            lblKosong.ForeColor = Color.FromArgb(104, 116, 106);
            lblKosong.Location = new Point(24, 54);
            lblKosong.Name = "lblKosong";
            lblKosong.Size = new Size(1160, 246);
            lblKosong.TabIndex = 2;
            lblKosong.Text = "Belum ada buku yang selesai dibaca tahun ini.\r\nTandai buku menjadi \"Selesai\" di halaman Koleksi.";
            lblKosong.TextAlign = ContentAlignment.MiddleCenter;
            lblKosong.Visible = false;
            // 
            // UC_Target
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            Controls.Add(pnlSelesai);
            Controls.Add(tblTop);
            Controls.Add(pnlHeader);
            Name = "UC_Target";
            Padding = new Padding(36, 18, 36, 18);
            Size = new Size(1280, 682);
            Load += UC_Target_Load;
            pnlHeader.ResumeLayout(false);
            tblTop.ResumeLayout(false);
            pnlKartu.ResumeLayout(false);
            pnlKartu.PerformLayout();
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            pnlSelesai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSelesai).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblJudul;
        private Label lblSub;
        private Panel pnlHeader;
        private TableLayoutPanel tblTop;
        private RoundedPanel pnlKartu;
        private Label lblProgres;
        private RingProgress ringTarget;
        private Label lblPersen;
        private Label lblSisa;
        private SlimProgress progressBarTarget;
        private RoundedPanel pnlFormCard;
        private Label lblFormHeading;
        private Label lblTargetBuku;
        private InputBox txtTargetBuku;
        private Label lblPace;
        private RoundedButton btnSimpanTarget;
        private RoundedPanel pnlSelesai;
        private Label lblSelesaiJudul;
        private DataGridView dgvSelesai;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colJudul;
        private DataGridViewTextBoxColumn colTanggal;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colBuka;
        private Label lblKosong;
    }
}
