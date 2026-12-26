// ============================================================================
// FILE        : UC_Koleksi.cs
// PERAN       : Halaman Koleksi Buku dalam dua tampilan terpadu:
//               - Mode Grid Kartu (02-Koleksi-Grid.png): 4 kolom responsif
//                 (turun ke 3/2 kolom saat jendela menyempit), sampul buku,
//                 judul berelipsis + tooltip, badge status, dan tombol baca cepat.
//               - Mode Daftar Tabel (03-Koleksi-Daftar.png): thumbnail sampul,
//                 judul & penulis, kategori, badge status, serta 3 ikon aksi
//                 (Baca, Ubah, Menu Status Cepat / Detail / Hapus).
//               Kedua tampilan berbagi satu sumber data, filter, dan seleksi.
// DESAIN UI   : UC_Koleksi.Designer.cs
// TERKAIT     : DatabaseHelper.cs, FormBuku.cs, FormDetailBuku.cs, FormPembaca.cs
// ============================================================================

using System.Drawing.Drawing2D;

namespace AppPerpustakaan
{
    /// <summary>Modul pengelolaan koleksi buku PDF dengan pilihan tampilan Grid dan Daftar.</summary>
    public partial class UC_Koleksi : UserControl
    {
        private const string SemuaKategori = "Semua kategori";
        private const string SemuaStatus = "Semua status";

        private bool _memuat;
        private bool _subscribed;
        private bool _disposing;
        private bool _wasHidden;
        private bool _modeGrid = true;
        private List<Ebook> _daftarBuku = new();
        private int? _selectedBookId;
        private int _hoverRow = -1;
        private int _hoverActionSlot = -1; // 0 = Baca, 1 = Ubah, 2 = Lainnya

        private BookGridCanvas _gridCanvas = null!;

        private bool TidakAktif => Theme.IsDesignMode || _disposing || Disposing || IsDisposed;

        // ==================== 1. KONSTRUKTOR & INISIALISASI ====================

        public UC_Koleksi()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            tipKoleksi.SetToolTip(btnViewGrid, "Tampilan Grid Kartu");
            tipKoleksi.SetToolTip(btnViewList, "Tampilan Daftar Tabel");

            // Kanvas Grid Kartu double-buffered responsif
            _gridCanvas = new BookGridCanvas(tipKoleksi) { Dock = DockStyle.Fill };
            _gridCanvas.SelectionChanged += id => SyncSelection(id, fromGrid: true);
            _gridCanvas.CardClicked += id => { SyncSelection(id, fromGrid: true); BukuActionHelper.BukaDetailBuku(this, id); };
            _gridCanvas.QuickReadClicked += id => { SyncSelection(id, fromGrid: true); BukuActionHelper.BukaPembacaPdf(this, id); };
            _gridCanvas.CardDoubleClicked += id => { SyncSelection(id, fromGrid: true); BukuActionHelper.BukaPembacaPdf(this, id); };
            _gridCanvas.CardRightClicked += (id, pt) =>
            {
                SyncSelection(id, fromGrid: true);
                BukaContextMenuBuku(id, _gridCanvas, pt);
            };
            _gridCanvas.DeleteRequested += () => HapusTerpilih();
            pnlViewport.Controls.Add(_gridCanvas);
            _gridCanvas.BringToFront();

            SiapkanTabelDaftar();

            btnViewGrid.Click += (s, e) => SetViewMode(grid: true);
            btnViewList.Click += (s, e) => SetViewMode(grid: false);

            txtCari.Inner.TextChanged += (s, e) => MuatBuku();
            cmbKategori.Inner.SelectedIndexChanged += (s, e) => MuatBuku();
            cmbStatus.Inner.SelectedIndexChanged += (s, e) => MuatBuku();

            AppEvents.DataChanged += OnDataChanged;
            _subscribed = true;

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

