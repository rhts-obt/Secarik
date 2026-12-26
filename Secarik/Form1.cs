// ============================================================================
// FILE        : Form1.cs
// PERAN       : Jendela utama (Single-Shell Window) aplikasi Secarik V3 (UI-01):
//               - Header tunggal 72 px dengan urutan wajib:
//                 Beranda -> Catatan -> Koleksi -> Target -> Statistik
//               - Panel Menu & Pintasan geser kanan (Catat Cepat Ctrl+N, Proyek,
//                 Graf Pengetahuan, Kotak Masuk, Favorit, Tanpa Buku, Tag Populer,
//                 progres Target membaca, Pengaturan, dan Tentang)
//               - Pintasan keyboard global (Ctrl+N, Ctrl+S, Ctrl+K, Esc berlapis)
//               - Proteksi perubahan belum disimpan 3 arah (Simpan / Buang / Batal)
//               - Responsif pada jendela 1040x680 s.d. 1920x1080 dan DPI tinggi
// DESAIN UI   : Form1.Designer.cs
// ============================================================================

using System.Drawing.Drawing2D;

namespace AppPerpustakaan
{
    /// <summary>Kontrak halaman yang memiliki perubahan belum disimpan (mis. UC_Catatan).</summary>
    public interface INavigationGuard
    {
        /// <summary>Mengembalikan true jika aman berpindah halaman, atau false bila dibatalkan/gagal simpan.</summary>
        bool ConfirmCanLeave();
    }

    /// <summary>Kontrak opsional bagi halaman editor V3 untuk menerima pintasan global (Ctrl+S, Ctrl+K, Esc).</summary>
    public interface INoteWorkspaceShortcuts
    {
        bool HandleSaveShortcut();
        bool HandleLinkShortcut();
        bool HandleEscapeLayer();
    }

    /// <summary>Jendela induk Single-Shell V3 dengan header horizontal dan laci Menu &amp; Pintasan.</summary>
    public partial class Form1 : Form
    {
        private bool _dbConnected = true;
        private bool _compactNavMode;
        private Panel _pnlDrawer = null!;
        private FlowLayoutPanel _flowDrawerItems = null!;

        // ==================== 1. KONSTRUKTOR & INISIALISASI ====================

        public Form1()
        {
            InitializeComponent();

            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            pnlBrand.AccessibleName = "Logo Secarik — Kembali ke Beranda";
            tipHeader.SetToolTip(pnlBrand, "Kembali ke Beranda");
            tipHeader.SetToolTip(btnCariHeader, "Cari catatan / buku (Ctrl+K)");
            tipHeader.SetToolTip(btnMenuDrawer, "Menu, Proyek, Kotak Masuk, Favorit, & Tag");
            tipHeader.SetToolTip(btnsettings, "Pengaturan, Cadangan, & Informasi Aplikasi");
            tipHeader.SetToolTip(btnAboutLink, "Lihat informasi Tentang & panduan fitur Secarik");

            BangunPanelMenuDrawer();

            AppEvents.DataChanged += OnGlobalDataChanged;
            FormClosing += OnMainFormClosing;
            FormClosed += (s, e) => AppEvents.DataChanged -= OnGlobalDataChanged;
            Resize += (s, e) =>
            {
                LayoutHeaderControls();
                PosisikanDrawer();
            };

            LayoutHeaderControls();
            RefreshFooterStatus();

            // Tampilan awal membuka Beranda
            ShowUserControl(new UC_Dashbord(), btnDashboard, checkGuard: false);
        }

        private void OnGlobalDataChanged()
        {
            if (IsDisposed) return;
            RefreshFooterStatus();
            if (_pnlDrawer != null && _pnlDrawer.Visible)
                IsiKontenDrawer();
        }

        // ==================== 2. PANEL MENU & PINTASAN KANAN (UI-01 & V3 HTML) ====================

        private void BangunPanelMenuDrawer()
        {
            _pnlDrawer = new Panel
            {
                Visible = false,
                BackColor = Theme.Surface,
                Width = Theme.S(this, 316),
                Padding = new Padding(Theme.S(this, 18), Theme.S(this, 16), Theme.S(this, 18), Theme.S(this, 16))
            };
            _pnlDrawer.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawLine(pen, 0, 0, 0, _pnlDrawer.Height);
            };

