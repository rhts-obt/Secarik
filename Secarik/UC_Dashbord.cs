// ============================================================================
// FILE        : UC_Dashbord.cs
// PERAN       : Halaman Beranda (01-Beranda.png) — menampilkan sapaan netral +
//               tanggal sistem id-ID, kartu Hero bacaan aktif, kartu cincin
//               Target tahunan, 4 kartu metrik, 8 Koleksi terbaru, dan Catatan terbaru.
// DESAIN UI   : UC_Dashbord.Designer.cs
// DAFTAR ISI  :
//   1. State, Konstruktor & Unsubscribe : Setup daftar owner-draw & AppEvents
//   2. MuatUlang()                      : Query GetRingkasan, GetTarget, CountFinishedInYear,
//                                         GetBooks (Sedang Dibaca & limit 8), dan GetNotes
//   3. Lukisan Kartu Hero & Target      : pnlHero_Paint, pnlTargetCard_Paint
//   4. Lukisan Daftar Buku & Catatan    : DrawRecentBookItem, DrawRecentNoteItem
//   5. Event Handler Interaksi          : Buka buku, Tambah buku, Semua buku, Tulis/Buka catatan
// TERKAIT     : DatabaseHelper.cs, Form1.cs, FormBuku.cs, FormDetailBuku.cs
// ============================================================================

using System.Drawing.Drawing2D;

namespace AppPerpustakaan
{
    /// <summary>Halaman Beranda utama Secarik sesuai referensi 01-Beranda.png.</summary>
    public partial class UC_Dashbord : UserControl
    {
        private Ebook? _bacaanAktif;
        private int _totalKoleksi;
        private bool _subscribed;
        private bool _disposing;
        private bool _wasHidden;
        private int _hoverBookIdx = -1;
        private int _hoverNoteIdx = -1;

        private bool TidakAktif => Theme.IsDesignMode || _disposing || Disposing || IsDisposed;

        // ==================== 1. KONSTRUKTOR & SIKLUS HIDUP EVENT ====================

        public UC_Dashbord()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            lblSub.Text = Theme.FormatHariIniLengkap();
            lstRecentBooks.ItemHeight = Theme.S(this, 56);
            lstRecentNotes.ItemHeight = Theme.S(this, 58);

            SiapkanDaftarInteraktif();

            AppEvents.DataChanged += OnDataChanged;
            _subscribed = true;

            Resize += (s, e) => { if (!TidakAktif) SesuaikanTinggiMinimum(); };
            VisibleChanged += (s, e) =>
            {
                if (TidakAktif) return;
                if (!Visible) _wasHidden = true;
                else if (_wasHidden && Parent != null)
                {
                    _wasHidden = false;
                    MuatUlang();
                }
            };

            TataUlangTargetCard();
            TataUlangHeroCard();
            MuatUlang();
        }

        private void UnsubscribeEvents()
        {
            _disposing = true;
            if (_subscribed)
            {
                AppEvents.DataChanged -= OnDataChanged;
                _subscribed = false;
            }
        }

        private void OnDataChanged()
        {
            if (TidakAktif || !IsHandleCreated) return;
            if (Visible && Parent != null) MuatUlang();
        }

        private void SesuaikanTinggiMinimum()
        {
            int minH = Theme.S(this, 590);
            int availH = ClientSize.Height - Padding.Vertical;
            if (availH < minH)
            {
                pnlMain.Dock = DockStyle.Top;
                pnlMain.Height = minH;
            }
            else
            {
                pnlMain.Dock = DockStyle.Fill;
            }
        }