        /// <summary>Memfokuskan kotak pencarian (dipanggil saat tombol Cari di header diklik).</summary>
        public void FokusPencarian()
        {
            txtCari.FocusInput();
            txtCari.Inner.SelectAll();
        }

        private void SetViewMode(bool grid)
        {
            _modeGrid = grid;
            btnViewGrid.Selected = grid;
            btnViewList.Selected = !grid;
            PerbaruiVisibilitasKontainer();
            SyncSelection(_selectedBookId, fromGrid: !grid);
        }

        private void PerbaruiVisibilitasKontainer()
        {
            bool kosong = _daftarBuku.Count == 0;
            lblKosong.Visible = kosong;
            _gridCanvas.Visible = !kosong && _modeGrid;
            pnlGrid.Visible = !kosong && !_modeGrid;
            if (kosong) lblKosong.BringToFront();
        }

        // ==================== 2. KONFIGURASI TABEL DAFTAR (03-Koleksi-Daftar.png) ====================

        private void SiapkanTabelDaftar()
        {
            Theme.StyleGrid(dgvBuku);
            dgvBuku.RowTemplate.Height = Theme.S(this, 62);
            dgvBuku.ShowCellToolTips = true;

            dgvBuku.SelectionChanged += (s, e) =>
            {
                if (_memuat || dgvBuku.SelectedRows.Count == 0) return;
                var v = dgvBuku.SelectedRows[0].Cells[colId.Index].Value;
                if (v != null) _selectedBookId = Convert.ToInt32(v);
                _gridCanvas.SelectedBookId = _selectedBookId;
            };

            dgvBuku.CellPainting += DgvBuku_CellPainting;
            dgvBuku.CellMouseMove += DgvBuku_CellMouseMove;
            dgvBuku.CellMouseLeave += (s, e) =>
            {
                if (_hoverRow != -1 || _hoverActionSlot != -1)
                {
                    _hoverRow = -1;
                    _hoverActionSlot = -1;
                    dgvBuku.Cursor = Cursors.Default;
                    dgvBuku.Invalidate();
                }
            };
            dgvBuku.CellMouseClick += DgvBuku_CellMouseClick;
        }

