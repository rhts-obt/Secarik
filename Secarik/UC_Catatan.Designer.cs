namespace AppPerpustakaan
{
    partial class UC_Catatan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            UnsubscribeEvents();
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tipCatatan = new ToolTip(components);
            tmrAutoDraft = new System.Windows.Forms.Timer(components);
            ctxLainnya = new ContextMenuStrip(components);

            pnlLeftList = new Panel();
            pnlLeftTop = new Panel();
            lblListHeading = new Label();
            btnCatatanBaru = new RoundedButton();
            txtCariCatatan = new InputBox();
            cmbKategori = new InputCombo();
            flowJenisFilter = new FlowLayoutPanel();
            pnlListMeta = new Panel();
            lblJumlahHasil = new Label();
            btnUrutan = new RoundedButton();
            pnlListHost = new Panel();
            lstCatatan = new ListBox();
            pnlDaftarKosong = new Panel();
            lblDaftarKosong = new Label();
            btnResetFilter = new RoundedButton();

            pnlInspector = new RoundedPanel();
            pnlEditorCard = new RoundedPanel();
            pnlActionBar = new Panel();
            btnSumber = new RoundedButton();
            flowEditorActions = new FlowLayoutPanel();
            btnKaitkan = new RoundedButton();
            btnPratinjau = new NavButton();
            btnFokus = new RoundedButton();
            btnFavorit = new NavButton();
            btnToggleInspector = new NavButton();
            btnLainnya = new NavButton();
            btnSimpanCatatan = new RoundedButton();

            pnlWritingViewport = new Panel();
            pnlWritingColumn = new Panel();
            pnlMetaRow = new Panel();
            btnJenisPill = new RoundedButton();
            lblTanggalMeta = new Label();
            btnKembaliCatatan = new RoundedButton();
            pnlJudulWrap = new Panel();
            txtJudulCatatan = new TextBox();
            lblPlaceholderJudul = new Label();
            flowTags = new FlowLayoutPanel();
            pnlFormatToolbar = new FlowLayoutPanel();
            pnlBodyWrap = new Panel();
            rtbIsi = new RichTextBox();
            lblPlaceholderIsi = new Label();

            pnlRelasiBar = new RoundedPanel();
            pnlRelasiHeader = new Panel();
            btnTabOutgoing = new TabButton();
            btnTabIncoming = new TabButton();
            btnLipatRelasi = new NavButton();
            flowRelasiPills = new FlowLayoutPanel();

            pnlEditorFooter = new Panel();
            lblStatusSimpan = new Label();
            btnCobaSimpanLagi = new RoundedButton();
            lblWordCount = new Label();

            pnlPopupKaitan = new RoundedPanel();
            pnlPopupTop = new Panel();
            lblPopupJudul = new Label();
            btnTutupPopup = new NavButton();
            txtCariKaitan = new InputBox();
            lstKaitan = new ListBox();
            btnBuatIdeDariPopup = new RoundedButton();

            SuspendLayout();
            // 
            // tipCatatan
            // 
            tipCatatan.AutomaticDelay = 220;
            tipCatatan.AutoPopDelay = 9000;
            tipCatatan.InitialDelay = 220;
            tipCatatan.ReshowDelay = 100;
            // 
            // tmrAutoDraft
            // 
            tmrAutoDraft.Interval = 550;
            // 
            // pnlLeftList
            // 
            pnlLeftList.BackColor = Color.FromArgb(243, 241, 235);
            pnlLeftList.Dock = DockStyle.Left;
            pnlLeftList.Location = new Point(32, 20);
            pnlLeftList.Name = "pnlLeftList";
            pnlLeftList.Padding = new Padding(0, 0, 18, 0);
            pnlLeftList.Size = new Size(310, 650);
            pnlLeftList.TabIndex = 0;
            // 
            // pnlLeftTop
            // 
            pnlLeftTop.Dock = DockStyle.Top;
            pnlLeftTop.Height = 42;
            pnlLeftTop.Name = "pnlLeftTop";
            // 
            // lblListHeading
            // 
            lblListHeading.Dock = DockStyle.Fill;
            lblListHeading.Font = new Font("Georgia", 19.5F);
            lblListHeading.ForeColor = Color.FromArgb(33, 78, 60);
            lblListHeading.Name = "lblListHeading";
            lblListHeading.Text = "Catatan";
            lblListHeading.TextAlign = ContentAlignment.MiddleLeft;
            lblListHeading.UseMnemonic = false;
            // 
            // btnCatatanBaru
            // 
            btnCatatanBaru.AccessibleName = "Catatan baru";
            btnCatatanBaru.Dock = DockStyle.Right;
            btnCatatanBaru.Icon = IconKind.Plus;
            btnCatatanBaru.Name = "btnCatatanBaru";
            btnCatatanBaru.Radius = 10;
            btnCatatanBaru.Size = new Size(92, 38);
            btnCatatanBaru.Text = "Baru";
            pnlLeftTop.Controls.Add(lblListHeading);
            pnlLeftTop.Controls.Add(btnCatatanBaru);
            // 
            // txtCariCatatan
            // 
            txtCariCatatan.AccessibleName = "Cari catatan atau tag";
            txtCariCatatan.Dock = DockStyle.Top;
            txtCariCatatan.Name = "txtCariCatatan";
            txtCariCatatan.PlaceholderText = "Cari catatan, isi, atau #tag...";
            txtCariCatatan.Size = new Size(292, 40);
            txtCariCatatan.TrailingIcon = IconKind.Search;
            // 
            // cmbKategori
            // 
            cmbKategori.AccessibleName = "Filter kategori buku";
            cmbKategori.Dock = DockStyle.Top;
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(292, 40);
            // 
            // flowJenisFilter
            // 
            flowJenisFilter.AutoSize = true;
            flowJenisFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowJenisFilter.Dock = DockStyle.Top;
            flowJenisFilter.Name = "flowJenisFilter";
            flowJenisFilter.Padding = new Padding(0, 6, 0, 4);
            flowJenisFilter.Size = new Size(292, 64);
            // 
            // pnlListMeta
            // 
            pnlListMeta.Dock = DockStyle.Top;
            pnlListMeta.Height = 30;
            pnlListMeta.Name = "pnlListMeta";
            // 
            // lblJumlahHasil
            // 
            lblJumlahHasil.Dock = DockStyle.Fill;
            lblJumlahHasil.Font = new Font("Segoe UI", 8.75F);
            lblJumlahHasil.ForeColor = Color.FromArgb(104, 116, 106);
            lblJumlahHasil.Name = "lblJumlahHasil";
            lblJumlahHasil.Text = "0 catatan";
            lblJumlahHasil.TextAlign = ContentAlignment.MiddleLeft;
            lblJumlahHasil.UseMnemonic = false;
            // 
            // btnUrutan
            // 
            btnUrutan.AccessibleName = "Urutan daftar catatan";
            btnUrutan.Dock = DockStyle.Right;
            btnUrutan.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnUrutan.Icon = IconKind.Sort;
            btnUrutan.Name = "btnUrutan";
            btnUrutan.Radius = 7;
            btnUrutan.Size = new Size(92, 28);
            btnUrutan.Text = "Terbaru";
            btnUrutan.Variant = ButtonVariant.Ghost;
            pnlListMeta.Controls.Add(lblJumlahHasil);
            pnlListMeta.Controls.Add(btnUrutan);
            // 
            // pnlListHost
            // 
            pnlListHost.Dock = DockStyle.Fill;
            pnlListHost.Name = "pnlListHost";
            // 
            // lstCatatan
            // 
            lstCatatan.AccessibleName = "Daftar catatan";
            lstCatatan.BackColor = Color.FromArgb(243, 241, 235);
            lstCatatan.BorderStyle = BorderStyle.None;
            lstCatatan.Cursor = Cursors.Hand;
            lstCatatan.Dock = DockStyle.Fill;
            lstCatatan.DrawMode = DrawMode.OwnerDrawFixed;
            lstCatatan.IntegralHeight = false;
            lstCatatan.ItemHeight = 96;
            lstCatatan.Name = "lstCatatan";
            // 
            // pnlDaftarKosong
            // 
            pnlDaftarKosong.Dock = DockStyle.Fill;
            pnlDaftarKosong.Name = "pnlDaftarKosong";
            pnlDaftarKosong.Visible = false;
            lblDaftarKosong.Dock = DockStyle.Top;
            lblDaftarKosong.Font = new Font("Segoe UI", 9.5F);
            lblDaftarKosong.ForeColor = Color.FromArgb(104, 116, 106);
            lblDaftarKosong.Height = 90;
            lblDaftarKosong.Text = "Belum ada catatan. Pilih Baru untuk mulai menulis.";
            lblDaftarKosong.TextAlign = ContentAlignment.BottomCenter;
            lblDaftarKosong.UseMnemonic = false;
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(134, 34);
            btnResetFilter.Text = "Hapus filter";
            btnResetFilter.Variant = ButtonVariant.Secondary;
            btnResetFilter.Visible = false;
            pnlDaftarKosong.Controls.Add(btnResetFilter);
            pnlDaftarKosong.Controls.Add(lblDaftarKosong);
            pnlListHost.Controls.Add(lstCatatan);
            pnlListHost.Controls.Add(pnlDaftarKosong);

            // 
            // pnlInspector (Panel kanan Graf Lokal, Sumber & Unlinked Mentions — muncul atas permintaan)
            // 
            pnlInspector.Dock = DockStyle.Right;
            pnlInspector.FillColor = Color.FromArgb(255, 254, 250);
            pnlInspector.Name = "pnlInspector";
            pnlInspector.Padding = new Padding(16, 14, 16, 14);
            pnlInspector.Radius = 18;
            pnlInspector.Size = new Size(274, 650);
            pnlInspector.Visible = false;

            // 
            // pnlEditorCard
            // 
            pnlEditorCard.Dock = DockStyle.Fill;
            pnlEditorCard.FillColor = Color.FromArgb(255, 254, 250);
            pnlEditorCard.Name = "pnlEditorCard";
            pnlEditorCard.Padding = new Padding(20, 10, 20, 10);
            pnlEditorCard.Radius = 18;
            // 
            // pnlActionBar
            // 
            pnlActionBar.BackColor = Color.FromArgb(255, 254, 250);
            pnlActionBar.Dock = DockStyle.Top;
            pnlActionBar.Height = 52;
            pnlActionBar.Name = "pnlActionBar";
            // 
            // btnSumber
            // 
            btnSumber.AccessibleName = "Pilih buku sumber";
            btnSumber.Icon = IconKind.OpenBook;
            btnSumber.Location = new Point(0, 6);
            btnSumber.Name = "btnSumber";
            btnSumber.Radius = 10;
            btnSumber.Size = new Size(220, 38);
            btnSumber.Text = "Pilih sumber";
            btnSumber.Variant = ButtonVariant.Ghost;
            // 
            // flowEditorActions
            // 
            flowEditorActions.AutoSize = true;
            flowEditorActions.BackColor = Color.FromArgb(255, 254, 250);
            flowEditorActions.Dock = DockStyle.Right;
            flowEditorActions.FlowDirection = FlowDirection.LeftToRight;
            flowEditorActions.Name = "flowEditorActions";
            flowEditorActions.Padding = new Padding(0, 6, 0, 0);
            flowEditorActions.WrapContents = false;

            btnKaitkan.AccessibleName = "Kaitkan catatan";
            btnKaitkan.Icon = IconKind.Link;
            btnKaitkan.Margin = new Padding(0, 0, 6, 0);
            btnKaitkan.Name = "btnKaitkan";
            btnKaitkan.Radius = 10;
            btnKaitkan.Size = new Size(158, 38);
            btnKaitkan.Text = "Kaitkan [[";
            btnKaitkan.Variant = ButtonVariant.Secondary;

            btnPratinjau.AccessibleName = "Pratinjau baca-saja";
            btnPratinjau.Icon = IconKind.Eye;
            btnPratinjau.Margin = new Padding(0, 0, 4, 0);
            btnPratinjau.Name = "btnPratinjau";
            btnPratinjau.Outlined = true;
            btnPratinjau.Size = new Size(38, 38);
            btnPratinjau.Text = "";

            btnFokus.AccessibleName = "Mode Fokus";
            btnFokus.Icon = IconKind.FocusCorners;
            btnFokus.Margin = new Padding(0, 0, 4, 0);
            btnFokus.Name = "btnFokus";
            btnFokus.Radius = 10;
            btnFokus.Size = new Size(92, 38);
            btnFokus.Text = "Fokus";
            btnFokus.Variant = ButtonVariant.Secondary;

            btnFavorit.AccessibleName = "Tandai Favorit";
            btnFavorit.Icon = IconKind.Star;
            btnFavorit.Margin = new Padding(0, 0, 4, 0);
            btnFavorit.Name = "btnFavorit";
            btnFavorit.Outlined = true;
            btnFavorit.Size = new Size(38, 38);
            btnFavorit.Text = "";

            btnToggleInspector.AccessibleName = "Panel Graf Lokal dan Sumber";
            btnToggleInspector.Icon = IconKind.PanelRight;
            btnToggleInspector.Margin = new Padding(0, 0, 4, 0);
            btnToggleInspector.Name = "btnToggleInspector";
            btnToggleInspector.Outlined = true;
            btnToggleInspector.Size = new Size(38, 38);
            btnToggleInspector.Text = "";

            btnLainnya.AccessibleName = "Opsi catatan lainnya";
            btnLainnya.Icon = IconKind.MoreHorizontal;
            btnLainnya.Margin = new Padding(0, 0, 6, 0);
            btnLainnya.Name = "btnLainnya";
            btnLainnya.Outlined = true;
            btnLainnya.Size = new Size(38, 38);
            btnLainnya.Text = "";

            btnSimpanCatatan.AccessibleName = "Simpan catatan";
            btnSimpanCatatan.Icon = IconKind.SaveFloppy;
            btnSimpanCatatan.Margin = new Padding(0);
            btnSimpanCatatan.Name = "btnSimpanCatatan";
            btnSimpanCatatan.Radius = 10;
            btnSimpanCatatan.Size = new Size(116, 38);
            btnSimpanCatatan.Text = "Simpan";

            flowEditorActions.Controls.AddRange(new Control[]
            {
                btnKaitkan, btnPratinjau, btnFokus, btnFavorit, btnToggleInspector, btnLainnya, btnSimpanCatatan
            });
            pnlActionBar.Controls.Add(flowEditorActions);
            pnlActionBar.Controls.Add(btnSumber);

            // 
            // pnlWritingViewport & pnlWritingColumn
            // 
            pnlWritingViewport.BackColor = Color.FromArgb(255, 254, 250);
            pnlWritingViewport.Dock = DockStyle.Fill;
            pnlWritingViewport.Name = "pnlWritingViewport";

            pnlWritingColumn.BackColor = Color.FromArgb(255, 254, 250);
            pnlWritingColumn.Name = "pnlWritingColumn";

            pnlMetaRow.BackColor = Color.FromArgb(255, 254, 250);
            pnlMetaRow.Dock = DockStyle.Top;
            pnlMetaRow.Height = 34;
            pnlMetaRow.Name = "pnlMetaRow";

            btnJenisPill.AccessibleName = "Jenis catatan";
            btnJenisPill.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btnJenisPill.Location = new Point(0, 2);
            btnJenisPill.Name = "btnJenisPill";
            btnJenisPill.Radius = 7;
            btnJenisPill.Size = new Size(132, 28);
            btnJenisPill.Text = "Ide permanen ⌄";
            btnJenisPill.Variant = ButtonVariant.Ghost;

            lblTanggalMeta.AutoSize = true;
            lblTanggalMeta.Font = new Font("Segoe UI", 9F);
            lblTanggalMeta.ForeColor = Color.FromArgb(104, 116, 106);
            lblTanggalMeta.Location = new Point(142, 7);
            lblTanggalMeta.Name = "lblTanggalMeta";
            lblTanggalMeta.Text = "Baru";
            lblTanggalMeta.UseMnemonic = false;

            btnKembaliCatatan.AccessibleName = "Kembali ke catatan sebelumnya";
            btnKembaliCatatan.Dock = DockStyle.Right;
            btnKembaliCatatan.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            btnKembaliCatatan.Icon = IconKind.ArrowLeft;
            btnKembaliCatatan.Name = "btnKembaliCatatan";
            btnKembaliCatatan.Radius = 7;
            btnKembaliCatatan.Size = new Size(96, 28);
            btnKembaliCatatan.Text = "Kembali";
            btnKembaliCatatan.Variant = ButtonVariant.Secondary;
            btnKembaliCatatan.Visible = false;

            pnlMetaRow.Controls.Add(btnKembaliCatatan);
            pnlMetaRow.Controls.Add(lblTanggalMeta);
            pnlMetaRow.Controls.Add(btnJenisPill);

            // Judul besar bebas label formulir
            pnlJudulWrap.BackColor = Color.FromArgb(255, 254, 250);
            pnlJudulWrap.Dock = DockStyle.Top;
            pnlJudulWrap.Height = 52;
            pnlJudulWrap.Name = "pnlJudulWrap";
            pnlJudulWrap.Padding = new Padding(0, 6, 0, 4);

            txtJudulCatatan.AccessibleName = "Judul catatan";
            txtJudulCatatan.BackColor = Color.FromArgb(255, 254, 250);
            txtJudulCatatan.BorderStyle = BorderStyle.None;
            txtJudulCatatan.Dock = DockStyle.Fill;
            txtJudulCatatan.Font = new Font("Georgia", 22F);
            txtJudulCatatan.ForeColor = Color.FromArgb(33, 78, 60);
            txtJudulCatatan.Name = "txtJudulCatatan";

            lblPlaceholderJudul.BackColor = Color.FromArgb(255, 254, 250);
            lblPlaceholderJudul.Cursor = Cursors.IBeam;
            lblPlaceholderJudul.Font = new Font("Georgia", 22F);
            lblPlaceholderJudul.ForeColor = Color.FromArgb(179, 173, 163);
            lblPlaceholderJudul.Location = new Point(1, 6);
            lblPlaceholderJudul.Name = "lblPlaceholderJudul";
            lblPlaceholderJudul.Size = new Size(420, 40);
            lblPlaceholderJudul.Text = "Judul catatan";
            lblPlaceholderJudul.UseMnemonic = false;

            pnlJudulWrap.Controls.Add(lblPlaceholderJudul);
            pnlJudulWrap.Controls.Add(txtJudulCatatan);

            // Tags row
            flowTags.AutoSize = true;
            flowTags.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowTags.BackColor = Color.FromArgb(255, 254, 250);
            flowTags.Dock = DockStyle.Top;
            flowTags.MinimumSize = new Size(100, 32);
            flowTags.Name = "flowTags";
            flowTags.Padding = new Padding(0, 2, 0, 6);

            // Formatting toolbar
            pnlFormatToolbar.BackColor = Color.FromArgb(255, 254, 250);
            pnlFormatToolbar.Dock = DockStyle.Top;
            pnlFormatToolbar.Height = 38;
            pnlFormatToolbar.Name = "pnlFormatToolbar";
            pnlFormatToolbar.Padding = new Padding(0, 2, 0, 6);
            pnlFormatToolbar.WrapContents = false;

            // Body RichTextBox
            pnlBodyWrap.BackColor = Color.FromArgb(255, 254, 250);
            pnlBodyWrap.Dock = DockStyle.Fill;
            pnlBodyWrap.Name = "pnlBodyWrap";
            pnlBodyWrap.Padding = new Padding(0, 6, 0, 4);

            rtbIsi.AccessibleName = "Isi catatan";
            rtbIsi.AcceptsTab = true;
            rtbIsi.BackColor = Color.FromArgb(255, 254, 250);
            rtbIsi.BorderStyle = BorderStyle.None;
            rtbIsi.DetectUrls = false;
            rtbIsi.Dock = DockStyle.Fill;
            rtbIsi.Font = new Font("Segoe UI", 12F);
            rtbIsi.ForeColor = Color.FromArgb(37, 44, 38);
            rtbIsi.HideSelection = false;
            rtbIsi.Name = "rtbIsi";
            rtbIsi.ScrollBars = RichTextBoxScrollBars.Vertical;

            lblPlaceholderIsi.BackColor = Color.FromArgb(255, 254, 250);
            lblPlaceholderIsi.Cursor = Cursors.IBeam;
            lblPlaceholderIsi.Font = new Font("Segoe UI", 12F);
            lblPlaceholderIsi.ForeColor = Color.FromArgb(170, 174, 166);
            lblPlaceholderIsi.Location = new Point(2, 8);
            lblPlaceholderIsi.Name = "lblPlaceholderIsi";
            lblPlaceholderIsi.Size = new Size(520, 28);
            lblPlaceholderIsi.Text = "Mulai menulis atau ketik [[ untuk mengaitkan catatan…";
            lblPlaceholderIsi.UseMnemonic = false;

            pnlBodyWrap.Controls.Add(lblPlaceholderIsi);
            pnlBodyWrap.Controls.Add(rtbIsi);

            pnlWritingColumn.Controls.Add(pnlBodyWrap);
            pnlWritingColumn.Controls.Add(pnlFormatToolbar);
            pnlWritingColumn.Controls.Add(flowTags);
            pnlWritingColumn.Controls.Add(pnlJudulWrap);
            pnlWritingColumn.Controls.Add(pnlMetaRow);
            pnlWritingViewport.Controls.Add(pnlWritingColumn);

            // 
            // pnlRelasiBar (Panel bawah ber-tab Korelasi terdeteksi & Backlinks + Lipat)
            // 
            pnlRelasiBar.Dock = DockStyle.Bottom;
            pnlRelasiBar.FillColor = Color.FromArgb(245, 246, 240);
            pnlRelasiBar.Name = "pnlRelasiBar";
            pnlRelasiBar.Padding = new Padding(12, 6, 12, 8);
            pnlRelasiBar.Radius = 13;
            pnlRelasiBar.Size = new Size(880, 96);

            pnlRelasiHeader.BackColor = Color.FromArgb(245, 246, 240);
            pnlRelasiHeader.Dock = DockStyle.Top;
            pnlRelasiHeader.Height = 30;
            pnlRelasiHeader.Name = "pnlRelasiHeader";

            btnTabOutgoing.Dock = DockStyle.Left;
            btnTabOutgoing.Icon = IconKind.Link;
            btnTabOutgoing.Name = "btnTabOutgoing";
            btnTabOutgoing.PillStyle = true;
            btnTabOutgoing.Selected = true;
            btnTabOutgoing.Size = new Size(196, 28);
            btnTabOutgoing.Text = "Korelasi terdeteksi (0)";

            btnTabIncoming.Dock = DockStyle.Left;
            btnTabIncoming.Icon = IconKind.ArrowDownLeft;
            btnTabIncoming.Name = "btnTabIncoming";
            btnTabIncoming.PillStyle = true;
            btnTabIncoming.Size = new Size(146, 28);
            btnTabIncoming.Text = "Backlinks (0)";

            btnLipatRelasi.AccessibleName = "Lipat atau buka panel relasi";
            btnLipatRelasi.Dock = DockStyle.Right;
            btnLipatRelasi.Icon = IconKind.ChevronUp;
            btnLipatRelasi.Name = "btnLipatRelasi";
            btnLipatRelasi.Size = new Size(30, 28);
            btnLipatRelasi.Text = "";

            pnlRelasiHeader.Controls.Add(btnLipatRelasi);
            pnlRelasiHeader.Controls.Add(btnTabIncoming);
            pnlRelasiHeader.Controls.Add(btnTabOutgoing);

            flowRelasiPills.AutoScroll = true;
            flowRelasiPills.BackColor = Color.FromArgb(245, 246, 240);
            flowRelasiPills.Dock = DockStyle.Fill;
            flowRelasiPills.Name = "flowRelasiPills";
            flowRelasiPills.Padding = new Padding(0, 4, 0, 0);

            pnlRelasiBar.Controls.Add(flowRelasiPills);
            pnlRelasiBar.Controls.Add(pnlRelasiHeader);

            // 
            // pnlEditorFooter
            // 
            pnlEditorFooter.BackColor = Color.FromArgb(255, 254, 250);
            pnlEditorFooter.Dock = DockStyle.Bottom;
            pnlEditorFooter.Height = 36;
            pnlEditorFooter.Name = "pnlEditorFooter";

            lblStatusSimpan.AutoSize = true;
            lblStatusSimpan.Font = new Font("Segoe UI", 9F);
            lblStatusSimpan.ForeColor = Color.FromArgb(50, 100, 77);
            lblStatusSimpan.Location = new Point(2, 9);
            lblStatusSimpan.Name = "lblStatusSimpan";
            lblStatusSimpan.Text = "Tersimpan";
            lblStatusSimpan.UseMnemonic = false;

            btnCobaSimpanLagi.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            btnCobaSimpanLagi.Location = new Point(160, 4);
            btnCobaSimpanLagi.Name = "btnCobaSimpanLagi";
            btnCobaSimpanLagi.Radius = 7;
            btnCobaSimpanLagi.Size = new Size(92, 26);
            btnCobaSimpanLagi.Text = "Coba lagi";
            btnCobaSimpanLagi.Variant = ButtonVariant.Danger;
            btnCobaSimpanLagi.Visible = false;

            lblWordCount.Dock = DockStyle.Right;
            lblWordCount.Font = new Font("Segoe UI", 9F);
            lblWordCount.ForeColor = Color.FromArgb(104, 116, 106);
            lblWordCount.Name = "lblWordCount";
            lblWordCount.Size = new Size(260, 36);
            lblWordCount.Text = "0 kata · 0 karakter   [Ctrl+S]";
            lblWordCount.TextAlign = ContentAlignment.MiddleRight;
            lblWordCount.UseMnemonic = false;

            pnlEditorFooter.Controls.Add(btnCobaSimpanLagi);
            pnlEditorFooter.Controls.Add(lblStatusSimpan);
            pnlEditorFooter.Controls.Add(lblWordCount);

            // 
            // pnlPopupKaitan (Pemilih tautan terpadu [[ / Ctrl+K / Tombol Kaitkan)
            // 
            pnlPopupKaitan.BorderColor = Color.FromArgb(33, 78, 60);
            pnlPopupKaitan.FillColor = Color.FromArgb(255, 254, 250);
            pnlPopupKaitan.Location = new Point(450, 210);
            pnlPopupKaitan.Name = "pnlPopupKaitan";
            pnlPopupKaitan.Padding = new Padding(12, 10, 12, 10);
            pnlPopupKaitan.Radius = 14;
            pnlPopupKaitan.Size = new Size(410, 286);
            pnlPopupKaitan.Visible = false;

            pnlPopupTop.BackColor = Color.FromArgb(255, 254, 250);
            pnlPopupTop.Dock = DockStyle.Top;
            pnlPopupTop.Height = 28;
            lblPopupJudul.Dock = DockStyle.Fill;
            lblPopupJudul.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPopupJudul.ForeColor = Color.FromArgb(33, 78, 60);
            lblPopupJudul.Text = "Kaitkan catatan";
            lblPopupJudul.TextAlign = ContentAlignment.MiddleLeft;
            btnTutupPopup.AccessibleName = "Tutup pemilih tautan";
            btnTutupPopup.Dock = DockStyle.Right;
            btnTutupPopup.Icon = IconKind.Close;
            btnTutupPopup.Size = new Size(28, 26);
            btnTutupPopup.Text = "";
            pnlPopupTop.Controls.Add(lblPopupJudul);
            pnlPopupTop.Controls.Add(btnTutupPopup);

            txtCariKaitan.AccessibleName = "Cari catatan tujuan tautan";
            txtCariKaitan.Dock = DockStyle.Top;
            txtCariKaitan.FillColor = Color.FromArgb(245, 246, 240);
            txtCariKaitan.PlaceholderText = "Cari judul, buku sumber, atau isi...";
            txtCariKaitan.Size = new Size(386, 38);
            txtCariKaitan.TrailingIcon = IconKind.Search;

            btnBuatIdeDariPopup.Dock = DockStyle.Bottom;
            btnBuatIdeDariPopup.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
            btnBuatIdeDariPopup.Icon = IconKind.Plus;
            btnBuatIdeDariPopup.Name = "btnBuatIdeDariPopup";
            btnBuatIdeDariPopup.Radius = 8;
            btnBuatIdeDariPopup.Size = new Size(386, 34);
            btnBuatIdeDariPopup.Text = "Buat ide terkait baru...";
            btnBuatIdeDariPopup.Variant = ButtonVariant.Ghost;

            lstKaitan.BackColor = Color.FromArgb(255, 254, 250);
            lstKaitan.BorderStyle = BorderStyle.None;
            lstKaitan.Dock = DockStyle.Fill;
            lstKaitan.DrawMode = DrawMode.OwnerDrawFixed;
            lstKaitan.IntegralHeight = false;
            lstKaitan.ItemHeight = 50;
            lstKaitan.Name = "lstKaitan";

            pnlPopupKaitan.Controls.Add(lstKaitan);
            pnlPopupKaitan.Controls.Add(btnBuatIdeDariPopup);
            pnlPopupKaitan.Controls.Add(txtCariKaitan);
            pnlPopupKaitan.Controls.Add(pnlPopupTop);

            // Susun kontrol panel kiri
            var pnlGap1 = new Panel { Dock = DockStyle.Top, Height = 10 };
            var pnlGap2 = new Panel { Dock = DockStyle.Top, Height = 8 };
            pnlLeftList.Controls.Add(pnlListHost);
            pnlLeftList.Controls.Add(pnlListMeta);
            pnlLeftList.Controls.Add(flowJenisFilter);
            pnlLeftList.Controls.Add(cmbKategori);
            pnlLeftList.Controls.Add(pnlGap2);
            pnlLeftList.Controls.Add(txtCariCatatan);
            pnlLeftList.Controls.Add(pnlGap1);
            pnlLeftList.Controls.Add(pnlLeftTop);

            // Susun kontrol kartu editor kanan
            pnlEditorCard.Controls.Add(pnlWritingViewport);
            pnlEditorCard.Controls.Add(pnlRelasiBar);
            pnlEditorCard.Controls.Add(pnlEditorFooter);
            pnlEditorCard.Controls.Add(pnlActionBar);

            // 
            // UC_Catatan
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            Controls.Add(pnlPopupKaitan);
            Controls.Add(pnlEditorCard);
            Controls.Add(pnlInspector);
            Controls.Add(pnlLeftList);
            Name = "UC_Catatan";
            Padding = new Padding(32, 20, 32, 18);
            Size = new Size(1280, 688);
            ResumeLayout(false);
        }

        #endregion

        private ToolTip tipCatatan;
        private System.Windows.Forms.Timer tmrAutoDraft;
        private ContextMenuStrip ctxLainnya;

        private Panel pnlLeftList;
        private Panel pnlLeftTop;
        private Label lblListHeading;
        private RoundedButton btnCatatanBaru;
        private InputBox txtCariCatatan;
        private InputCombo cmbKategori;
        private FlowLayoutPanel flowJenisFilter;
        private Panel pnlListMeta;
        private Label lblJumlahHasil;
        private RoundedButton btnUrutan;
        private Panel pnlListHost;
        private ListBox lstCatatan;
        private Panel pnlDaftarKosong;
        private Label lblDaftarKosong;
        private RoundedButton btnResetFilter;

        private RoundedPanel pnlInspector;
        private RoundedPanel pnlEditorCard;
        private Panel pnlActionBar;
        private RoundedButton btnSumber;
        private FlowLayoutPanel flowEditorActions;
        private RoundedButton btnKaitkan;
        private NavButton btnPratinjau;
        private RoundedButton btnFokus;
        private NavButton btnFavorit;
        private NavButton btnToggleInspector;
        private NavButton btnLainnya;
        private RoundedButton btnSimpanCatatan;

        private Panel pnlWritingViewport;
        private Panel pnlWritingColumn;
        private Panel pnlMetaRow;
        private RoundedButton btnJenisPill;
        private Label lblTanggalMeta;
        private RoundedButton btnKembaliCatatan;
        private Panel pnlJudulWrap;
        private TextBox txtJudulCatatan;
        private Label lblPlaceholderJudul;
        private FlowLayoutPanel flowTags;
        private FlowLayoutPanel pnlFormatToolbar;
        private Panel pnlBodyWrap;
        private RichTextBox rtbIsi;
        private Label lblPlaceholderIsi;

        private RoundedPanel pnlRelasiBar;
        private Panel pnlRelasiHeader;
        private TabButton btnTabOutgoing;
        private TabButton btnTabIncoming;
        private NavButton btnLipatRelasi;
        private FlowLayoutPanel flowRelasiPills;

        private Panel pnlEditorFooter;
        private Label lblStatusSimpan;
        private RoundedButton btnCobaSimpanLagi;
        private Label lblWordCount;

        private RoundedPanel pnlPopupKaitan;
        private Panel pnlPopupTop;
        private Label lblPopupJudul;
        private NavButton btnTutupPopup;
        private InputBox txtCariKaitan;
        private ListBox lstKaitan;
        private RoundedButton btnBuatIdeDariPopup;
    }
}