        private void SiapkanDaftarInteraktif()
        {
            lstRecentBooks.DrawItem += DrawRecentBookItem;
            lstRecentBooks.MouseMove += (s, e) =>
            {
                if (TidakAktif) return;
                int idx = lstRecentBooks.IndexFromPoint(e.Location);
                if (idx >= lstRecentBooks.Items.Count) idx = -1;
                if (idx != _hoverBookIdx)
                {
                    _hoverBookIdx = idx;
                    lstRecentBooks.Invalidate();
                    if (idx >= 0 && lstRecentBooks.Items[idx] is Ebook b)
                        tipBeranda.SetToolTip(lstRecentBooks, $"{b.Judul} — {b.Penulis} ({b.StatusBaca})");
                    else
                        tipBeranda.SetToolTip(lstRecentBooks, null);
                }
            };
            lstRecentBooks.MouseLeave += (s, e) => { _hoverBookIdx = -1; lstRecentBooks.Invalidate(); };
            lstRecentBooks.MouseClick += (s, e) =>
            {
                int idx = lstRecentBooks.IndexFromPoint(e.Location);
                if (idx >= 0 && idx < lstRecentBooks.Items.Count && lstRecentBooks.Items[idx] is Ebook b)
                    BukuActionHelper.BukaDetailBuku(this, b.Id);
            };
            lstRecentBooks.MouseDoubleClick += (s, e) =>
            {
                int idx = lstRecentBooks.IndexFromPoint(e.Location);
                if (idx >= 0 && idx < lstRecentBooks.Items.Count && lstRecentBooks.Items[idx] is Ebook b)
                    BukuActionHelper.BukaPembacaPdf(this, b.Id);
            };

            lstRecentNotes.DrawItem += DrawRecentNoteItem;
            lstRecentNotes.MouseMove += (s, e) =>
            {
                if (TidakAktif) return;
                int idx = lstRecentNotes.IndexFromPoint(e.Location);
                if (idx >= lstRecentNotes.Items.Count) idx = -1;
                if (idx != _hoverNoteIdx)
                {
                    _hoverNoteIdx = idx;
                    lstRecentNotes.Invalidate();
                    if (idx >= 0 && lstRecentNotes.Items[idx] is Note n)
                        tipBeranda.SetToolTip(lstRecentNotes, $"{n.JudulTampil} ({NoteTypes.LabelTampil(n.Jenis)} · {n.SumberRingkas})");
                    else
                        tipBeranda.SetToolTip(lstRecentNotes, null);
                }
            };
            lstRecentNotes.MouseLeave += (s, e) => { _hoverNoteIdx = -1; lstRecentNotes.Invalidate(); };
            lstRecentNotes.MouseClick += (s, e) =>
            {
                int idx = lstRecentNotes.IndexFromPoint(e.Location);
                if (idx >= 0 && idx < lstRecentNotes.Items.Count && lstRecentNotes.Items[idx] is Note n)
                    (FindForm() as Form1)?.BukaCatatan(pilihCatatanId: n.Id);
            };
        }

        // ==================== 2. PEMUATAN DATA BERANDA ====================

        /// <summary>Memuat ulang seluruh kartu metrik, bacaan aktif, target tahunan, 8 buku terbaru, dan catatan terbaru.</summary>
        public void MuatUlang()
        {
            if (TidakAktif) return;
            lblSub.Text = Theme.FormatHariIniLengkap();

            try
            {
                var ringkasan = DatabaseHelper.GetRingkasan();
                _totalKoleksi = ringkasan.Total;

                int tahun = DateTime.Now.Year;
                int target = DatabaseHelper.GetTarget(tahun);
                int selesaiTahunIni = DatabaseHelper.CountFinishedInYear(tahun);

                // 1. Buku berstatus "Sedang Dibaca" yang paling baru ditambahkan (GetBooks terurut Id DESC)
                var sedangList = DatabaseHelper.GetBooks(status: "Sedang Dibaca", limit: 1);
                _bacaanAktif = sedangList.FirstOrDefault();
                PerbaruiTombolHero();
                pnlHero.Invalidate();

                // 2. Kartu Target Tahunan (cincin dibatasi 0–100%, angka aktual tetap utuh)
                if (target > 0)
                {
                    int persenVisual = Math.Clamp((int)Math.Round(selesaiTahunIni * 100.0 / target), 0, 100);
                    ringTarget.Value = persenVisual;
                    ringTarget.CenterText = $"{persenVisual}%";
                    ringTarget.RingColor = selesaiTahunIni >= target ? Theme.Accent : Theme.Primary;
                    lblTargetAngka.Text = $"{selesaiTahunIni} / {target} buku";

                    int sisa = target - selesaiTahunIni;
                    if (sisa > 0)
                        lblTargetSisa.Text = $"{sisa} buku lagi untuk mencapai target";
                    else if (sisa == 0)
                        lblTargetSisa.Text = "Target membaca tahun ini telah tercapai";
                    else
                        lblTargetSisa.Text = $"Melampaui target (+{-sisa} buku tahun ini)";
                }
                else
                {
                    ringTarget.Value = 0;
                    ringTarget.CenterText = "0%";
                    ringTarget.RingColor = Theme.Primary;
                    lblTargetAngka.Text = "Target belum diatur";
                    lblTargetSisa.Text = selesaiTahunIni > 0
                        ? $"{selesaiTahunIni} buku selesai dibaca tahun ini"
                        : "Tetapkan target tahunan untuk melacak progres";
                }

                // 3. Empat Kartu Metrik
                cardTotal.ValueText = ringkasan.Total.ToString();
                cardSedang.ValueText = ringkasan.Sedang.ToString();
                cardSelesai.ValueText = ringkasan.Selesai.ToString();
                cardCatatan.ValueText = ringkasan.Catatan.ToString();
                tipBeranda.SetToolTip(cardTotal, $"{ringkasan.Belum} belum dibaca · {ringkasan.Referensi} referensi");
                tipBeranda.SetToolTip(cardCatatan,
                    $"{ringkasan.CatatanIde} ide permanen · {ringkasan.CatatanReferensi} referensi · {ringkasan.CatatanCepat} di Kotak Masuk · {ringkasan.TautanBerarahUnik} tautan");

                lblNotesTitle.Text = ringkasan.CatatanCepat > 0
                    ? $"Catatan terbaru   ·   {ringkasan.CatatanCepat} di Kotak Masuk"
                    : "Catatan terbaru";

                // 4. Koleksi Terbaru (mempertahankan akses ke 8 buku terbaru dengan scroll + tombol Semua buku)
                var bukuTerbaru = DatabaseHelper.GetBooks(limit: 8);
                lstRecentBooks.BeginUpdate();
                lstRecentBooks.Items.Clear();
                foreach (var b in bukuTerbaru) lstRecentBooks.Items.Add(b);
                lstRecentBooks.EndUpdate();
                bool bukuKosong = bukuTerbaru.Count == 0;
                lblKosong.Visible = bukuKosong;
                lstRecentBooks.Visible = !bukuKosong;

                // 5. Catatan Terbaru
                var catatanTerbaru = DatabaseHelper.GetNotes().Take(8).ToList();
                lstRecentNotes.BeginUpdate();
                lstRecentNotes.Items.Clear();
                foreach (var n in catatanTerbaru) lstRecentNotes.Items.Add(n);
                lstRecentNotes.EndUpdate();
                bool catatanKosong = catatanTerbaru.Count == 0;
                lblCatatanKosong.Visible = catatanKosong;
                lstRecentNotes.Visible = !catatanKosong;
            }
            catch (Exception ex)
            {
                lblKosong.Text = "Data tidak dapat dimuat:\n" + ex.Message;
                lblKosong.Visible = true;
                lstRecentBooks.Visible = false;
            }
        }