        private Ebook? GetBookAtRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvBuku.Rows.Count) return null;
            var val = dgvBuku.Rows[rowIndex].Cells[colId.Index].Value;
            if (val == null) return null;
            int id = Convert.ToInt32(val);
            return _daftarBuku.FirstOrDefault(x => x.Id == id);
        }

        private Rectangle GetActionIconBounds(Rectangle cellBounds, int slot)
        {
            int btnSz = Theme.S(this, 30);
            int gap = Theme.S(this, 6);
            int startX = cellBounds.X + Theme.S(this, 8);
            int y = cellBounds.Y + (cellBounds.Height - btnSz) / 2;
            return new Rectangle(startX + slot * (btnSz + gap), y, btnSz, btnSz);
        }

        private int HitTestActionSlot(Rectangle cellBounds, Point mouseInGrid)
        {
            for (int i = 0; i < 3; i++)
            {
                if (GetActionIconBounds(cellBounds, i).Contains(mouseInGrid))
                    return i;
            }
            return -1;
        }

        private void DgvBuku_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Graphics == null) return;
            var b = GetBookAtRow(e.RowIndex);
            if (b == null) return;

            var g = e.Graphics;
            e.PaintBackground(e.ClipBounds, true);
            using (var borderPen = new Pen(Theme.Border))
                g.DrawLine(borderPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);

            if (e.ColumnIndex == colJudul.Index)
            {
                int cw = Theme.S(this, 32);
                int ch = Theme.S(this, 44);
                var coverRect = new Rectangle(e.CellBounds.X + Theme.S(this, 12),
                    e.CellBounds.Y + (e.CellBounds.Height - ch) / 2, cw, ch);
                BookCoverRenderer.DrawCover(g, coverRect, b.Judul, b.Penulis);

                int tx = coverRect.Right + Theme.S(this, 14);
                int tw = Math.Max(30, e.CellBounds.Right - tx - Theme.S(this, 12));
                const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                           TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

                TextRenderer.DrawText(g, b.Judul, Theme.BodyMedium,
                    new Rectangle(tx, e.CellBounds.Y + Theme.S(this, 10), tw, Theme.S(this, 21)), Theme.Ink, tf);
                TextRenderer.DrawText(g, b.Penulis, Theme.Small,
                    new Rectangle(tx, e.CellBounds.Y + Theme.S(this, 31), tw, Theme.S(this, 19)), Theme.Muted, tf);
                e.Handled = true;
            }
            else if (e.ColumnIndex == colStatus.Index)
            {
                Size pillSz = Theme.MeasureStatusBadge(this, b.StatusBaca);
                var pillRect = new Rectangle(e.CellBounds.X + Theme.S(this, 12),
                    e.CellBounds.Y + (e.CellBounds.Height - pillSz.Height) / 2,
                    Math.Min(pillSz.Width, e.CellBounds.Width - Theme.S(this, 16)), pillSz.Height);
                Theme.DrawStatusBadge(g, this, b.StatusBaca, pillRect);
                e.Handled = true;
            }
            else if (e.ColumnIndex == colAksi.Index)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                IconKind[] icons = { IconKind.OpenBook, IconKind.EditPencil, IconKind.MoreHorizontal };
                int iconSz = Theme.S(this, 17);
                for (int i = 0; i < 3; i++)
                {
                    var box = GetActionIconBounds(e.CellBounds, i);
                    bool hover = _hoverRow == e.RowIndex && _hoverActionSlot == i;
                    if (hover)
                    {
                        using var hp = Theme.RoundRect(box, Theme.S(this, 7));
                        using var hb = new SolidBrush(Theme.PrimarySoft);
                        g.FillPath(hb, hp);
                    }
                    var ir = new Rectangle(box.X + (box.Width - iconSz) / 2, box.Y + (box.Height - iconSz) / 2, iconSz, iconSz);
                    UiIcons.Draw(g, icons[i], ir, hover ? Theme.Primary : Theme.Ink, 1.7f);
                }
                e.Handled = true;
            }
        }

        private void DgvBuku_CellMouseMove(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                dgvBuku.Cursor = Cursors.Default;
                return;
            }

            if (e.ColumnIndex == colAksi.Index)
            {
                var cellRect = dgvBuku.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                Point mousePt = new Point(cellRect.X + e.X, cellRect.Y + e.Y);
                int slot = HitTestActionSlot(cellRect, mousePt);
                if (slot != _hoverActionSlot || e.RowIndex != _hoverRow)
                {
                    _hoverRow = e.RowIndex;
                    _hoverActionSlot = slot;
                    dgvBuku.InvalidateRow(e.RowIndex);
                }
                dgvBuku.Cursor = slot >= 0 ? Cursors.Hand : Cursors.Default;
            }
            else
            {
                if (_hoverActionSlot != -1)
                {
                    int prev = _hoverRow;
                    _hoverRow = -1;
                    _hoverActionSlot = -1;
                    if (prev >= 0 && prev < dgvBuku.RowCount) dgvBuku.InvalidateRow(prev);
                }
                dgvBuku.Cursor = Cursors.Hand;
            }
        }

        private void DgvBuku_CellMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var b = GetBookAtRow(e.RowIndex);
            if (b == null) return;

            SyncSelection(b.Id, fromGrid: false);

            if (e.Button == MouseButtons.Right)
            {
                var cellRect = dgvBuku.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                BukaContextMenuBuku(b.Id, dgvBuku, new Point(cellRect.X + e.X, cellRect.Y + e.Y));
                return;
            }

            if (e.Button != MouseButtons.Left) return;

            if (e.ColumnIndex == colAksi.Index)
            {
                var cellRect = dgvBuku.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                int slot = HitTestActionSlot(cellRect, new Point(cellRect.X + e.X, cellRect.Y + e.Y));
                if (slot == 0) BukuActionHelper.BukaPembacaPdf(this, b.Id);
                else if (slot == 1) BukuActionHelper.UbahBuku(this, b.Id);
                else if (slot == 2)
                {
                    var btnRect = GetActionIconBounds(cellRect, 2);
                    BukaContextMenuBuku(b.Id, dgvBuku, new Point(btnRect.Left, btnRect.Bottom + 2));
                }
                return;
            }

            // Klik baris buku di kolom judul/kategori/status membuka dialog Detail Buku
            BukuActionHelper.BukaDetailBuku(this, b.Id);
        }

        // ==================== 3. PEMUATAN DATA & SINKRONISASI SELEKSI ====================

        public void MuatUlang()
        {
            if (TidakAktif) return;
            _memuat = true;
            try
            {
                string kategoriLama = cmbKategori.Inner.Text;
                string statusLama = cmbStatus.Inner.Text;

                cmbKategori.Items.Clear();
                cmbKategori.Items.Add(SemuaKategori);
                foreach (var c in DatabaseHelper.GetCategories()) cmbKategori.Items.Add(c.NamaKategori);
                int ik = cmbKategori.Inner.FindStringExact(kategoriLama);
                cmbKategori.SelectedIndex = ik >= 0 ? ik : 0;

                cmbStatus.Items.Clear();
                cmbStatus.Items.Add(SemuaStatus);
                foreach (var st in Theme.StatusBaca) cmbStatus.Items.Add(st);
                int isx = cmbStatus.Inner.FindStringExact(statusLama);
                cmbStatus.SelectedIndex = isx >= 0 ? isx : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat kategori:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _memuat = false;
            }
            MuatBuku();
        }

        private void MuatBuku()
        {
            if (_memuat || TidakAktif) return;
            try
            {
                string? kategori = cmbKategori.SelectedIndex > 0 ? cmbKategori.Inner.Text : null;
                string? status = cmbStatus.SelectedIndex > 0 ? cmbStatus.Inner.Text : null;

                _daftarBuku = DatabaseHelper.GetBooks(txtCari.Text, kategori, status);
                if (_selectedBookId.HasValue && !_daftarBuku.Any(b => b.Id == _selectedBookId.Value))
                    _selectedBookId = _daftarBuku.FirstOrDefault()?.Id;

                lblSub.Text = $"Secarik Ilmu   /   {_daftarBuku.Count} buku";
                lblKosong.Text = string.IsNullOrWhiteSpace(txtCari.Text) && cmbKategori.SelectedIndex <= 0 && cmbStatus.SelectedIndex <= 0
                    ? "Belum ada buku dalam koleksi.\r\nKlik \"+ Tambah buku\" untuk menambahkan PDF pertamamu."
                    : "Tidak ada buku yang cocok dengan pencarian atau filter aktif.";

                // Sinkronkan Grid
                _gridCanvas.SetBooks(_daftarBuku, _selectedBookId);

                // Sinkronkan Tabel Daftar
                _memuat = true;
                try
                {
                    dgvBuku.Rows.Clear();
                    foreach (var b in _daftarBuku)
                    {
                        int r = dgvBuku.Rows.Add(
                            b.Id,
                            $"{b.Judul} — {b.Penulis}",
                            string.IsNullOrWhiteSpace(b.Kategori) ? "-" : b.Kategori,
                            b.StatusBaca,
                            "");
                        dgvBuku.Rows[r].Cells[colJudul.Index].ToolTipText = $"{b.Judul}\nPenulis: {b.Penulis}";
                        dgvBuku.Rows[r].Cells[colAksi.Index].ToolTipText = "Baca PDF  ·  Ubah  ·  Menu lainnya";
                        if (_selectedBookId.HasValue && b.Id == _selectedBookId.Value)
                            dgvBuku.Rows[r].Selected = true;
                    }
                    if (!_selectedBookId.HasValue) dgvBuku.ClearSelection();
                }
                finally
                {
                    _memuat = false;
                }

                PerbaruiVisibilitasKontainer();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat daftar buku:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SyncSelection(int? bookId, bool fromGrid)
        {
            _selectedBookId = bookId;
            if (!fromGrid)
            {
                _gridCanvas.SelectedBookId = bookId;
            }
            else
            {
                _memuat = true;
                try
                {
                    dgvBuku.ClearSelection();
                    if (bookId.HasValue)
                    {
                        for (int i = 0; i < dgvBuku.Rows.Count; i++)
                        {
                            var v = dgvBuku.Rows[i].Cells[colId.Index].Value;
                            if (v != null && Convert.ToInt32(v) == bookId.Value)
                            {
                                dgvBuku.Rows[i].Selected = true;
                                break;
                            }
                        }
                    }
                }
                finally
                {
                    _memuat = false;
                }
            }
        }

        // ==================== 4. MENU STATUS CEPAT & AKSI CRUD ====================

        private void BukaContextMenuBuku(int bookId, Control anchor, Point location)
        {
            var buku = _daftarBuku.FirstOrDefault(x => x.Id == bookId);
            if (buku == null) return;

            ctxStatus.Items.Clear();
            ctxStatus.Items.Add("Baca PDF", null, (s, e) => BukuActionHelper.BukaPembacaPdf(this, bookId));
            ctxStatus.Items.Add("Detail buku", null, (s, e) => BukuActionHelper.BukaDetailBuku(this, bookId));
            ctxStatus.Items.Add("Catatan buku ini", null, (s, e) => (FindForm() as Form1)?.BukaCatatanUntukBuku(bookId, buatBaru: false));
            ctxStatus.Items.Add("Buat catatan referensi dari buku ini", null, (s, e) => (FindForm() as Form1)?.BukaCatatanUntukBuku(bookId, buatBaru: true));
            ctxStatus.Items.Add("Ubah metadata...", null, (s, e) => BukuActionHelper.UbahBuku(this, bookId));
            ctxStatus.Items.Add(new ToolStripSeparator());

            foreach (var st in Theme.StatusBaca)
            {
                string status = st;
                var item = new ToolStripMenuItem($"Status: {status}")
                {
                    Checked = buku.StatusBaca == status
                };
                item.Click += (s, e) =>
                {
                    try { DatabaseHelper.UpdateBookStatus(bookId, status); }
                    catch (Exception ex) { MessageBox.Show(FindForm(), "Gagal mengubah status buku:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                };
                ctxStatus.Items.Add(item);
            }

            ctxStatus.Items.Add(new ToolStripSeparator());
            var hapusItem = new ToolStripMenuItem("Hapus buku...") { ForeColor = Theme.Danger };
            hapusItem.Click += (s, e) => BukuActionHelper.KonfirmasiDanHapusBuku(this, bookId);
            ctxStatus.Items.Add(hapusItem);

            ctxStatus.Show(anchor, location);
        }

        private void btnTambahBuku_Click(object? sender, EventArgs e)
        {
            using var form = new FormBuku();
            form.ShowDialog(FindForm());
        }

        private void dgvBuku_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex == colAksi.Index) return;
            var b = GetBookAtRow(e.RowIndex);
            if (b != null) BukuActionHelper.BukaPembacaPdf(this, b.Id);
        }

        private void dgvBuku_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && _selectedBookId.HasValue)
            {
                e.Handled = true;
                HapusTerpilih();
            }
            else if (e.KeyCode == Keys.Enter && _selectedBookId.HasValue)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                BukuActionHelper.BukaDetailBuku(this, _selectedBookId.Value);
            }
        }

        private void HapusTerpilih()
        {
            if (!_selectedBookId.HasValue) return;
            BukuActionHelper.KonfirmasiDanHapusBuku(this, _selectedBookId.Value);
        }

        // ==================== 5. KANVAS GRID KARTU BUKU RESPONSIF (02-Koleksi-Grid.png) ====================

        /// <summary>
        /// Kanvas Grid Kartu berbasis GDI+ double-buffered: 4 kolom jika lebar muat, otomatis turun ke 3/2 kolom
        /// saat jendela dipersempit, lengkap dengan elipsis + tooltip judul panjang dan tombol baca cepat.
        /// </summary>
        private sealed class BookGridCanvas : ScrollableControl
        {
            private readonly ToolTip _tip;
            private List<Ebook> _books = new();
            private int? _selectedId;
            private int _hoverIdx = -1;
            private bool _hoverQuickRead;
            private string _activeTip = "";

            public event Action<int?>? SelectionChanged;
            public event Action<int>? CardClicked;
            public event Action<int>? QuickReadClicked;
            public event Action<int>? CardDoubleClicked;
            public event Action<int, Point>? CardRightClicked;
            public event Action? DeleteRequested;

            public BookGridCanvas(ToolTip tip)
            {
                _tip = tip;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                         ControlStyles.Selectable, true);
                BackColor = Theme.Canvas;
                AutoScroll = true;
                TabStop = true;
            }

            public int? SelectedBookId
            {
                get => _selectedId;
                set { _selectedId = value; Invalidate(); }
            }

            public void SetBooks(List<Ebook> books, int? selectedId)
            {
                _books = books;
                _selectedId = selectedId;
                _hoverIdx = -1;
                _hoverQuickRead = false;
                RecalculateScroll();
                Invalidate();
            }

            protected override void OnResize(EventArgs e)
            {
                base.OnResize(e);
                RecalculateScroll();
            }

            private (int Cols, int CardW, int CardH, int Gap) ComputeMetrics()
            {
                int availW = Math.Max(220, ClientSize.Width - 2);
                int gap = Theme.S(this, 16);
                int cols = availW >= Theme.S(this, 960) ? 4
                         : availW >= Theme.S(this, 680) ? 3
                         : availW >= Theme.S(this, 430) ? 2 : 1;
                int cardW = Math.Max(Theme.S(this, 180), (availW - gap * (cols - 1)) / cols);
                int cardH = Theme.S(this, 244);
                return (cols, cardW, cardH, gap);
            }

            private void RecalculateScroll()
            {
                if (_books.Count == 0)
                {
                    AutoScrollMinSize = Size.Empty;
                    return;
                }
                var (cols, _, cardH, gap) = ComputeMetrics();
                int rows = (_books.Count + cols - 1) / cols;
                int totalH = rows * cardH + Math.Max(0, rows - 1) * gap + Theme.S(this, 8);
                AutoScrollMinSize = new Size(0, totalH);
            }

            private Rectangle GetCardBounds(int index)
            {
                var (cols, cardW, cardH, gap) = ComputeMetrics();
                int col = index % cols;
                int row = index / cols;
                int x = col * (cardW + gap) + AutoScrollPosition.X;
                int y = row * (cardH + gap) + AutoScrollPosition.Y;
                return new Rectangle(x, y, cardW, cardH);
            }

            private Rectangle GetQuickReadRect(Rectangle card)
            {
                int sz = Theme.S(this, 28);
                int pad = Theme.S(this, 14);
                return new Rectangle(card.Right - pad - sz, card.Bottom - pad - sz, sz, sz);
            }

            private int HitTestIndex(Point pt, out bool onQuickRead)
            {
                onQuickRead = false;
                for (int i = 0; i < _books.Count; i++)
                {
                    var card = GetCardBounds(i);
                    if (card.Contains(pt))
                    {
                        onQuickRead = GetQuickReadRect(card).Contains(pt);
                        return i;
                    }
                }
                return -1;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Theme.Canvas);

                int pad = Theme.S(this, 14);
                int stageH = Theme.S(this, 130);
                int coverW = Theme.S(this, 80);
                int coverH = Theme.S(this, 110);
                int iconSz = Theme.S(this, 18);

                for (int i = 0; i < _books.Count; i++)
                {
                    var card = GetCardBounds(i);
                    if (!card.IntersectsWith(e.ClipRectangle)) continue;

                    var b = _books[i];
                    bool selected = _selectedId.HasValue && _selectedId.Value == b.Id;
                    bool hovered = _hoverIdx == i;

                    var cardBorderRect = new Rectangle(card.X, card.Y, card.Width - 1, card.Height - 1);
                    using (var cardPath = Theme.RoundRect(cardBorderRect, Theme.S(this, 16)))
                    {
                        using (var fill = new SolidBrush(Theme.Surface))
                            g.FillPath(fill, cardPath);

                        Color bdColor = selected ? Theme.Primary : (hovered ? Theme.BorderStrong : Theme.Border);
                        using var pen = new Pen(bdColor, selected ? 1.75f : 1f);
                        g.DrawPath(pen, cardPath);
                    }

                    // Area panggung pastel + sampul buku
                    var (_, stageColor, _) = BookCoverRenderer.GetPalette(b.Judul, b.Penulis);
                    var stageRect = new Rectangle(card.X + pad, card.Y + pad, card.Width - pad * 2, stageH);
                    using (var stagePath = Theme.RoundRect(stageRect, Theme.S(this, 12)))
                    using (var stageBrush = new SolidBrush(stageColor))
                    {
                        g.FillPath(stageBrush, stagePath);
                    }

                    var coverRect = new Rectangle(
                        stageRect.X + (stageRect.Width - coverW) / 2,
                        stageRect.Y + (stageRect.Height - coverH) / 2,
                        coverW, coverH);
                    BookCoverRenderer.DrawCover(g, coverRect, b.Judul, b.Penulis);

                    // Judul & Penulis
                    int textW = card.Width - pad * 2;
                    int titleY = stageRect.Bottom + Theme.S(this, 10);
                    const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                               TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

                    TextRenderer.DrawText(g, b.Judul, Theme.CardHeading,
                        new Rectangle(card.X + pad, titleY, textW, Theme.S(this, 21)), Theme.Ink, tf);
                    TextRenderer.DrawText(g, b.Penulis, Theme.Small,
                        new Rectangle(card.X + pad, titleY + Theme.S(this, 21), textW, Theme.S(this, 18)), Theme.Muted, tf);

                    // Lencana status & ikon baca cepat
                    var qrRect = GetQuickReadRect(card);
                    Size pillSz = Theme.MeasureStatusBadge(this, b.StatusBaca);
                    int maxPillW = Math.Max(40, qrRect.X - (card.X + pad) - Theme.S(this, 8));
                    var pillRect = new Rectangle(card.X + pad,
                        qrRect.Y + (qrRect.Height - pillSz.Height) / 2,
                        Math.Min(pillSz.Width, maxPillW), pillSz.Height);
                    Theme.DrawStatusBadge(g, this, b.StatusBaca, pillRect);

                    bool qrHover = hovered && _hoverQuickRead;
                    if (qrHover)
                    {
                        using var qrp = Theme.RoundRect(qrRect, Theme.S(this, 8));
                        using var qrb = new SolidBrush(Theme.PrimarySoft);
                        g.FillPath(qrb, qrp);
                    }
                    var ir = new Rectangle(qrRect.X + (qrRect.Width - iconSz) / 2,
                        qrRect.Y + (qrRect.Height - iconSz) / 2, iconSz, iconSz);
                    UiIcons.Draw(g, IconKind.OpenBook, ir, Theme.Primary, 1.7f);
                }
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (Disposing || IsDisposed || Parent == null) return;
                int idx = HitTestIndex(e.Location, out bool qr);
                if (idx != _hoverIdx || qr != _hoverQuickRead)
                {
                    _hoverIdx = idx;
                    _hoverQuickRead = qr;
                    Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
                    Invalidate();

                    string nextTip = "";
                    if (idx >= 0 && idx < _books.Count)
                    {
                        var b = _books[idx];
                        nextTip = qr ? $"Baca PDF: {b.Judul}" : $"{b.Judul}\n{b.Penulis} · {b.StatusBaca}";
                    }
                    if (!string.Equals(nextTip, _activeTip, StringComparison.Ordinal))
                    {
                        _activeTip = nextTip;
                        _tip.SetToolTip(this, string.IsNullOrEmpty(nextTip) ? null : nextTip);
                    }
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                if (_hoverIdx != -1)
                {
                    _hoverIdx = -1;
                    _hoverQuickRead = false;
                    _activeTip = "";
                    Cursor = Cursors.Default;
                    Invalidate();
                }
            }

            protected override void OnMouseClick(MouseEventArgs e)
            {
                base.OnMouseClick(e);
                Focus();
                int idx = HitTestIndex(e.Location, out bool qr);
                if (idx < 0 || idx >= _books.Count) return;

                int id = _books[idx].Id;
                _selectedId = id;
                SelectionChanged?.Invoke(id);
                Invalidate();

                if (e.Button == MouseButtons.Right)
                {
                    CardRightClicked?.Invoke(id, e.Location);
                }
                else if (e.Button == MouseButtons.Left)
                {
                    if (qr) QuickReadClicked?.Invoke(id);
                    else CardClicked?.Invoke(id);
                }
            }

            protected override void OnMouseDoubleClick(MouseEventArgs e)
            {
                base.OnMouseDoubleClick(e);
                if (e.Button != MouseButtons.Left) return;
                int idx = HitTestIndex(e.Location, out _);
                if (idx >= 0 && idx < _books.Count)
                    CardDoubleClicked?.Invoke(_books[idx].Id);
            }

            protected override bool IsInputKey(Keys keyData) =>
                keyData is Keys.Left or Keys.Right or Keys.Up or Keys.Down or Keys.Enter or Keys.Delete
                || base.IsInputKey(keyData);

            protected override void OnKeyDown(KeyEventArgs e)
            {
                base.OnKeyDown(e);
                if (_books.Count == 0) return;

                int cur = _selectedId.HasValue ? _books.FindIndex(b => b.Id == _selectedId.Value) : -1;
                var (cols, _, _, _) = ComputeMetrics();

                if (e.KeyCode == Keys.Delete && _selectedId.HasValue)
                {
                    DeleteRequested?.Invoke();
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Enter && _selectedId.HasValue)
                {
                    CardClicked?.Invoke(_selectedId.Value);
                    e.Handled = true;
                }
                else if (e.KeyCode is Keys.Right or Keys.Left or Keys.Down or Keys.Up)
                {
                    int delta = e.KeyCode switch
                    {
                        Keys.Right => 1,
                        Keys.Left => -1,
                        Keys.Down => cols,
                        Keys.Up => -cols,
                        _ => 0
                    };
                    int next = cur < 0 ? 0 : Math.Clamp(cur + delta, 0, _books.Count - 1);
                    _selectedId = _books[next].Id;
                    SelectionChanged?.Invoke(_selectedId);
                    ScrollControlIntoViewRect(GetCardBounds(next));
                    Invalidate();
                    e.Handled = true;
                }
            }

            private void ScrollControlIntoViewRect(Rectangle cardInClient)
            {
                int scrollY = -AutoScrollPosition.Y;
                if (cardInClient.Top < 0)
                    AutoScrollPosition = new Point(0, Math.Max(0, scrollY + cardInClient.Top - 8));
                else if (cardInClient.Bottom > ClientSize.Height)
                    AutoScrollPosition = new Point(0, scrollY + (cardInClient.Bottom - ClientSize.Height) + 8);
            }
        }
    }
}
