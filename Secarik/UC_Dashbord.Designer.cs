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
            tipBeranda = new ToolTip(components);
            pnlMain = new Panel();
            pnlHeader = new Panel();
            pnlHeaderLeft = new Panel();
            label1 = new Label();
            lblSub = new Label();
            pnlHeaderRight = new Panel();
            btnCatatCepatHeader = new RoundedButton();
            btnTambahBuku = new RoundedButton();
            tblTopHero = new TableLayoutPanel();
            pnlHero = new RoundedPanel();
            btnBukaBukuHero = new RoundedButton();
            pnlTargetCard = new RoundedPanel();
            ringTarget = new RingProgress();
            lblTargetHeading = new Label();
            lblTargetAngka = new Label();
            lblTargetSisa = new Label();
            btnLihatProgres = new RoundedButton();
            tblCards = new TableLayoutPanel();
            cardTotal = new StatCard();
            cardSedang = new StatCard();
            cardSelesai = new StatCard();
            cardCatatan = new StatCard();
            tblBottom = new TableLayoutPanel();
            pnlRecent = new RoundedPanel();
            pnlRecentTop = new Panel();
            lblRecent = new Label();
            btnSemuaBuku = new RoundedButton();
            lstRecentBooks = new ListBox();
            lblKosong = new Label();
            pnlNotesCard = new RoundedPanel();
            pnlNotesTop = new Panel();
            lblNotesTitle = new Label();
            btnTulisCatatan = new RoundedButton();
            lstRecentNotes = new ListBox();
            lblCatatanKosong = new Label();
            pnlMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlHeaderLeft.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            tblTopHero.SuspendLayout();
            pnlHero.SuspendLayout();
            pnlTargetCard.SuspendLayout();
            tblCards.SuspendLayout();
            tblBottom.SuspendLayout();
            pnlRecent.SuspendLayout();
            pnlRecentTop.SuspendLayout();
            pnlNotesCard.SuspendLayout();
            pnlNotesTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(243, 241, 235);
            pnlMain.Controls.Add(tblBottom);
            pnlMain.Controls.Add(tblCards);
            pnlMain.Controls.Add(tblTopHero);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(36, 18);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1208, 650);
            pnlMain.TabIndex = 0;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(pnlHeaderLeft);
            pnlHeader.Controls.Add(pnlHeaderRight);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(0, 0, 0, 12);
            pnlHeader.Size = new Size(1208, 76);
            pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderLeft
            // 
            pnlHeaderLeft.Controls.Add(lblSub);
            pnlHeaderLeft.Controls.Add(label1);
            pnlHeaderLeft.Dock = DockStyle.Fill;
            pnlHeaderLeft.Location = new Point(0, 0);
            pnlHeaderLeft.Name = "pnlHeaderLeft";
            pnlHeaderLeft.Size = new Size(1038, 64);
            pnlHeaderLeft.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoEllipsis = true;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Georgia", 22.5F);
            label1.ForeColor = Color.FromArgb(37, 44, 38);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1038, 40);
            label1.TabIndex = 0;
            label1.Text = "Selamat datang.";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSub
            // 
            lblSub.Dock = DockStyle.Top;
            lblSub.Font = new Font("Segoe UI", 9.75F);
            lblSub.ForeColor = Color.FromArgb(104, 116, 106);
            lblSub.Location = new Point(0, 40);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(1038, 24);
            lblSub.TabIndex = 1;
            lblSub.Text = "Ringkasan koleksi buku dan aktivitas membacamu.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.Controls.Add(btnTambahBuku);
            pnlHeaderRight.Controls.Add(btnCatatCepatHeader);
            pnlHeaderRight.Dock = DockStyle.Right;
            pnlHeaderRight.Location = new Point(880, 0);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Padding = new Padding(0, 10, 0, 0);
            pnlHeaderRight.Size = new Size(328, 64);
            pnlHeaderRight.TabIndex = 1;
            // 
            // btnCatatCepatHeader
            // 
            btnCatatCepatHeader.AccessibleName = "Catat Cepat";
            btnCatatCepatHeader.Icon = IconKind.NoteEdit;
            btnCatatCepatHeader.Location = new Point(0, 10);
            btnCatatCepatHeader.Name = "btnCatatCepatHeader";
            btnCatatCepatHeader.Radius = 11;
            btnCatatCepatHeader.Size = new Size(148, 42);
            btnCatatCepatHeader.TabIndex = 0;
            btnCatatCepatHeader.Text = "Catat Cepat";
            btnCatatCepatHeader.Variant = ButtonVariant.Secondary;
            btnCatatCepatHeader.Click += btnCatatCepatHeader_Click;
            // 
            // btnTambahBuku
            // 
            btnTambahBuku.AccessibleName = "Tambah buku";
            btnTambahBuku.Icon = IconKind.Plus;
            btnTambahBuku.Location = new Point(158, 10);
            btnTambahBuku.Name = "btnTambahBuku";
            btnTambahBuku.Radius = 11;
            btnTambahBuku.Size = new Size(170, 42);
            btnTambahBuku.TabIndex = 1;
            btnTambahBuku.Text = "Tambah buku";
            btnTambahBuku.Click += btnTambahBuku_Click;
            // 
            // tblTopHero
            // 
            tblTopHero.ColumnCount = 2;
            tblTopHero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblTopHero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblTopHero.Controls.Add(pnlHero, 0, 0);
            tblTopHero.Controls.Add(pnlTargetCard, 1, 0);
            tblTopHero.Dock = DockStyle.Top;
            tblTopHero.Location = new Point(0, 76);
            tblTopHero.Name = "tblTopHero";
            tblTopHero.Padding = new Padding(0, 0, 0, 14);
            tblTopHero.RowCount = 1;
            tblTopHero.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTopHero.Size = new Size(1208, 206);
            tblTopHero.TabIndex = 1;
            // 
            // pnlHero
            // 
            pnlHero.BorderColor = Color.Transparent;
            pnlHero.Controls.Add(btnBukaBukuHero);
            pnlHero.Dock = DockStyle.Fill;
            pnlHero.FillColor = Color.FromArgb(33, 78, 60);
            pnlHero.Location = new Point(0, 0);
            pnlHero.Margin = new Padding(0, 0, 8, 0);
            pnlHero.Name = "pnlHero";
            pnlHero.Radius = 18;
            pnlHero.Size = new Size(716, 192);
            pnlHero.TabIndex = 0;
            pnlHero.Paint += pnlHero_Paint;
            pnlHero.Resize += pnlHero_Resize;
            // 
            // btnBukaBukuHero
            // 
            btnBukaBukuHero.Icon = IconKind.ArrowRight;
            btnBukaBukuHero.Location = new Point(28, 132);
            btnBukaBukuHero.Name = "btnBukaBukuHero";
            btnBukaBukuHero.Radius = 11;
            btnBukaBukuHero.Size = new Size(148, 40);
            btnBukaBukuHero.TabIndex = 0;
            btnBukaBukuHero.Text = "Buka buku";
            btnBukaBukuHero.Variant = ButtonVariant.Cream;
            btnBukaBukuHero.Click += btnBukaBukuHero_Click;
            // 
            // pnlTargetCard
            // 
            pnlTargetCard.Controls.Add(btnLihatProgres);
            pnlTargetCard.Controls.Add(lblTargetSisa);
            pnlTargetCard.Controls.Add(lblTargetAngka);
            pnlTargetCard.Controls.Add(ringTarget);
            pnlTargetCard.Controls.Add(lblTargetHeading);
            pnlTargetCard.Dock = DockStyle.Fill;
            pnlTargetCard.FillColor = Color.FromArgb(255, 254, 250);
            pnlTargetCard.Location = new Point(732, 0);
            pnlTargetCard.Margin = new Padding(8, 0, 0, 0);
            pnlTargetCard.Name = "pnlTargetCard";
            pnlTargetCard.Radius = 18;
            pnlTargetCard.Size = new Size(476, 192);
            pnlTargetCard.TabIndex = 1;
            pnlTargetCard.Paint += pnlTargetCard_Paint;
            pnlTargetCard.Resize += pnlTargetCard_Resize;
            // 
            // lblTargetHeading
            // 
            lblTargetHeading.AutoSize = true;
            lblTargetHeading.BackColor = Color.FromArgb(255, 254, 250);
            lblTargetHeading.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTargetHeading.ForeColor = Color.FromArgb(37, 44, 38);
            lblTargetHeading.Location = new Point(22, 18);
            lblTargetHeading.Name = "lblTargetHeading";
            lblTargetHeading.TabIndex = 0;
            lblTargetHeading.Text = "Target membaca";
            // 
            // ringTarget
            // 
            ringTarget.BackColor = Color.FromArgb(255, 254, 250);
            ringTarget.Location = new Point(36, 56);
            ringTarget.Name = "ringTarget";
            ringTarget.Size = new Size(112, 112);
            ringTarget.TabIndex = 1;
            ringTarget.Thickness = 10;
            // 
            // lblTargetAngka
            // 
            lblTargetAngka.AutoEllipsis = true;
            lblTargetAngka.BackColor = Color.FromArgb(255, 254, 250);
            lblTargetAngka.Font = new Font("Georgia", 18.5F);
            lblTargetAngka.ForeColor = Color.FromArgb(37, 44, 38);
            lblTargetAngka.Location = new Point(170, 64);
            lblTargetAngka.Name = "lblTargetAngka";
            lblTargetAngka.Size = new Size(280, 34);
            lblTargetAngka.TabIndex = 2;
            lblTargetAngka.Text = "0 / 0 buku";
            lblTargetAngka.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTargetSisa
            // 
            lblTargetSisa.AutoEllipsis = true;
            lblTargetSisa.BackColor = Color.FromArgb(255, 254, 250);
            lblTargetSisa.Font = new Font("Segoe UI", 9.25F);
            lblTargetSisa.ForeColor = Color.FromArgb(104, 116, 106);
            lblTargetSisa.Location = new Point(170, 100);
            lblTargetSisa.Name = "lblTargetSisa";
            lblTargetSisa.Size = new Size(285, 24);
            lblTargetSisa.TabIndex = 3;
            lblTargetSisa.Text = "Target belum diatur";
            lblTargetSisa.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLihatProgres
            // 
            btnLihatProgres.Icon = IconKind.ArrowRight;
            btnLihatProgres.IconRight = true;
            btnLihatProgres.Location = new Point(164, 130);
            btnLihatProgres.Name = "btnLihatProgres";
            btnLihatProgres.Radius = 8;
            btnLihatProgres.Size = new Size(136, 34);
            btnLihatProgres.TabIndex = 4;
            btnLihatProgres.Text = "Lihat progres";
            btnLihatProgres.Variant = ButtonVariant.Ghost;
            btnLihatProgres.Click += btnLihatProgres_Click;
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
            tblCards.Location = new Point(0, 282);
            tblCards.Name = "tblCards";
            tblCards.Padding = new Padding(0, 0, 0, 14);
            tblCards.RowCount = 1;
            tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblCards.Size = new Size(1208, 100);
            tblCards.TabIndex = 2;
            // 
            // cardTotal
            // 
            cardTotal.Dock = DockStyle.Fill;
            cardTotal.Icon = IconKind.Bookshelf;
            cardTotal.IconBackColor = Color.FromArgb(229, 238, 229);
            cardTotal.IconForeColor = Color.FromArgb(33, 78, 60);
            cardTotal.Margin = new Padding(0, 0, 12, 0);
            cardTotal.Name = "cardTotal";
            cardTotal.Title = "Total buku";
            cardTotal.ValueText = "0";
            // 
            // cardSedang
            // 
            cardSedang.Dock = DockStyle.Fill;
            cardSedang.Icon = IconKind.OpenBook;
            cardSedang.IconBackColor = Color.FromArgb(247, 235, 226);
            cardSedang.IconForeColor = Color.FromArgb(169, 81, 53);
            cardSedang.Margin = new Padding(4, 0, 8, 0);
            cardSedang.Name = "cardSedang";
            cardSedang.Title = "Sedang dibaca";
            cardSedang.ValueText = "0";
            // 
            // cardSelesai
            // 
            cardSelesai.Dock = DockStyle.Fill;
            cardSelesai.Icon = IconKind.CheckCircle;
            cardSelesai.IconBackColor = Color.FromArgb(229, 238, 229);
            cardSelesai.IconForeColor = Color.FromArgb(33, 78, 60);
            cardSelesai.Margin = new Padding(8, 0, 4, 0);
            cardSelesai.Name = "cardSelesai";
            cardSelesai.Title = "Buku selesai";
            cardSelesai.ValueText = "0";
            // 
            // cardCatatan
            // 
            cardCatatan.Dock = DockStyle.Fill;
            cardCatatan.Icon = IconKind.NoteEdit;
            cardCatatan.IconBackColor = Color.FromArgb(231, 237, 240);
            cardCatatan.IconForeColor = Color.FromArgb(82, 107, 120);
            cardCatatan.Margin = new Padding(12, 0, 0, 0);
            cardCatatan.Name = "cardCatatan";
            cardCatatan.Title = "Catatan";
            cardCatatan.ValueText = "0";
            // 
            // tblBottom
            // 
            tblBottom.ColumnCount = 2;
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tblBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tblBottom.Controls.Add(pnlRecent, 0, 0);
            tblBottom.Controls.Add(pnlNotesCard, 1, 0);
            tblBottom.Dock = DockStyle.Fill;
            tblBottom.Location = new Point(0, 382);
            tblBottom.Name = "tblBottom";
            tblBottom.RowCount = 1;
            tblBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblBottom.Size = new Size(1208, 268);
            tblBottom.TabIndex = 3;
            // 
            // pnlRecent
            // 
            pnlRecent.Controls.Add(lstRecentBooks);
            pnlRecent.Controls.Add(lblKosong);
            pnlRecent.Controls.Add(pnlRecentTop);
            pnlRecent.Dock = DockStyle.Fill;
            pnlRecent.FillColor = Color.FromArgb(255, 254, 250);
            pnlRecent.Location = new Point(0, 0);
            pnlRecent.Margin = new Padding(0, 0, 8, 0);
            pnlRecent.Name = "pnlRecent";
            pnlRecent.Padding = new Padding(22, 14, 22, 14);
            pnlRecent.Radius = 16;
            pnlRecent.Size = new Size(692, 268);
            pnlRecent.TabIndex = 0;
            // 
            // pnlRecentTop
            // 
            pnlRecentTop.BackColor = Color.FromArgb(255, 254, 250);
            pnlRecentTop.Controls.Add(lblRecent);
            pnlRecentTop.Controls.Add(btnSemuaBuku);
            pnlRecentTop.Dock = DockStyle.Top;
            pnlRecentTop.Location = new Point(22, 14);
            pnlRecentTop.Name = "pnlRecentTop";
            pnlRecentTop.Size = new Size(648, 36);
            pnlRecentTop.TabIndex = 0;
            // 
            // lblRecent
            // 
            lblRecent.Dock = DockStyle.Fill;
            lblRecent.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblRecent.ForeColor = Color.FromArgb(37, 44, 38);
            lblRecent.Location = new Point(0, 0);
            lblRecent.Name = "lblRecent";
            lblRecent.Size = new Size(520, 36);
            lblRecent.TabIndex = 0;
            lblRecent.Text = "Koleksi terbaru";
            lblRecent.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnSemuaBuku
            // 
            btnSemuaBuku.Dock = DockStyle.Right;
            btnSemuaBuku.Icon = IconKind.ArrowRight;
            btnSemuaBuku.IconRight = true;
            btnSemuaBuku.Location = new Point(520, 0);
            btnSemuaBuku.Name = "btnSemuaBuku";
            btnSemuaBuku.Radius = 8;
            btnSemuaBuku.Size = new Size(128, 36);
            btnSemuaBuku.TabIndex = 1;
            btnSemuaBuku.Text = "Semua buku";
            btnSemuaBuku.Variant = ButtonVariant.Ghost;
            btnSemuaBuku.Click += btnSemuaBuku_Click;
            // 
            // lstRecentBooks
            // 
            lstRecentBooks.BackColor = Color.FromArgb(255, 254, 250);
            lstRecentBooks.BorderStyle = BorderStyle.None;
            lstRecentBooks.Cursor = Cursors.Hand;
            lstRecentBooks.Dock = DockStyle.Fill;
            lstRecentBooks.DrawMode = DrawMode.OwnerDrawFixed;
            lstRecentBooks.IntegralHeight = false;
            lstRecentBooks.ItemHeight = 56;
            lstRecentBooks.Location = new Point(22, 50);
            lstRecentBooks.Name = "lstRecentBooks";
            lstRecentBooks.Size = new Size(648, 204);
            lstRecentBooks.TabIndex = 1;
            // 
            // lblKosong
            // 
            lblKosong.Dock = DockStyle.Fill;
            lblKosong.Font = new Font("Segoe UI", 9.75F);
            lblKosong.ForeColor = Color.FromArgb(104, 116, 106);
            lblKosong.Location = new Point(22, 50);
            lblKosong.Name = "lblKosong";
            lblKosong.Size = new Size(648, 204);
            lblKosong.TabIndex = 2;
            lblKosong.Text = "Belum ada buku di perpustakaanmu.\r\nKlik \"+ Tambah buku\" untuk mulai membangun koleksi.";
            lblKosong.TextAlign = ContentAlignment.MiddleCenter;
            lblKosong.Visible = false;
            // 
            // pnlNotesCard
            // 
            pnlNotesCard.Controls.Add(lstRecentNotes);
            pnlNotesCard.Controls.Add(lblCatatanKosong);
            pnlNotesCard.Controls.Add(pnlNotesTop);
            pnlNotesCard.Dock = DockStyle.Fill;
            pnlNotesCard.FillColor = Color.FromArgb(255, 254, 250);
            pnlNotesCard.Location = new Point(708, 0);
            pnlNotesCard.Margin = new Padding(8, 0, 0, 0);
            pnlNotesCard.Name = "pnlNotesCard";
            pnlNotesCard.Padding = new Padding(22, 14, 22, 14);
            pnlNotesCard.Radius = 16;
            pnlNotesCard.Size = new Size(500, 268);
            pnlNotesCard.TabIndex = 1;
            // 
            // pnlNotesTop
            // 
            pnlNotesTop.BackColor = Color.FromArgb(255, 254, 250);
            pnlNotesTop.Controls.Add(lblNotesTitle);
            pnlNotesTop.Controls.Add(btnTulisCatatan);
            pnlNotesTop.Dock = DockStyle.Top;
            pnlNotesTop.Location = new Point(22, 14);
            pnlNotesTop.Name = "pnlNotesTop";
            pnlNotesTop.Size = new Size(456, 36);
            pnlNotesTop.TabIndex = 0;
            // 
            // lblNotesTitle
            // 
            lblNotesTitle.Dock = DockStyle.Fill;
            lblNotesTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblNotesTitle.ForeColor = Color.FromArgb(37, 44, 38);
            lblNotesTitle.Location = new Point(0, 0);
            lblNotesTitle.Name = "lblNotesTitle";
            lblNotesTitle.Size = new Size(368, 36);
            lblNotesTitle.TabIndex = 0;
            lblNotesTitle.Text = "Catatan terbaru";
            lblNotesTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnTulisCatatan
            // 
            btnTulisCatatan.Dock = DockStyle.Right;
            btnTulisCatatan.Icon = IconKind.Plus;
            btnTulisCatatan.Location = new Point(368, 0);
            btnTulisCatatan.Name = "btnTulisCatatan";
            btnTulisCatatan.Radius = 8;
            btnTulisCatatan.Size = new Size(88, 36);
            btnTulisCatatan.TabIndex = 1;
            btnTulisCatatan.Text = "Tulis";
            btnTulisCatatan.Variant = ButtonVariant.Ghost;
            btnTulisCatatan.Click += btnTulisCatatan_Click;
            // 
            // lstRecentNotes
            // 
            lstRecentNotes.BackColor = Color.FromArgb(255, 254, 250);
            lstRecentNotes.BorderStyle = BorderStyle.None;
            lstRecentNotes.Cursor = Cursors.Hand;
            lstRecentNotes.Dock = DockStyle.Fill;
            lstRecentNotes.DrawMode = DrawMode.OwnerDrawFixed;
            lstRecentNotes.IntegralHeight = false;
            lstRecentNotes.ItemHeight = 56;
            lstRecentNotes.Location = new Point(22, 50);
            lstRecentNotes.Name = "lstRecentNotes";
            lstRecentNotes.Size = new Size(456, 204);
            lstRecentNotes.TabIndex = 1;
            // 
            // lblCatatanKosong
            // 
            lblCatatanKosong.Dock = DockStyle.Fill;
            lblCatatanKosong.Font = new Font("Segoe UI", 9.75F);
            lblCatatanKosong.ForeColor = Color.FromArgb(104, 116, 106);
            lblCatatanKosong.Location = new Point(22, 50);
            lblCatatanKosong.Name = "lblCatatanKosong";
            lblCatatanKosong.Size = new Size(456, 204);
            lblCatatanKosong.TabIndex = 2;
            lblCatatanKosong.Text = "Belum ada catatan tersimpan.\r\nKlik \"+ Tulis\" untuk mencatat ide bacaanmu.";
            lblCatatanKosong.TextAlign = ContentAlignment.MiddleCenter;
            lblCatatanKosong.Visible = false;
            // 
            // UC_Dashbord
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            BackColor = Color.FromArgb(243, 241, 235);
            Controls.Add(pnlMain);
            Name = "UC_Dashbord";
            Padding = new Padding(36, 18, 36, 16);
            Size = new Size(1280, 684);
            pnlMain.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeaderLeft.ResumeLayout(false);
            pnlHeaderRight.ResumeLayout(false);
            tblTopHero.ResumeLayout(false);
            pnlHero.ResumeLayout(false);
            pnlTargetCard.ResumeLayout(false);
            pnlTargetCard.PerformLayout();
            tblCards.ResumeLayout(false);
            tblBottom.ResumeLayout(false);
            pnlRecent.ResumeLayout(false);
            pnlRecentTop.ResumeLayout(false);
            pnlNotesCard.ResumeLayout(false);
            pnlNotesTop.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ToolTip tipBeranda;
        private Panel pnlMain;
        private Panel pnlHeader;
        private Panel pnlHeaderLeft;
        private Label label1;
        private Label lblSub;
        private Panel pnlHeaderRight;
        private RoundedButton btnCatatCepatHeader;
        private RoundedButton btnTambahBuku;
        private TableLayoutPanel tblTopHero;
        private RoundedPanel pnlHero;
        private RoundedButton btnBukaBukuHero;
        private RoundedPanel pnlTargetCard;
        private Label lblTargetHeading;
        private RingProgress ringTarget;
        private Label lblTargetAngka;
        private Label lblTargetSisa;
        private RoundedButton btnLihatProgres;
        private TableLayoutPanel tblCards;
        private StatCard cardTotal;
        private StatCard cardSedang;
        private StatCard cardSelesai;
        private StatCard cardCatatan;
        private TableLayoutPanel tblBottom;
        private RoundedPanel pnlRecent;
        private Panel pnlRecentTop;
        private Label lblRecent;
        private RoundedButton btnSemuaBuku;
        private ListBox lstRecentBooks;
        private Label lblKosong;
        private RoundedPanel pnlNotesCard;
        private Panel pnlNotesTop;
        private Label lblNotesTitle;
        private RoundedButton btnTulisCatatan;
        private ListBox lstRecentNotes;
        private Label lblCatatanKosong;
    }
}