        private void PerbaruiTombolHero()
        {
            if (_bacaanAktif != null)
            {
                btnBukaBukuHero.Text = "Buka buku";
                btnBukaBukuHero.Icon = IconKind.ArrowRight;
                btnBukaBukuHero.Size = new Size(Theme.S(this, 146), Theme.S(this, 40));
                tipBeranda.SetToolTip(pnlHero, $"{_bacaanAktif.Judul} — {_bacaanAktif.Penulis}");
            }
            else if (_totalKoleksi > 0)
            {
                btnBukaBukuHero.Text = "Pilih bacaan";
                btnBukaBukuHero.Icon = IconKind.ArrowRight;
                btnBukaBukuHero.Size = new Size(Theme.S(this, 156), Theme.S(this, 40));
                tipBeranda.SetToolTip(pnlHero, null);
            }
            else
            {
                btnBukaBukuHero.Text = "Tambah buku";
                btnBukaBukuHero.Icon = IconKind.Plus;
                btnBukaBukuHero.Size = new Size(Theme.S(this, 162), Theme.S(this, 40));
                tipBeranda.SetToolTip(pnlHero, null);
            }
            TataUlangHeroCard();
        }

        // ==================== 3. LUKISAN KARTU HERO & KARTU TARGET ====================

        private void pnlHero_Resize(object? sender, EventArgs e) => TataUlangHeroCard();

        private void TataUlangHeroCard()
        {
            int padX = Theme.S(this, 28);
            int padBottom = Theme.S(this, 22);
            btnBukaBukuHero.Location = new Point(padX, Math.Max(Theme.S(this, 90), pnlHero.Height - btnBukaBukuHero.Height - padBottom));
        }

        private void pnlHero_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padX = Theme.S(this, 28);
            bool showIllustration = pnlHero.Width >= Theme.S(this, 460);
            int rightReserve = showIllustration ? Theme.S(this, 230) : padX;
            int textW = Math.Max(120, pnlHero.Width - padX - rightReserve);

            if (showIllustration)
            {
                BookCoverRenderer.DrawHeroIllustration(g, pnlHero.ClientRectangle,
                    _bacaanAktif?.Judul ?? "Secarik",
                    _bacaanAktif?.Penulis ?? "Perpustakaan Pribadi");
            }

