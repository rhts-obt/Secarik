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
            pnlBody = new Panel();
            pnlKartuWrap = new Panel();
            pnlKartu = new RoundedPanel();
            tblTarget = new TableLayoutPanel();
            flowInput = new FlowLayoutPanel();
            lblTargetBuku = new Label();
            txtTargetBuku = new InputBox();
            btnSimpanTarget = new RoundedButton();
            lblProgres = new Label();
            progressBarTarget = new SlimProgress();
            lblPersen = new Label();
            lblSisa = new Label();
            pnlSelesaiWrap = new Panel();
            pnlSelesai = new RoundedPanel();
            dgvSelesai = new DataGridView();
            colJudul = new DataGridViewTextBoxColumn();
            colPenulis = new DataGridViewTextBoxColumn();
            colTanggal = new DataGridViewTextBoxColumn();
            lblKosong = new Label();
            lblSelesaiJudul = new Label();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlKartuWrap.SuspendLayout();
            pnlKartu.SuspendLayout();
            tblTarget.SuspendLayout();
            flowInput.SuspendLayout();
            pnlSelesaiWrap.SuspendLayout();
            pnlSelesai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSelesai).BeginInit();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.Dock = DockStyle.Top;
            lblJudul.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(35, 32, 29);
            lblJudul.Location = new Point(0, 0);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(890, 48);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Target Membaca Buku";
            lblJudul.TextAlign = ContentAlignment.MiddleLeft;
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
            lblSub.Text = "Tetapkan target tahunan; progres dihitung otomatis dari buku berstatus Selesai.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(lblJudul);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(28, 20);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(890, 80);
            pnlHeader.TabIndex = 1;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(pnlSelesaiWrap);
            pnlBody.Controls.Add(pnlKartuWrap);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(28, 100);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(0, 8, 0, 0);
            pnlBody.Size = new Size(890, 546);
            pnlBody.TabIndex = 0;
            // 
            // pnlKartuWrap
            // 
            pnlKartuWrap.Controls.Add(pnlKartu);
            pnlKartuWrap.Dock = DockStyle.Top;
            pnlKartuWrap.Location = new Point(0, 8);
            pnlKartuWrap.Name = "pnlKartuWrap";
            pnlKartuWrap.Size = new Size(890, 250);
            pnlKartuWrap.TabIndex = 1;
            // 
            // pnlKartu
            // 
            pnlKartu.Controls.Add(tblTarget);
            pnlKartu.Dock = DockStyle.Fill;
            pnlKartu.Name = "pnlKartu";
            pnlKartu.Padding = new Padding(26, 20, 26, 18);
            pnlKartu.TabIndex = 0;
            // 
            // tblTarget
            // 
            tblTarget.ColumnCount = 1;
            tblTarget.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTarget.Controls.Add(flowInput, 0, 0);
            tblTarget.Controls.Add(lblProgres, 0, 1);
            tblTarget.Controls.Add(progressBarTarget, 0, 2);
            tblTarget.Controls.Add(lblPersen, 0, 3);
            tblTarget.Controls.Add(lblSisa, 0, 4);
            tblTarget.Dock = DockStyle.Fill;
            tblTarget.Name = "tblTarget";
            tblTarget.RowCount = 5;
            tblTarget.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblTarget.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tblTarget.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tblTarget.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblTarget.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTarget.TabIndex = 0;
            // 
            // flowInput
            // 
            flowInput.Controls.Add(lblTargetBuku);
            flowInput.Controls.Add(txtTargetBuku);
            flowInput.Controls.Add(btnSimpanTarget);
            flowInput.Dock = DockStyle.Fill;
            flowInput.Margin = new Padding(0);
            flowInput.Name = "flowInput";
            flowInput.TabIndex = 0;
            flowInput.WrapContents = false;
            // 
            // lblTargetBuku
            // 
            lblTargetBuku.AutoSize = true;
            lblTargetBuku.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTargetBuku.ForeColor = Color.FromArgb(35, 32, 29);
            lblTargetBuku.Margin = new Padding(0, 10, 12, 0);
            lblTargetBuku.Name = "lblTargetBuku";
            lblTargetBuku.TabIndex = 0;
            lblTargetBuku.Text = "Target Jumlah Buku :";
            // 
            // txtTargetBuku
            // 
            txtTargetBuku.Margin = new Padding(0, 4, 12, 0);
            txtTargetBuku.MaxLength = 4;
            txtTargetBuku.Name = "txtTargetBuku";
            txtTargetBuku.PlaceholderText = "Mis. 12";
            txtTargetBuku.Size = new Size(150, 40);
            txtTargetBuku.TabIndex = 1;
            // 
            // btnSimpanTarget
            // 
            btnSimpanTarget.Margin = new Padding(0, 4, 0, 0);
            btnSimpanTarget.Name = "btnSimpanTarget";
            btnSimpanTarget.Size = new Size(130, 40);
            btnSimpanTarget.TabIndex = 2;
            btnSimpanTarget.Text = "Simpan";
            btnSimpanTarget.Click += btnSimpanTarget_Click;
            // 
            // lblProgres
            // 
            lblProgres.Dock = DockStyle.Fill;
            lblProgres.Font = new Font("Georgia", 12F, FontStyle.Bold);
            lblProgres.ForeColor = Color.FromArgb(30, 77, 59);
            lblProgres.Margin = new Padding(0);
            lblProgres.Name = "lblProgres";
            lblProgres.TabIndex = 1;
            lblProgres.Text = "Progres Pencapaian:";
            lblProgres.TextAlign = ContentAlignment.BottomLeft;
            // 
            // progressBarTarget
            // 
            progressBarTarget.Dock = DockStyle.Fill;
            progressBarTarget.Margin = new Padding(0);
            progressBarTarget.Name = "progressBarTarget";
            progressBarTarget.TabIndex = 2;
            // 
            // lblPersen
            // 
            lblPersen.Dock = DockStyle.Fill;
            lblPersen.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPersen.ForeColor = Color.FromArgb(35, 32, 29);
            lblPersen.Margin = new Padding(0);
            lblPersen.Name = "lblPersen";
            lblPersen.TabIndex = 3;
            lblPersen.Text = "0/0 Buku (0%)";
            lblPersen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSisa
            // 
            lblSisa.Dock = DockStyle.Fill;
            lblSisa.Font = new Font("Segoe UI", 9.75F);
            lblSisa.ForeColor = Color.FromArgb(110, 103, 95);
            lblSisa.Margin = new Padding(0);
            lblSisa.Name = "lblSisa";
            lblSisa.TabIndex = 4;
            lblSisa.Text = "Atur target tahunanmu untuk mulai melacak progres.";
            // 
            // pnlSelesaiWrap
            // 
            pnlSelesaiWrap.Controls.Add(pnlSelesai);
            pnlSelesaiWrap.Dock = DockStyle.Fill;
            pnlSelesaiWrap.Name = "pnlSelesaiWrap";
            pnlSelesaiWrap.Padding = new Padding(0, 20, 0, 0);
            pnlSelesaiWrap.TabIndex = 0;
            // 
            // pnlSelesai
            // 
            pnlSelesai.Controls.Add(dgvSelesai);
            pnlSelesai.Controls.Add(lblKosong);
            pnlSelesai.Controls.Add(lblSelesaiJudul);
            pnlSelesai.Dock = DockStyle.Fill;
            pnlSelesai.Name = "pnlSelesai";
            pnlSelesai.Padding = new Padding(20, 16, 20, 16);
            pnlSelesai.TabIndex = 0;
            // 
            // dgvSelesai
            // 
            dgvSelesai.Columns.AddRange(new DataGridViewColumn[] { colJudul, colPenulis, colTanggal });
            dgvSelesai.Dock = DockStyle.Fill;
            dgvSelesai.Name = "dgvSelesai";
            dgvSelesai.TabIndex = 1;
            // 
            // colJudul
            // 
            colJudul.FillWeight = 50F;
            colJudul.HeaderText = "Judul Buku";
            colJudul.MinimumWidth = 8;
            colJudul.Name = "colJudul";
            // 
            // colPenulis
            // 
            colPenulis.FillWeight = 30F;
            colPenulis.HeaderText = "Penulis";
            colPenulis.MinimumWidth = 8;
            colPenulis.Name = "colPenulis";
            // 
            // colTanggal
            // 
            colTanggal.FillWeight = 20F;
            colTanggal.HeaderText = "Selesai Pada";
            colTanggal.MinimumWidth = 8;
            colTanggal.Name = "colTanggal";
            // 
            // lblKosong
            // 
            lblKosong.Dock = DockStyle.Fill;
            lblKosong.Font = new Font("Segoe UI", 10.5F);
            lblKosong.ForeColor = Color.FromArgb(110, 103, 95);
            lblKosong.Name = "lblKosong";
            lblKosong.TabIndex = 2;
            lblKosong.Text = "Belum ada buku yang selesai dibaca tahun ini.\r\nUbah status buku menjadi \"Selesai\" di tab Koleksi Buku.";
            lblKosong.TextAlign = ContentAlignment.MiddleCenter;
            lblKosong.Visible = false;
            // 
            // lblSelesaiJudul
            // 
            lblSelesaiJudul.Dock = DockStyle.Top;
            lblSelesaiJudul.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblSelesaiJudul.ForeColor = Color.FromArgb(30, 77, 59);
            lblSelesaiJudul.Height = 36;
            lblSelesaiJudul.Name = "lblSelesaiJudul";
            lblSelesaiJudul.TabIndex = 0;
            lblSelesaiJudul.Text = "Buku yang Sudah Selesai Dibaca";
            lblSelesaiJudul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UC_Target
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(251, 249, 245);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Name = "UC_Target";
            Padding = new Padding(28, 20, 28, 20);
            Size = new Size(946, 666);
            Load += UC_Target_Load;
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlKartuWrap.ResumeLayout(false);
            pnlKartu.ResumeLayout(false);
            tblTarget.ResumeLayout(false);
            flowInput.ResumeLayout(false);
            flowInput.PerformLayout();
            pnlSelesaiWrap.ResumeLayout(false);
            pnlSelesai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSelesai).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblJudul;
        private Label lblSub;
        private Panel pnlHeader;
        private Panel pnlBody;
        private Panel pnlKartuWrap;
        private RoundedPanel pnlKartu;
        private TableLayoutPanel tblTarget;
        private FlowLayoutPanel flowInput;
        private Label lblTargetBuku;
        private InputBox txtTargetBuku;
        private RoundedButton btnSimpanTarget;
        private Label lblProgres;
        private SlimProgress progressBarTarget;
        private Label lblPersen;
        private Label lblSisa;
        private Panel pnlSelesaiWrap;
        private RoundedPanel pnlSelesai;
        private DataGridView dgvSelesai;
        private DataGridViewTextBoxColumn colJudul;
        private DataGridViewTextBoxColumn colPenulis;
        private DataGridViewTextBoxColumn colTanggal;
        private Label lblKosong;
        private Label lblSelesaiJudul;
    }
}