            var pnlDrawerTop = new Panel { Dock = DockStyle.Top, Height = Theme.S(this, 38), BackColor = Theme.Surface };
            var lblDrawerHead = new Label
            {
                Text = "Menu & pintasan",
                UseMnemonic = false,
                Font = Theme.SubHeading,
                ForeColor = Theme.Primary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var btnCloseDrawer = new NavButton
            {
                Icon = IconKind.Close,
                Text = "",
                AccessibleName = "Tutup menu",
                Dock = DockStyle.Right,
                Width = Theme.S(this, 34)
            };
            btnCloseDrawer.Click += (s, e) => SetDrawerVisible(false);
            pnlDrawerTop.Controls.Add(lblDrawerHead);
            pnlDrawerTop.Controls.Add(btnCloseDrawer);

            _flowDrawerItems = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Theme.Surface,
                Padding = new Padding(0, Theme.S(this, 8), 0, 0)
            };

            _pnlDrawer.Controls.Add(_flowDrawerItems);
            _pnlDrawer.Controls.Add(pnlDrawerTop);
            Controls.Add(_pnlDrawer);
            _pnlDrawer.BringToFront();
        }

        private void PosisikanDrawer()
        {
            if (_pnlDrawer == null) return;
            int w = Math.Min(Theme.S(this, 316), Math.Max(240, ClientSize.Width - Theme.S(this, 40)));
            int top = pnlHeader.Visible ? pnlHeader.Bottom : 0;
            int bottom = pnlFooter.Visible ? pnlFooter.Top : ClientSize.Height;
            _pnlDrawer.SetBounds(ClientSize.Width - w, top, w, Math.Max(120, bottom - top));
            if (_pnlDrawer.Visible) _pnlDrawer.BringToFront();
        }

        public void SetDrawerVisible(bool show)
        {
            if (_pnlDrawer == null) return;
            if (show)
            {
                IsiKontenDrawer();
                PosisikanDrawer();
                _pnlDrawer.Visible = true;
                _pnlDrawer.BringToFront();
                btnMenuDrawer.Active = true;
            }
            else
            {
                _pnlDrawer.Visible = false;
                btnMenuDrawer.Active = pnlContent.Controls.Count == 1 && pnlContent.Controls[0] is UC_Proyek;
            }
        }