            // Label atas berikon buku terbuka
            int iconSz = Theme.S(this, 17);
            int topY = Theme.S(this, 24);
            Color softCream = Color.FromArgb(215, 230, 221);
            UiIcons.Draw(g, IconKind.OpenBook, new Rectangle(padX, topY, iconSz, iconSz), softCream, 1.7f);

            string topCaption = _bacaanAktif != null
                ? "Sedang dibaca"
                : (_totalKoleksi > 0 ? "Bacaan aktif" : "Perpustakaan pribadi");
            TextRenderer.DrawText(g, topCaption, Theme.Body,
                new Rectangle(padX + iconSz + Theme.S(this, 8), topY - 2, textW - iconSz - 8, Theme.S(this, 22)),
                softCream, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            // Judul besar & subjudul
            string heroTitle = _bacaanAktif != null
                ? _bacaanAktif.Judul
                : (_totalKoleksi > 0 ? "Belum ada bacaan aktif" : "Mulai koleksi bacaanmu");
            string heroSub = _bacaanAktif != null
                ? (string.IsNullOrWhiteSpace(_bacaanAktif.Kategori)
                    ? _bacaanAktif.Penulis
                    : $"{_bacaanAktif.Penulis}   ·   {_bacaanAktif.Kategori}")
                : (_totalKoleksi > 0
                    ? "Buka salah satu buku di Koleksi untuk melanjutkannya di sini."
                    : "Tambahkan berkas PDF lokal untuk mulai membaca dan menulis catatan.");

            TextRenderer.DrawText(g, heroTitle, Theme.HeroHeading,
                new Rectangle(padX, topY + Theme.S(this, 26), textW, Theme.S(this, 42)),
                Color.FromArgb(250, 249, 244),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

            TextRenderer.DrawText(g, heroSub, Theme.Body,
                new Rectangle(padX, topY + Theme.S(this, 70), textW, Theme.S(this, 24)),
                softCream,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }

        private void pnlTargetCard_Resize(object? sender, EventArgs e) => TataUlangTargetCard();

        private void TataUlangTargetCard()
        {
            int pad = Theme.S(this, 22);
            lblTargetHeading.Location = new Point(pad, Theme.S(this, 18));

            int ringSz = Math.Min(Theme.S(this, 108), Math.Max(72, pnlTargetCard.Height - Theme.S(this, 76)));
            ringTarget.SetBounds(pad + Theme.S(this, 8), Theme.S(this, 56), ringSz, ringSz);

            int rx = ringTarget.Right + Theme.S(this, 20);
            int rw = Math.Max(80, pnlTargetCard.Width - rx - pad);
            lblTargetAngka.SetBounds(rx, Theme.S(this, 62), rw, Theme.S(this, 34));
            lblTargetSisa.SetBounds(rx, Theme.S(this, 97), rw, Theme.S(this, 24));
            btnLihatProgres.SetBounds(rx - Theme.S(this, 6), Theme.S(this, 127), Theme.S(this, 134), Theme.S(this, 34));
        }

        private void pnlTargetCard_Paint(object? sender, PaintEventArgs e)
        {
            int sz = Theme.S(this, 22);
            int pad = Theme.S(this, 22);
            UiIcons.Draw(e.Graphics, IconKind.Target,
                new Rectangle(pnlTargetCard.Width - pad - sz, Theme.S(this, 18), sz, sz),
                Theme.Primary, 1.75f);
        }

        // ==================== 4. LUKISAN ITEM KOLEKSI & CATATAN TERBARU ====================

        private void DrawRecentBookItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstRecentBooks.Items.Count) return;
            if (lstRecentBooks.Items[e.Index] is not Ebook b) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool hover = e.Index == _hoverBookIdx;

            using (var bg = new SolidBrush(hover ? Theme.SurfaceMuted : Theme.Surface))
                g.FillRectangle(bg, e.Bounds);

            if (e.Index > 0)
            {
                using var linePen = new Pen(Theme.Border);
                g.DrawLine(linePen, e.Bounds.X, e.Bounds.Y, e.Bounds.Right, e.Bounds.Y);
            }

            int cw = Theme.S(this, 30);
            int ch = Theme.S(this, 42);
            var coverRect = new Rectangle(e.Bounds.X + Theme.S(this, 4), e.Bounds.Y + (e.Bounds.Height - ch) / 2, cw, ch);
            BookCoverRenderer.DrawCover(g, coverRect, b.Judul, b.Penulis);

            int arrowSz = Theme.S(this, 16);
            var arrowRect = new Rectangle(e.Bounds.Right - arrowSz - Theme.S(this, 6),
                e.Bounds.Y + (e.Bounds.Height - arrowSz) / 2, arrowSz, arrowSz);
            UiIcons.Draw(g, IconKind.ArrowUpRight, arrowRect, hover ? Theme.Primary : Theme.Ink, 1.7f);

            Size pillSz = Theme.MeasureStatusBadge(this, b.StatusBaca);
            var pillRect = new Rectangle(arrowRect.X - pillSz.Width - Theme.S(this, 16),
                e.Bounds.Y + (e.Bounds.Height - pillSz.Height) / 2, pillSz.Width, pillSz.Height);
            Theme.DrawStatusBadge(g, this, b.StatusBaca, pillRect);

            int textX = coverRect.Right + Theme.S(this, 14);
            int textW = Math.Max(40, pillRect.X - textX - Theme.S(this, 12));
            const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                       TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

            TextRenderer.DrawText(g, b.Judul, Theme.BodyMedium,
                new Rectangle(textX, e.Bounds.Y + Theme.S(this, 8), textW, Theme.S(this, 21)), Theme.Ink, tf);
            TextRenderer.DrawText(g, b.Penulis, Theme.Small,
                new Rectangle(textX, e.Bounds.Y + Theme.S(this, 29), textW, Theme.S(this, 19)), Theme.Muted, tf);
        }

        private void DrawRecentNoteItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstRecentNotes.Items.Count) return;
            if (lstRecentNotes.Items[e.Index] is not Note n) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var clearBrush = new SolidBrush(Theme.Surface))
                g.FillRectangle(clearBrush, e.Bounds);

            bool hover = e.Index == _hoverNoteIdx;
            var cardRect = new Rectangle(e.Bounds.X, e.Bounds.Y + Theme.S(this, 3),
                e.Bounds.Width - 1, e.Bounds.Height - Theme.S(this, 7));
            using (var path = Theme.RoundRect(cardRect, Theme.S(this, 11)))
            using (var fill = new SolidBrush(hover ? Theme.PrimarySoft : Theme.SurfaceMuted))
            {
                g.FillPath(fill, path);
            }

            int iconSz = Theme.S(this, 18);
            var iconRect = new Rectangle(cardRect.X + Theme.S(this, 14),
                cardRect.Y + (cardRect.Height - iconSz) / 2, iconSz, iconSz);
            UiIcons.Draw(g, IconKind.Document, iconRect, Theme.Primary, 1.7f);

            int textX = iconRect.Right + Theme.S(this, 12);
            int textW = Math.Max(30, cardRect.Right - textX - Theme.S(this, 12));
            const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                       TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

            string judul = n.JudulTampil;
            string meta = $"{NoteTypes.LabelTampil(n.Jenis)}   ·   {n.SumberRingkas}   ·   {Theme.FormatTanggal(n.TanggalDiubah)}";

            TextRenderer.DrawText(g, judul, Theme.BodyMedium,
                new Rectangle(textX, cardRect.Y + Theme.S(this, 6), textW, Theme.S(this, 20)), Theme.Ink, tf);
            TextRenderer.DrawText(g, meta, Theme.Small,
                new Rectangle(textX, cardRect.Y + Theme.S(this, 26), textW, Theme.S(this, 18)), Theme.Muted, tf);
        }

        // ==================== 5. EVENT HANDLER AKSI & NAVIGASI ====================

        private void btnTambahBuku_Click(object? sender, EventArgs e)
        {
            using var form = new FormBuku();
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                MuatUlang();
        }

        private void btnBukaBukuHero_Click(object? sender, EventArgs e)
        {
            if (_bacaanAktif != null)
            {
                BukuActionHelper.BukaPembacaPdf(this, _bacaanAktif.Id);
            }
            else if (_totalKoleksi > 0)
            {
                (FindForm() as Form1)?.BukaKoleksi();
            }
            else
            {
                btnTambahBuku_Click(sender, e);
            }
        }

        private void btnLihatProgres_Click(object? sender, EventArgs e) =>
            (FindForm() as Form1)?.BukaTarget();

        private void btnSemuaBuku_Click(object? sender, EventArgs e) =>
            (FindForm() as Form1)?.BukaKoleksi();

        private void btnTulisCatatan_Click(object? sender, EventArgs e) =>
            (FindForm() as Form1)?.BukaCatatan(mulaiCatatanBaru: true);

        private void btnCatatCepatHeader_Click(object? sender, EventArgs e) =>
            (FindForm() as Form1)?.BukaDialogCatatCepat();
    }
}