        private void IsiKontenDrawer()
        {
            if (Theme.IsDesignMode || _flowDrawerItems == null) return;

            _flowDrawerItems.SuspendLayout();
            foreach (Control c in _flowDrawerItems.Controls.Cast<Control>().ToList())
            {
                _flowDrawerItems.Controls.Remove(c);
                c.Dispose();
            }

            int itemW = Math.Max(190, _pnlDrawer.ClientSize.Width - _pnlDrawer.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - Theme.S(this, 6));

            // 1. Tombol Utama Catat Cepat (Ctrl+N)
            var btnQuick = new RoundedButton
            {
                Text = "Catat Cepat   (Ctrl+N)",
                Icon = IconKind.Plus,
                Variant = ButtonVariant.Primary,
                Size = new Size(itemW, Theme.S(this, 42)),
                Margin = new Padding(0, 0, 0, Theme.S(this, 14)),
                AccessibleName = "Catat Cepat"
            };
            btnQuick.Click += (s, e) => { SetDrawerVisible(false); BukaDialogCatatCepat(); };
            _flowDrawerItems.Controls.Add(btnQuick);

            var ringkasan = DatabaseHelper.GetRingkasan();

            // 2. Ruang Kerja
            TambahLabelSeksiDrawer("RUANG KERJA", itemW);
            TambahItemDrawer(itemW, IconKind.Home, "Beranda", null, () => BukaBeranda());
            TambahItemDrawer(itemW, IconKind.NoteEdit, "Catatan Membaca", ringkasan.Catatan.ToString(), () => BukaCatatan());
            TambahItemDrawer(itemW, IconKind.Bookshelf, "Koleksi Buku", ringkasan.Total.ToString(), () => BukaKoleksi());
            TambahItemDrawer(itemW, IconKind.Folder, "Proyek & Kerangka", DatabaseHelper.GetProjects(false).Count.ToString(), () => BukaProyek());
            TambahItemDrawer(itemW, IconKind.GraphNodes, "Graf Pengetahuan", null, () => BukaStatistik("graph"));
            TambahItemDrawer(itemW, IconKind.Target, "Target Membaca", null, () => BukaTarget());
            TambahItemDrawer(itemW, IconKind.BarChart, "Statistik", null, () => BukaStatistik("stat"));

            // 3. Pintasan Zettelkasten (data nyata SQLite)
            TambahLabelSeksiDrawer("PINTASAN CATATAN", itemW);
            TambahItemDrawer(itemW, IconKind.Inbox, "Kotak Masuk (Cepat)", ringkasan.CatatanCepat.ToString(),
                () => BukaCatatanDenganFilter(jenisFilter: NoteTypes.Cepat));
            TambahItemDrawer(itemW, IconKind.Star, "Favorit", ringkasan.CatatanFavorit.ToString(),
                () => BukaCatatanDenganFilter(jenisFilter: "Favorit"));
            TambahItemDrawer(itemW, IconKind.Document, "Catatan Tanpa Buku", ringkasan.CatatanTanpaBuku.ToString(),
                () => BukaCatatanDenganFilter(jenisFilter: "Tanpa Buku"));

            // 4. Tag Populer (data nyata SQLite)
            var topTags = DatabaseHelper.GetNoteTagsWithCounts().Take(6).ToList();
            if (topTags.Count > 0)
            {
                TambahLabelSeksiDrawer("TAG POPULER", itemW);
                foreach (var t in topTags)
                {
                    string tagName = t.NamaTampil;
                    TambahItemDrawer(itemW, IconKind.Tag, "#" + tagName, t.Jumlah.ToString(),
                        () => BukaCatatanDenganFilter(tagFilter: tagName));
                }
            }

            // 5. Kartu mini Target Membaca tahun berjalan
            int tahun = DateTime.Now.Year;
            int target = DatabaseHelper.GetTarget(tahun);
            int selesai = DatabaseHelper.CountFinishedInYear(tahun);
            int pct = target > 0 ? Math.Clamp((int)Math.Round(selesai * 100.0 / target), 0, 100) : 0;

            var pnlTargetMini = new RoundedPanel
            {
                Size = new Size(itemW, Theme.S(this, 78)),
                FillColor = Theme.Canvas,
                Radius = 12,
                Padding = new Padding(Theme.S(this, 12), Theme.S(this, 10), Theme.S(this, 12), Theme.S(this, 10)),
                Margin = new Padding(0, Theme.S(this, 10), 0, Theme.S(this, 10)),
                Cursor = Cursors.Hand
            };
            var lblTHead = new Label
            {
                Text = target > 0 ? $"Target {tahun}: {selesai}/{target} buku ({pct}%)" : $"Target {tahun} belum diatur",
                Font = Theme.SmallBold,
                ForeColor = Theme.Ink,
                Dock = DockStyle.Top,
                Height = Theme.S(this, 22),
                BackColor = Theme.Canvas
            };
            var barMini = new SlimProgress
            {
                Value = pct,
                Dock = DockStyle.Bottom,
                Height = Theme.S(this, 14),
                BackColor = Theme.Canvas
            };
            pnlTargetMini.Controls.Add(barMini);
            pnlTargetMini.Controls.Add(lblTHead);
            pnlTargetMini.Click += (s, e) => { SetDrawerVisible(false); BukaTarget(); };
            lblTHead.Click += (s, e) => { SetDrawerVisible(false); BukaTarget(); };
            _flowDrawerItems.Controls.Add(pnlTargetMini);

            // 6. Pengaturan & Tentang
            TambahLabelSeksiDrawer("SISTEM", itemW);
            TambahItemDrawer(itemW, IconKind.Settings, "Pengaturan & Cadangan", null, () => BukaPengaturan());
            TambahItemDrawer(itemW, IconKind.Info, "Tentang Secarik", null, () => BukaTentang());

            _flowDrawerItems.ResumeLayout(true);
        }

        private void TambahLabelSeksiDrawer(string judul, int w)
        {
            _flowDrawerItems.Controls.Add(new Label
            {
                Text = judul,
                Font = Theme.Badge,
                ForeColor = Theme.Muted,
                Size = new Size(w, Theme.S(this, 24)),
                TextAlign = ContentAlignment.BottomLeft,
                Margin = new Padding(0, Theme.S(this, 6), 0, Theme.S(this, 2))
            });
        }

        private void TambahItemDrawer(int w, IconKind icon, string label, string? countBadge, Action onClick)
        {
            string txt = string.IsNullOrWhiteSpace(countBadge) ? label : $"{label}   ({countBadge})";
            var btn = new RoundedButton
            {
                Text = txt,
                Icon = icon,
                Variant = ButtonVariant.Secondary,
                Size = new Size(w, Theme.S(this, 36)),
                Margin = new Padding(0, 0, 0, Theme.S(this, 4)),
                AccessibleName = label
            };
            btn.Click += (s, e) =>
            {
                SetDrawerVisible(false);
                onClick();
            };
            _flowDrawerItems.Controls.Add(btn);
        }

        // ==================== 3. API NAVIGASI PUBLIK ANTAR-MODUL ====================

        public void BukaBeranda() => ShowUserControl(new UC_Dashbord(), btnDashboard);

        public void BukaCatatan(int? pilihCatatanId = null, bool mulaiCatatanBaru = false)
        {
            var uc = new UC_Catatan(pilihCatatanId, mulaiCatatanBaru);
            ShowUserControl(uc, btnCatatan);
        }

        public void BukaCatatanDenganFilter(string? jenisFilter = null, string? tagFilter = null, int? ebookIdFilter = null)
        {
            var uc = new UC_Catatan(
                initialNoteId: null,
                startNew: false,
                initialJenisFilter: jenisFilter,
                initialTagFilter: tagFilter,
                initialEbookFilter: ebookIdFilter);
            ShowUserControl(uc, btnCatatan);
        }

        public void BukaCatatanUntukBuku(int ebookId, bool buatBaru)
        {
            var uc = new UC_Catatan(
                initialNoteId: null,
                startNew: buatBaru,
                initialJenisFilter: null,
                initialTagFilter: null,
                initialEbookFilter: buatBaru ? null : ebookId,
                preselectSourceBookId: buatBaru ? ebookId : null);
            ShowUserControl(uc, btnCatatan);
        }

        public void BukaDialogCatatCepat()
        {
            using var dlg = new FormCatatCepat();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.CreatedNoteId.HasValue)
            {
                // Jika sedang di halaman Catatan, langsung tampilkan catatan cepat yang baru dibuat bila editor aman ditinggalkan
                if (pnlContent.Controls.Count == 1 && pnlContent.Controls[0] is UC_Catatan)
                    BukaCatatan(pilihCatatanId: dlg.CreatedNoteId.Value);
            }
        }

        public void BukaKoleksi(bool fokusPencarian = false)
        {
            if (pnlContent.Controls.Count == 1 && pnlContent.Controls[0] is UC_Koleksi aktif)
            {
                SetActiveNav(btnKoleksi);
                if (fokusPencarian) aktif.FokusPencarian();
                return;
            }

            var uc = new UC_Koleksi();
            if (ShowUserControl(uc, btnKoleksi) && fokusPencarian)
            {
                BeginInvoke(new Action(() =>
                {
                    if (!uc.IsDisposed) uc.FokusPencarian();
                }));
            }
        }

        public void BukaProyek() => ShowUserControl(new UC_Proyek(), btnMenuDrawer);

        public void BukaTarget() => ShowUserControl(new UC_Target(), btnTarget);

        public void BukaStatistik(string? modeAwal = null) => ShowUserControl(new UC_Grafik(modeAwal), btnStatistik);

        public void BukaPengaturan() => ShowUserControl(new UC_Setting(), btnsettings);

        public void BukaTentang() => ShowUserControl(new UC_About(), btnsettings);

        /// <summary>Mengatur visibilitas chrome header/footer (dipakai saat Mode Fokus editor atau perbesar Knowledge Graph).</summary>
        public void SetChromeExpanded(bool hideChrome)
        {
            if (hideChrome && _pnlDrawer != null && _pnlDrawer.Visible)
                _pnlDrawer.Visible = false;
            pnlHeader.Visible = !hideChrome;
            pnlFooter.Visible = !hideChrome;
        }

        // ==================== 4. PERGANTIAN KONTEN & PROTEKSI PERUBAHAN ====================

        private bool ShowUserControl(UserControl uc, NavButton? aktif = null, bool checkGuard = true)
        {
            if (checkGuard && !CanLeaveCurrentControl())
            {
                uc.Dispose();
                return false;
            }

            if (_pnlDrawer != null && _pnlDrawer.Visible)
                _pnlDrawer.Visible = false;

            if (!pnlHeader.Visible) pnlHeader.Visible = true;
            if (!pnlFooter.Visible) pnlFooter.Visible = true;

            pnlContent.SuspendLayout();
            try
            {
                foreach (Control lama in pnlContent.Controls.Cast<Control>().ToList())
                {
                    lama.Visible = false;
                    pnlContent.Controls.Remove(lama);
                    lama.Dispose();
                }

                uc.Dock = DockStyle.Fill;
                pnlContent.Controls.Add(uc);
                uc.BringToFront();
            }
            finally
            {
                pnlContent.ResumeLayout(true);
            }

            if (_pnlDrawer != null && _pnlDrawer.Visible)
                _pnlDrawer.BringToFront();

            SetActiveNav(aktif);
            return true;
        }

        private bool CanLeaveCurrentControl()
        {
            foreach (Control c in pnlContent.Controls)
            {
                if (c is INavigationGuard guard && !guard.ConfirmCanLeave())
                    return false;
            }
            return true;
        }

        private void SetActiveNav(NavButton? aktif)
        {
            foreach (var nav in new[] { btnDashboard, btnCatatan, btnKoleksi, btnTarget, btnStatistik, btnMenuDrawer, btnsettings })
                nav.Active = nav == aktif;
        }

        private void OnMainFormClosing(object? sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !CanLeaveCurrentControl())
                e.Cancel = true;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Esc menutup lapisan teratas terlebih dahulu (Popup/Inspector/Fokus di UC_Catatan -> Drawer Menu -> Perbesar Graf)
            if (keyData == Keys.Escape)
            {
                if (_pnlDrawer != null && _pnlDrawer.Visible)
                {
                    SetDrawerVisible(false);
                    return true;
                }
                if (pnlContent.Controls.Count == 1 && pnlContent.Controls[0] is INoteWorkspaceShortcuts wsEsc && wsEsc.HandleEscapeLayer())
                    return true;
            }

            if (keyData == (Keys.Control | Keys.N))
            {
                BukaDialogCatatCepat();
                return true;
            }

            if (keyData == (Keys.Control | Keys.S))
            {
                if (pnlContent.Controls.Count == 1 && pnlContent.Controls[0] is INoteWorkspaceShortcuts wsSave && wsSave.HandleSaveShortcut())
                    return true;
            }

            if (keyData == (Keys.Control | Keys.K))
            {
                if (pnlContent.Controls.Count == 1 && pnlContent.Controls[0] is INoteWorkspaceShortcuts wsLink && wsLink.HandleLinkShortcut())
                    return true;
                BukaKoleksi(fokusPencarian: true);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ==================== 5. SINKRONISASI STATUS DATABASE LOKAL ====================

        private void RefreshFooterStatus()
        {
            if (Theme.IsDesignMode || IsDisposed) return;
            try
            {
                var ringkasan = DatabaseHelper.GetRingkasan();
                _dbConnected = true;
                lblDbStatus.Text = $"Mode lokal   ·   SQLite terhubung ({ringkasan.Total} buku · {ringkasan.Catatan} catatan)";
            }
            catch
            {
                _dbConnected = false;
                lblDbStatus.Text = "Database SQLite tidak terhubung";
            }
            pnlFooter.Invalidate();
        }

        // ==================== 6. TATA LETAK RESPONSIF HEADER & FOOTER ====================

        private void pnlHeader_Resize(object? sender, EventArgs e) => LayoutHeaderControls();

        private void pnlHeaderRight_Resize(object? sender, EventArgs e)
        {
            int btnSz = Theme.S(this, 38);
            int gap = Theme.S(this, 8);
            int top = (pnlHeaderRight.Height - btnSz) / 2;
            btnsettings.SetBounds(pnlHeaderRight.Width - btnSz, top, btnSz, btnSz);
            btnMenuDrawer.SetBounds(btnsettings.Left - gap - btnSz, top, btnSz, btnSz);
            btnCariHeader.SetBounds(btnMenuDrawer.Left - gap - btnSz, top, btnSz, btnSz);
        }

        private void LayoutHeaderControls()
        {
            if (flowNav == null || pnlHeader == null) return;

            // Adaptasi ukuran tombol navigasi saat lebar jendela sempit atau DPI tinggi
            bool wantCompact = pnlHeader.ClientSize.Width < Theme.S(this, 1020);
            if (wantCompact != _compactNavMode)
            {
                _compactNavMode = wantCompact;
                var specs = new (NavButton Btn, string Label, int NormalW, int CompactW)[]
                {
                    (btnDashboard, "Beranda", 116, 44),
                    (btnCatatan,   "Catatan", 114, 44),
                    (btnKoleksi,   "Koleksi", 110, 44),
                    (btnTarget,    "Target",  106, 44),
                    (btnStatistik, "Statistik", 120, 44)
                };
                foreach (var sp in specs)
                {
                    sp.Btn.Text = wantCompact ? "" : sp.Label;
                    sp.Btn.Size = new Size(Theme.S(this, wantCompact ? sp.CompactW : sp.NormalW), Theme.S(this, 40));
                    tipHeader.SetToolTip(sp.Btn, sp.Label);
                }
            }

            int minLeft = pnlBrand.Right + Theme.S(this, 12);
            int maxRight = pnlHeaderRight.Left - Theme.S(this, 12);
            int avail = Math.Max(flowNav.Width, maxRight - minLeft);
            int x = minLeft + Math.Max(0, (avail - flowNav.Width) / 2);
            int idealCenter = (pnlHeader.Width - flowNav.Width) / 2;
            if (idealCenter >= minLeft && idealCenter + flowNav.Width <= maxRight)
                x = idealCenter;
            int y = (pnlHeader.Height - 1 - flowNav.Height) / 2;
            flowNav.Location = new Point(x, Math.Max(4, y));
        }

        private void pnlBrand_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int badgeSz = Theme.S(pnlBrand, 35);
            int by = (pnlBrand.Height - badgeSz) / 2;
            var badgeRect = new Rectangle(0, by, badgeSz, badgeSz);
            UiIcons.DrawLogoBadge(g, badgeRect);

            var textRect = new Rectangle(badgeRect.Right + Theme.S(pnlBrand, 10), 0,
                Math.Max(20, pnlBrand.Width - badgeSz - Theme.S(pnlBrand, 11)), pnlBrand.Height);
            TextRenderer.DrawText(g, "secarik.", Theme.Brand, textRect, Theme.Primary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }

        private void pnlHeader_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
        }

        private void pnlFooter_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Theme.Border))
                g.DrawLine(pen, 0, 0, pnlFooter.Width, 0);

            int dotSz = Theme.S(pnlFooter, 8);
            int dx = Theme.S(pnlFooter, Theme.PageMarginX);
            int dy = (pnlFooter.Height - dotSz) / 2;
            using var dotBrush = new SolidBrush(_dbConnected ? Color.FromArgb(63, 136, 97) : Theme.Danger);
            g.FillEllipse(dotBrush, dx, dy, dotSz, dotSz);
        }

        // Event handler klik navigasi
        private void pnlBrand_Click(object? sender, EventArgs e) => BukaBeranda();
        private void btnDashboard_Click(object? sender, EventArgs e) => BukaBeranda();
        private void btnCatatan_Click(object? sender, EventArgs e) => BukaCatatan();
        private void btnKoleksi_Click(object? sender, EventArgs e) => BukaKoleksi(false);
        private void btnTarget_Click(object? sender, EventArgs e) => BukaTarget();
        private void btnStatistik_Click(object? sender, EventArgs e) => BukaStatistik();
        private void btnCariHeader_Click(object? sender, EventArgs e)
        {
            if (pnlContent.Controls.Count == 1 && pnlContent.Controls[0] is UC_Catatan ucCatatan)
            {
                ucCatatan.FokusPencarianCatatan();
                return;
            }
            BukaKoleksi(fokusPencarian: true);
        }
        private void btnMenuDrawer_Click(object? sender, EventArgs e) => SetDrawerVisible(!(_pnlDrawer?.Visible ?? false));
        private void btnSettings_Click(object? sender, EventArgs e) => BukaPengaturan();
        private void btnAbout_Click(object? sender, EventArgs e) => BukaTentang();
    }
}
