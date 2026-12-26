// ============================================================================
// FILE        : UC_Catatan.cs
// PERAN       : Ruang Kerja Utama Menulis & Menautkan Catatan V3
//               (Secarik-Preview-V3.html, UI_DESIGN.md, PRD.md, ZETTELKASTEN.md):
//               - Panel daftar (~25%): pencarian judul/isi/#tag, filter kategori,
//                 filter jenis (Semua, Ide, Referensi, Cepat/Kotak Masuk, Favorit,
//                 Tanpa Buku), urutan Terbaru/Terlama, kartu berindikator jenis & ★.
//               - Kanvas menulis (~75%): bilah aksi (Sumber multi-buku + halaman,
//                 Kaitkan [[, Pratinjau, Fokus, Favorit, Panel Graf Lokal, ⋯, Simpan),
//                 judul Georgia besar, bar #tag, toolbar format (H2, B, I, U, S,
//                 Daftar, Nomor, Kutipan), draf otomatis yang dapat dipulihkan,
//                 dan panel bawah ber-tab Korelasi terdeteksi | Backlinks + Lipat.
//               - Pemilih tautan berbasis ID (menangani judul kembar & pembatalan Esc)
//                 serta konfirmasi keluar 3 arah (Simpan / Buang / Batal).
// ============================================================================

using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace AppPerpustakaan
{
    public partial class UC_Catatan : UserControl, INavigationGuard, INoteWorkspaceShortcuts
    {
        private const string SemuaKategori = "Semua kategori";
        private const string TanpaKategori = "Tanpa Kategori";

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, ref Point lParam);
        private const int EM_GETSCROLLPOS = 0x04DD;
        private const int EM_SETSCROLLPOS = 0x04DE;

        // Koleksi data aktif
        private List<Note> _semuaCatatan = new();
        private List<Note> _catatanTampil = new();
        private List<BookItem> _semuaBuku = new();

        // State catatan yang sedang dibuka di editor
        private int? _activeNoteId;
        private bool _isNewDraft;
        private string _activeJenis = NoteTypes.Ide;
        private bool _activeFavorite;
        private bool _hadLostReferenceSource;
        private List<NoteSource> _activeSources = new();
        private List<string> _activeTags = new();
        private List<NoteMention> _activeMentions = new();
        private SecarikDocFormat _docFormat = new();

        // Baseline versi tersimpan untuk deteksi perubahan belum disimpan (dirty check)
        private string _baseJenis = NoteTypes.Ide;
        private string _baseJudul = "";
        private string _baseIsi = "";
        private string _baseFormatJson = "";
        private string _baseSourcesSig = "";
        private string _baseTagsSig = "";
        private bool _baseFav;
        private bool _draftRestoredFromCrash;
        private bool _lastSaveFailed;

        // Mode tampilan editor
        private bool _previewMode;
        private bool _focusMode;
        private bool _showIncomingTab;
        private bool _relasiFolded;
        private int _savedEditSelStart;
        private int _savedEditSelLen;
        private Point _savedEditScroll;

        // Filter daftar kiri
        private string _jenisFilter = "Semua";
        private string? _tagFilter;
        private int? _ebookIdFilter;
        private bool _oldestFirst;

        // State siklus hidup & guard
        private bool _subscribed;
        private bool _disposing;
        private bool _isiKategori;
        private bool _sinkronList;
        private bool _memuatEditor;
        private bool _applyingRichStyles;
        private bool _sedangMenyisipkanKaitan;
        private int _hoverListIdx = -1;

        // State pemilih tautan [[ / Ctrl+K / Kaitkan & disambiguasi
        private int _triggerStartIdx;
        private int _triggerReplaceLen;
        private int _priorSelStart;
        private int _priorSelLen;
        private int? _disambiguateOccurrenceOrder;

        // State pratinjau klik tautan & riwayat lompat
        private readonly Stack<int> _riwayatLompat = new();
        private readonly List<(int Start, int Length, NoteMention Mention, Note? Target)> _previewSpans = new();
        private string _activePreviewTip = "";

        // Parameter navigasi awal
        private int? _pendingNoteId;
        private bool _pendingStartNew;
        private int? _pendingPreselectBookId;

        // Kontrol tambahan pada Inspector kanan
        private Panel _pnlLocalGraphCanvas = null!;
        private FlowLayoutPanel _flowInspectorSources = null!;
        private FlowLayoutPanel _flowInspectorUnlinked = null!;
        private readonly List<(Rectangle Bounds, int NoteId, string Label)> _localGraphHits = new();

        private bool TidakAktif => Theme.IsDesignMode || _disposing || Disposing || IsDisposed;

        // ==================== 1. KONSTRUKTOR & INISIALISASI ====================

        public UC_Catatan() : this(null, false)
        {
        }

        public UC_Catatan(
            int? initialNoteId,
            bool startNew = false,
            string? initialJenisFilter = null,
            string? initialTagFilter = null,
            int? initialEbookFilter = null,
            int? preselectSourceBookId = null)
        {
            _pendingNoteId = initialNoteId;
            _pendingStartNew = startNew;
            _pendingPreselectBookId = preselectSourceBookId;
            if (!string.IsNullOrWhiteSpace(initialJenisFilter)) _jenisFilter = initialJenisFilter!;
            if (!string.IsNullOrWhiteSpace(initialTagFilter)) _tagFilter = initialTagFilter;
            if (initialEbookFilter.HasValue) _ebookIdFilter = initialEbookFilter;

            InitializeComponent();
            if (Theme.IsDesignMode) return;

            lstCatatan.ItemHeight = Theme.S(this, 96);
            lstKaitan.ItemHeight = Theme.S(this, 50);

            PasangTooltipAksi();
            BangunFilterPillsKiri();
            BangunToolbarFormat();
            BangunPanelInspectorKanan();
            SiapkanDaftarCatatanKiri();
            SiapkanEditorInteraktif();
            SiapkanPopupPemilihKaitan();

            tmrAutoDraft.Tick += (s, e) =>
            {
                tmrAutoDraft.Stop();
                SimpanDrafOtomatis();
            };

            AppEvents.DataChanged += OnDataChanged;
            _subscribed = true;

            Resize += (s, e) =>
            {
                if (!TidakAktif)
                {
                    SesuaikanProporsiPanel();
                    if (pnlPopupKaitan.Visible) PosisikanPopupKaitan();
                }
            };

            VisibleChanged += (s, e) =>
            {
                if (!Visible && !_disposing)
                {
                    TutupPopupKaitan(restoreTriggerText: false);
                    if (_focusMode) SetFocusMode(false);
                }
            };

            SesuaikanProporsiPanel();
            MuatUlang(periksaPemulihanDrafAwal: true);
        }

        private void UnsubscribeEvents()
        {
            _disposing = true;
            tmrAutoDraft?.Stop();
            if (_subscribed)
            {
                AppEvents.DataChanged -= OnDataChanged;
                _subscribed = false;
            }
        }

        private void OnDataChanged()
        {
            if (TidakAktif || !IsHandleCreated) return;
            if (Visible && Parent != null && !HasUnsavedChanges())
                MuatUlang(periksaPemulihanDrafAwal: false);
        }

        private void PasangTooltipAksi()
        {
            tipCatatan.SetToolTip(btnCatatanBaru, "Buat catatan baru (Ide permanen, Referensi, atau Cepat)");
            tipCatatan.SetToolTip(btnSumber, "Kelola buku sumber, nomor halaman PDF, & kutipan");
            tipCatatan.SetToolTip(btnKaitkan, "Kaitkan ke catatan lain (Ctrl+K atau ketik [[)");
            tipCatatan.SetToolTip(btnPratinjau, "Pratinjau baca-saja & buka tautan");
            tipCatatan.SetToolTip(btnFokus, "Mode Fokus — sembunyikan panel samping (Esc untuk keluar)");
            tipCatatan.SetToolTip(btnFavorit, "Tandai atau lepas tanda Favorit");
            tipCatatan.SetToolTip(btnToggleInspector, "Tampilkan Graf Lokal, Sumber, & Penyebutan Tanpa Tautan");
            tipCatatan.SetToolTip(btnLainnya, "Opsi catatan lainnya (Buat ide terkait, Ubah jenis, Proyek, Ekspor Markdown, Hapus)");
            tipCatatan.SetToolTip(btnSimpanCatatan, "Simpan permanen ke basis data (Ctrl+S)");
            tipCatatan.SetToolTip(btnLipatRelasi, "Lipat atau buka daftar korelasi & backlinks");
        }

        // ==================== 2. TATA LETAK RESPONSIF & MODE FOKUS (UI-02, B8) ====================

        private void SesuaikanProporsiPanel()
        {
            if (pnlLeftList == null || pnlWritingViewport == null || pnlWritingColumn == null) return;

            int padX = _focusMode ? Theme.S(this, 20) : Theme.S(this, 32);
            int padY = _focusMode ? Theme.S(this, 14) : Theme.S(this, 18);
            Padding = new Padding(padX, padY, padX, padY);

            int totalW = Math.Max(400, ClientSize.Width - Padding.Horizontal);

            if (!_focusMode)
            {
                // Sekitar 25% ruang untuk daftar catatan pada desktop (299 px pada 1280 px)
                int targetListW = Math.Clamp((int)Math.Round(totalW * 0.255), Theme.S(this, 246), Theme.S(this, 340));
                pnlLeftList.Width = targetListW + Theme.S(this, 18);

                if (pnlInspector.Visible)
                {
                    int targetInspW = totalW < Theme.S(this, 1080) ? Theme.S(this, 236) : Theme.S(this, 272);
                    pnlInspector.Width = targetInspW;
                    pnlInspector.Margin = new Padding(Theme.S(this, 16), 0, 0, 0);
                }
            }

            // Lebar bilah aksi responsif: ringkas label sekunder bila kartu editor menyempit
            int editorW = Math.Max(300, pnlEditorCard.ClientSize.Width - pnlEditorCard.Padding.Horizontal);
            bool narrowActions = editorW < Theme.S(this, 680);
            btnFokus.Text = narrowActions ? "" : (_focusMode ? "Keluar fokus" : "Fokus");
            btnFokus.Width = Theme.S(this, narrowActions ? 38 : (_focusMode ? 124 : 90));
            btnKaitkan.Text = narrowActions ? "[[" : "Kaitkan [[";
            btnKaitkan.Width = Theme.S(this, narrowActions ? 64 : 138);
            int maxSumberW = Math.Max(Theme.S(this, 120), editorW - flowEditorActions.Width - Theme.S(this, 16));
            btnSumber.Width = Math.Min(Theme.S(this, 240), maxSumberW);

            // Pusatkan kolom teks (maks ~880 px sesuai UI_DESIGN.md §3)
            int vpW = Math.Max(200, pnlWritingViewport.ClientSize.Width);
            int vpH = Math.Max(160, pnlWritingViewport.ClientSize.Height);
            int maxColW = Theme.S(this, _focusMode ? 860 : 840);
            int colPadX = Theme.S(this, vpW < 560 ? 10 : 26);
            int colW = Math.Min(maxColW, Math.Max(180, vpW - colPadX * 2));
            int colX = Math.Max(0, (vpW - colW) / 2);
            pnlWritingColumn.SetBounds(colX, Theme.S(this, 6), colW, Math.Max(140, vpH - Theme.S(this, 10)));

            if (pnlDaftarKosong.Visible)
            {
                btnResetFilter.Location = new Point(
                    Math.Max(4, (pnlDaftarKosong.Width - btnResetFilter.Width) / 2),
                    lblDaftarKosong.Bottom + Theme.S(this, 10));
            }
        }

        private void SetFocusMode(bool active)
        {
            if (_focusMode == active) return;

            // Simpan seleksi & posisi gulir tanpa memuat ulang teks sehingga riwayat Undo tetap utuh!
            int selStart = rtbIsi.SelectionStart;
            int selLen = rtbIsi.SelectionLength;
            Point scroll = GetRichScrollPos();

            _focusMode = active;
            if (active && pnlInspector.Visible)
            {
                pnlInspector.Visible = false;
                btnToggleInspector.Active = false;
            }

            pnlLeftList.Visible = !active;
            (FindForm() as Form1)?.SetChromeExpanded(active);
            btnFokus.Variant = active ? ButtonVariant.Primary : ButtonVariant.Secondary;
            SesuaikanProporsiPanel();

            rtbIsi.SelectionStart = Math.Clamp(selStart, 0, rtbIsi.TextLength);
            rtbIsi.SelectionLength = Math.Clamp(selLen, 0, Math.Max(0, rtbIsi.TextLength - rtbIsi.SelectionStart));
            SetRichScrollPos(scroll);
            rtbIsi.Focus();
        }

        public void FokusPencarianCatatan()
        {
            if (_focusMode) SetFocusMode(false);
            txtCariCatatan.FocusInput();
            txtCariCatatan.Inner.SelectAll();
        }

        // ==================== 3. PINTASAN GLOBAL & PROTEKSI 3 ARAH (INavigationGuard) ====================

        public bool HandleSaveShortcut()
        {
            if (pnlPopupKaitan.Visible) return false;
            return SimpanCatatanAktif();
        }

        public bool HandleLinkShortcut()
        {
            if (_previewMode) SetModePratinjau(false);
            BukaPopupKaitanDariTombol();
            return true;
        }

        public bool HandleEscapeLayer()
        {
            if (pnlPopupKaitan.Visible)
            {
                TutupPopupKaitan(restoreTriggerText: true);
                return true;
            }
            if (pnlInspector.Visible)
            {
                pnlInspector.Visible = false;
                btnToggleInspector.Active = false;
                SesuaikanProporsiPanel();
                return true;
            }
            if (_focusMode)
            {
                SetFocusMode(false);
                return true;
            }
            return false;
        }

        /// <summary>Mendeteksi apakah terdapat perubahan judul, isi, format, jenis, tag, sumber, atau draf pulihan yang belum disimpan permanen.</summary>
        public bool HasUnsavedChanges()
        {
            if (_memuatEditor) return false;
            if (_draftRestoredFromCrash || _lastSaveFailed) return true;

            string curJudul = txtJudulCatatan.Text.Trim();
            string curIsi = AmbilTeksEditorKanoni().Trim();
            string curFmt = _docFormat.ToJson();
            string curSrcSig = BuildSourcesSignature(_activeSources);
            string curTagSig = BuildTagsSignature(_activeTags);

            if (_isNewDraft || !_activeNoteId.HasValue)
            {
                return curJudul.Length > 0 || curIsi.Length > 0 || _activeTags.Count > 0 ||
                       (_activeSources.Count > 0 && _pendingPreselectBookId == null);
            }

            return !string.Equals(_activeJenis, _baseJenis, StringComparison.OrdinalIgnoreCase) ||
                   !string.Equals(curJudul, _baseJudul, StringComparison.Ordinal) ||
                   !string.Equals(curIsi, _baseIsi, StringComparison.Ordinal) ||
                   !string.Equals(curFmt, _baseFormatJson, StringComparison.Ordinal) ||
                   !string.Equals(curSrcSig, _baseSourcesSig, StringComparison.Ordinal) ||
                   !string.Equals(curTagSig, _baseTagsSig, StringComparison.Ordinal) ||
                   _activeFavorite != _baseFav;
        }

        /// <summary>
        /// Menawarkan 3 pilihan saat meninggalkan catatan yang belum disimpan (UI_DESIGN.md §3):
        /// Yes = Simpan (bila gagal simpan, tetap bertahan di halaman aktif!), No = Buang perubahan, Cancel = Batal.
        /// </summary>
        public bool ConfirmCanLeave()
        {
            if (!HasUnsavedChanges()) return true;

            var jawab = MessageBox.Show(FindForm(),
                "Catatan ini memiliki perubahan yang belum disimpan permanen.\n\n" +
                "• Pilih Yes untuk Menyimpan sekarang\n" +
                "• Pilih No untuk Membuang perubahan\n" +
                "• Pilih Cancel untuk tetap di catatan ini",
                "Perubahan Belum Tersimpan",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);

            if (jawab == DialogResult.Cancel) return false;
            if (jawab == DialogResult.Yes)
                return SimpanCatatanAktif(); // Jika gagal validasi/DB, mengembalikan false & teks tetap utuh!

            // Pilih Buang -> bersihkan draf sementara dari tabel NoteDrafts
            HapusDrafAktif();
            _draftRestoredFromCrash = false;
            _lastSaveFailed = false;
            return true;
        }

        private string CurrentDraftKey => (_isNewDraft || !_activeNoteId.HasValue) ? "new" : $"note_{_activeNoteId.Value}";

        private void HapusDrafAktif()
        {
            try { DatabaseHelper.DeleteDraft(CurrentDraftKey); } catch { }
        }

        private static string BuildSourcesSignature(IEnumerable<NoteSource> list) =>
            string.Join("|", list.Select(s => $"{s.EbookId ?? 0}:{s.JudulBukuTampil}:{s.Halaman ?? 0}:{s.Kutipan.Trim()}"));

        private static string BuildTagsSignature(IEnumerable<string> tags) =>
            string.Join("|", tags.Select(DatabaseHelper.NormalizeTag).OrderBy(x => x));

        private void CatatBaselineTersimpan()
        {
            _baseJenis = _activeJenis;
            _baseJudul = txtJudulCatatan.Text.Trim();
            _baseIsi = AmbilTeksEditorKanoni().Trim();
            _baseFormatJson = _docFormat.ToJson();
            _baseSourcesSig = BuildSourcesSignature(_activeSources);
            _baseTagsSig = BuildTagsSignature(_activeTags);
            _baseFav = _activeFavorite;
            _draftRestoredFromCrash = false;
            _lastSaveFailed = false;
            SetStatusFooter("Tersimpan", Theme.PrimaryHover, showRetry: false);
        }

        // ==================== 4. PANEL DAFTAR KIRI & FILTER TERPADU (B5 · CR-005, CR-015, UI-05) ====================

        private readonly Dictionary<string, RoundedButton> _filterButtons = new(StringComparer.OrdinalIgnoreCase);

        private void BangunFilterPillsKiri()
        {
            flowJenisFilter.Controls.Clear();
            _filterButtons.Clear();

            var items = new (string Key, string Label)[]
            {
                ("Semua", "Semua"),
                (NoteTypes.Ide, "Ide"),
                (NoteTypes.Referensi, "Referensi"),
                (NoteTypes.Cepat, "Kotak Masuk"),
                ("Favorit", "★ Favorit"),
                ("Tanpa Buku", "Tanpa Buku")
            };

            foreach (var (key, label) in items)
            {
                int w = TextRenderer.MeasureText(label, Theme.SmallBold).Width + Theme.S(this, 18);
                var btn = new RoundedButton
                {
                    Text = label,
                    Font = Theme.SmallBold,
                    Size = new Size(w, Theme.S(this, 27)),
                    Radius = 7,
                    Margin = new Padding(0, 0, Theme.S(this, 4), Theme.S(this, 4)),
                    AccessibleName = $"Filter {label}"
                };
                string capturedKey = key;
                btn.Click += (s, e) =>
                {
                    _jenisFilter = capturedKey;
                    PerbaruiGayaFilterPills();
                    SaringDaftarCatatanKiri(_activeNoteId);
                };
                _filterButtons[key] = btn;
                flowJenisFilter.Controls.Add(btn);
            }
            PerbaruiGayaFilterPills();
        }

        private void PerbaruiGayaFilterPills()
        {
            foreach (var kv in _filterButtons)
            {
                bool active = string.Equals(kv.Key, _jenisFilter, StringComparison.OrdinalIgnoreCase);
                kv.Value.Variant = active ? ButtonVariant.Primary : ButtonVariant.Ghost;
            }
        }

        private void SiapkanDaftarCatatanKiri()
        {
            btnCatatanBaru.Click += (s, e) => BukaDialogCatatanBaru();
            txtCariCatatan.Inner.TextChanged += (s, e) => SaringDaftarCatatanKiri(_activeNoteId);
            cmbKategori.Inner.SelectedIndexChanged += (s, e) =>
            {
                if (_isiKategori) return;
                SaringDaftarCatatanKiri(_activeNoteId);
            };
            btnUrutan.Click += (s, e) =>
            {
                _oldestFirst = !_oldestFirst;
                btnUrutan.Text = _oldestFirst ? "Terlama" : "Terbaru";
                SaringDaftarCatatanKiri(_activeNoteId);
            };
            btnResetFilter.Click += (s, e) => ResetSemuaFilterDaftar();

            lstCatatan.DrawItem += LstCatatan_DrawItem;
            lstCatatan.MouseMove += (s, e) =>
            {
                if (TidakAktif) return;
                int idx = lstCatatan.IndexFromPoint(e.Location);
                if (idx >= lstCatatan.Items.Count) idx = -1;
                if (idx != _hoverListIdx)
                {
                    _hoverListIdx = idx;
                    lstCatatan.Invalidate();
                }
            };
            lstCatatan.MouseLeave += (s, e) =>
            {
                if (_hoverListIdx != -1) { _hoverListIdx = -1; lstCatatan.Invalidate(); }
            };
            lstCatatan.SelectedIndexChanged += (s, e) =>
            {
                if (_sinkronList) return;
                if (lstCatatan.SelectedItem is not Note dipilih) return;
                if (!_isNewDraft && _activeNoteId == dipilih.Id) return;

                if (!ConfirmCanLeave())
                {
                    PilihItemListTanpaEvent(_activeNoteId);
                    return;
                }

                _riwayatLompat.Clear();
                MuatCatatanKeEditor(dipilih, pertahankanModePratinjau: _previewMode);
            };

            // Penghapusan via Delete HANYA dari konteks daftar catatan dengan konfirmasi (UI_DESIGN.md §5)
            lstCatatan.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Delete &&
                    lstCatatan.Focused &&
                    !txtJudulCatatan.Focused &&
                    !rtbIsi.Focused &&
                    !txtCariCatatan.Inner.Focused &&
                    !txtCariKaitan.Inner.Focused &&
                    _activeNoteId.HasValue)
                {
                    e.Handled = true;
                    KonfirmasiDanHapusCatatanAktif();
                }
            };
        }

        private void ResetSemuaFilterDaftar()
        {
            _jenisFilter = "Semua";
            _tagFilter = null;
            _ebookIdFilter = null;
            _isiKategori = true;
            txtCariCatatan.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            _isiKategori = false;
            PerbaruiGayaFilterPills();
            SaringDaftarCatatanKiri(_activeNoteId);
        }

        private void LstCatatan_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstCatatan.Items.Count) return;
            if (lstCatatan.Items[e.Index] is not Note n) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var clear = new SolidBrush(Theme.Canvas))
                g.FillRectangle(clear, e.Bounds);

            bool selected = !_isNewDraft && _activeNoteId.HasValue && _activeNoteId.Value == n.Id;
            bool hover = e.Index == _hoverListIdx;

            var card = new Rectangle(e.Bounds.X + 1, e.Bounds.Y + Theme.S(this, 3),
                e.Bounds.Width - 3, e.Bounds.Height - Theme.S(this, 6));

            Color fill = selected ? Theme.SelectedSoft : (hover ? Theme.Surface : Color.FromArgb(249, 248, 243));
            using (var path = Theme.RoundRect(card, Theme.S(this, 12)))
            {
                using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                using (var p = new Pen(selected ? Color.FromArgb(196, 214, 196) : Theme.Border))
                    g.DrawPath(p, path);
            }

            // Garis aksen kiri untuk item terpilih (sesuai Secarik-Preview-V3.html .note-item.selected:before)
            if (selected)
            {
                using var accentBrush = new SolidBrush(Theme.Primary);
                var barRect = new Rectangle(card.X + 1, card.Y + Theme.S(this, 14), Theme.S(this, 3), card.Height - Theme.S(this, 28));
                g.FillRectangle(accentBrush, barRect);
            }

            int padX = card.X + Theme.S(this, 12);
            int rightX = card.Right - Theme.S(this, 12);
            int innerW = Math.Max(40, rightX - padX);

            // Baris 1: Titik warna jenis + label jenis + tanggal
            int dotSz = Theme.S(this, 7);
            int y1 = card.Y + Theme.S(this, 9);
            using (var dotB = new SolidBrush(Theme.NoteTypeColor(n.Jenis)))
                g.FillEllipse(dotB, padX, y1 + Theme.S(this, 4), dotSz, dotSz);

            string tgl = Theme.FormatTanggal(n.TanggalDiubah);
            Size tglSz = TextRenderer.MeasureText(tgl, Theme.Small);
            TextRenderer.DrawText(g, tgl, Theme.Small,
                new Rectangle(rightX - tglSz.Width, y1, tglSz.Width + 2, Theme.S(this, 16)),
                Theme.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            TextRenderer.DrawText(g, NoteTypes.LabelTampil(n.Jenis), Theme.Small,
                new Rectangle(padX + dotSz + Theme.S(this, 6), y1, Math.Max(30, innerW - tglSz.Width - dotSz - 12), Theme.S(this, 16)),
                Theme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            // Baris 2: Judul tebal
            const TextFormatFlags tfSingle = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                             TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
                                             TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(g, n.JudulTampil, Theme.BodyMedium,
                new Rectangle(padX, card.Y + Theme.S(this, 27), innerW, Theme.S(this, 21)),
                selected ? Theme.Primary : Theme.Ink, tfSingle);

            // Baris 3: Cuplikan singkat
            string snippet = NoteLinkHelper.DisplayPlainText(n.IsiCatatan).Replace("\r\n", " ").Replace('\n', ' ').Trim();
            if (snippet.Length == 0) snippet = "(Catatan kosong)";
            TextRenderer.DrawText(g, snippet, Theme.Small,
                new Rectangle(padX, card.Y + Theme.S(this, 48), innerW, Theme.S(this, 18)),
                Theme.Muted, tfSingle);

            // Baris 4: Ikon tautan keluar unik + #tag / sumber + bintang Favorit
            int y4 = card.Bottom - Theme.S(this, 22);
            int lkIconSz = Theme.S(this, 13);
            UiIcons.Draw(g, IconKind.Link, new Rectangle(padX, y4 + 2, lkIconSz, lkIconSz), Theme.Muted, 1.6f);

            string footMeta = $"{n.OutgoingLinkCount}";
            if (n.Tags.Count > 0) footMeta += $"   ·   #{n.Tags[0]}";
            else if (!string.IsNullOrWhiteSpace(n.JudulBuku)) footMeta += $"   ·   {n.SumberRingkas}";

            int starReserve = n.IsFavorite ? Theme.S(this, 20) : 0;
            TextRenderer.DrawText(g, footMeta, Theme.Small,
                new Rectangle(padX + lkIconSz + Theme.S(this, 4), y4, Math.Max(20, innerW - lkIconSz - starReserve - 6), Theme.S(this, 17)),
                Theme.Muted, tfSingle);

            if (n.IsFavorite)
            {
                int stSz = Theme.S(this, 14);
                UiIcons.Draw(g, IconKind.StarFilled, new Rectangle(rightX - stSz, y4 + 1, stSz, stSz), Theme.StarGold, 1.5f);
            }
        }

        // ==================== 5. PEMUATAN DATA & PEMULIHAN DRAF OTOMATIS (CR-017) ====================

        public void MuatUlang() => MuatUlang(periksaPemulihanDrafAwal: false);

        private void MuatUlang(bool periksaPemulihanDrafAwal)
        {
            if (TidakAktif) return;

            int? targetNoteId = _pendingNoteId ?? _activeNoteId;
            bool startNew = _pendingStartNew;
            int? preselectBookId = _pendingPreselectBookId;

            _pendingNoteId = null;
            _pendingStartNew = false;
            _pendingPreselectBookId = null;

            _semuaBuku = DatabaseHelper.GetBookItems();
            _semuaCatatan = DatabaseHelper.GetNotes();

            lblListHeading.Text = $"Catatan ({_semuaCatatan.Count})";

            string prevKat = cmbKategori.Inner.Text;
            IsiDropdownKategori(prevKat);
            PerbaruiGayaFilterPills();
            SaringDaftarCatatanKiri(targetNoteId);

            // Periksa draf yang belum tersimpan akibat penutupan mendadak saat pertama membuka halaman
            if (periksaPemulihanDrafAwal && !startNew && !targetNoteId.HasValue)
            {
                var drafts = DatabaseHelper.GetAllDrafts();
                if (drafts.Count > 0)
                {
                    var latestDraft = drafts[0];
                    PulihkanDrafKeEditor(latestDraft);
                    return;
                }
            }

            if (startNew)
            {
                if (preselectBookId.HasValue)
                {
                    var bk = DatabaseHelper.GetBook(preselectBookId.Value);
                    var srcList = bk != null
                        ? new List<NoteSource>
                        {
                            new NoteSource
                            {
                                EbookId = bk.Id,
                                JudulBukuSnapshot = bk.Judul,
                                PenulisSnapshot = bk.Penulis,
                                KategoriSnapshot = bk.Kategori,
                                FilePathSnapshot = bk.FilePath,
                                JudulBukuAktif = bk.Judul,
                                PenulisAktif = bk.Penulis,
                                KategoriAktif = bk.Kategori,
                                FilePathAktif = bk.FilePath,
                                Halaman = bk.HalamanTerakhir
                            }
                        }
                        : new List<NoteSource>();
                    MulaiCatatanBaruInternal(bk != null ? NoteTypes.Referensi : NoteTypes.Ide, srcList);
                }
                else
                {
                    MulaiCatatanBaruInternal(NoteTypes.Ide, new List<NoteSource>());
                }
                return;
            }

            Note? pilih = null;
            if (targetNoteId.HasValue)
                pilih = _semuaCatatan.FirstOrDefault(n => n.Id == targetNoteId.Value);
            pilih ??= _catatanTampil.FirstOrDefault() ?? _semuaCatatan.FirstOrDefault();

            if (pilih != null)
            {
                // Jika catatan tujuan memiliki draf suntingan yang tersimpan, pulihkan di atas catatan tersebut
                var existingDraft = periksaPemulihanDrafAwal ? DatabaseHelper.GetDraft($"note_{pilih.Id}") : null;
                if (existingDraft != null)
                    PulihkanDrafKeEditor(existingDraft);
                else
                    MuatCatatanKeEditor(pilih, pertahankanModePratinjau: _previewMode);
            }
            else
            {
                MulaiCatatanBaruInternal(NoteTypes.Ide, new List<NoteSource>());
            }
        }

        private void IsiDropdownKategori(string pilih)
        {
            _isiKategori = true;
            try
            {
                cmbKategori.Items.Clear();
                cmbKategori.Items.Add(SemuaKategori);
                foreach (var c in DatabaseHelper.GetCategories())
                    cmbKategori.Items.Add(c.NamaKategori);
                foreach (var k in _semuaCatatan.Select(n => n.Kategori).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    if (cmbKategori.Inner.FindStringExact(k) < 0)
                        cmbKategori.Items.Add(k);
                }
                cmbKategori.Items.Add(TanpaKategori);

                int idx = string.IsNullOrWhiteSpace(pilih) ? 0 : cmbKategori.Inner.FindStringExact(pilih);
                cmbKategori.SelectedIndex = idx >= 0 ? idx : 0;
            }
            finally
            {
                _isiKategori = false;
            }
        }

        private void SaringDaftarCatatanKiri(int? pertahankanSeleksiId)
        {
            string? kat = cmbKategori.SelectedIndex > 0 ? cmbKategori.Inner.Text : null;
            _catatanTampil = DatabaseHelper.QueryNotes(
                search: txtCariCatatan.Text,
                jenisFilter: _jenisFilter,
                kategoriFilter: kat,
                ebookIdFilter: _ebookIdFilter,
                tagFilter: _tagFilter,
                oldestFirst: _oldestFirst);

            string infoFilter = $"{_catatanTampil.Count} catatan";
            if (!string.IsNullOrWhiteSpace(_tagFilter)) infoFilter += $" · #{_tagFilter}";
            if (_ebookIdFilter.HasValue)
            {
                var bk = DatabaseHelper.GetBook(_ebookIdFilter.Value);
                if (bk != null) infoFilter += $" · {Potong(bk.Judul, 18)}";
            }
            lblJumlahHasil.Text = infoFilter;

            bool adaFilterAktif = !string.IsNullOrWhiteSpace(txtCariCatatan.Text) ||
                                  cmbKategori.SelectedIndex > 0 ||
                                  !string.Equals(_jenisFilter, "Semua", StringComparison.OrdinalIgnoreCase) ||
                                  !string.IsNullOrWhiteSpace(_tagFilter) ||
                                  _ebookIdFilter.HasValue;

            _sinkronList = true;
            try
            {
                lstCatatan.BeginUpdate();
                lstCatatan.Items.Clear();
                foreach (var n in _catatanTampil) lstCatatan.Items.Add(n);
                lstCatatan.EndUpdate();

                bool kosong = _catatanTampil.Count == 0;
                pnlDaftarKosong.Visible = kosong;
                lstCatatan.Visible = !kosong;

                if (kosong)
                {
                    if (_semuaCatatan.Count == 0 && !adaFilterAktif)
                    {
                        lblDaftarKosong.Text = "Belum ada catatan.\r\nPilih Baru untuk mulai menulis.";
                        btnResetFilter.Visible = false;
                    }
                    else
                    {
                        lblDaftarKosong.Text = "Tidak ada catatan yang cocok dengan pencarian atau filter aktif.";
                        btnResetFilter.Visible = adaFilterAktif;
                    }
                    SesuaikanProporsiPanel();
                }
                else if (pertahankanSeleksiId.HasValue)
                {
                    int idx = _catatanTampil.FindIndex(x => x.Id == pertahankanSeleksiId.Value);
                    if (idx >= 0) lstCatatan.SelectedIndex = idx;
                }
            }
            finally
            {
                _sinkronList = false;
            }
        }

        private void PilihItemListTanpaEvent(int? noteId)
        {
            _sinkronList = true;
            try
            {
                if (!noteId.HasValue) { lstCatatan.ClearSelected(); return; }
                int idx = _catatanTampil.FindIndex(x => x.Id == noteId.Value);
                if (idx >= 0) lstCatatan.SelectedIndex = idx;
            }
            finally
            {
                _sinkronList = false;
            }
        }

        // ==================== 6. PEMUATAN CATATAN KE EDITOR, FORMAT TEKS & PRATINJAU ====================

        private void MulaiCatatanBaruInternal(string jenis, List<NoteSource> initialSources)
        {
            _memuatEditor = true;
            try
            {
                _activeNoteId = null;
                _isNewDraft = true;
                _activeJenis = NoteTypes.Normalize(jenis);
                _activeFavorite = false;
                _hadLostReferenceSource = false;
                _activeSources = initialSources.ToList();
                _activeTags = new List<string>();
                _activeMentions = new List<NoteMention>();
                _docFormat = new SecarikDocFormat();

                if (_previewMode) _previewMode = false;

                txtJudulCatatan.Text = "";
                rtbIsi.ReadOnly = false;
                rtbIsi.Clear();
                ResetGayaDefaultRichTextBox();

                lblTanggalMeta.Text = "Catatan baru";
                btnKembaliCatatan.Visible = false;

                SegarkanHeaderDanMetaEditor();
                RenderBarisTag();
                TerapkanVisibilitasModePratinjau();
                PerbaruiPlaceholderEditor();
                PerbaruiJumlahKata();
                CatatBaselineTersimpan();
                SetStatusFooter("Siap menulis", Theme.Muted, showRetry: false);

                PilihItemListTanpaEvent(null);
            }
            finally
            {
                _memuatEditor = false;
            }

            SegarkanPanelRelasiDanInspector();
            if (_activeJenis == NoteTypes.Cepat) rtbIsi.Focus();
            else txtJudulCatatan.Focus();
        }

        private void MuatCatatanKeEditor(Note n, bool pertahankanModePratinjau)
        {
            var fresh = DatabaseHelper.GetNote(n.Id) ?? n;
            _memuatEditor = true;
            try
            {
                _activeNoteId = fresh.Id;
                _isNewDraft = false;
                _activeJenis = NoteTypes.Normalize(fresh.Jenis);
                _activeFavorite = fresh.IsFavorite;
                _activeSources = fresh.Sources.ToList();
                _hadLostReferenceSource = _activeJenis == NoteTypes.Referensi &&
                                          (_activeSources.Count == 0 || _activeSources.All(s => s.IsOutOfCollection));
                _activeTags = fresh.Tags.ToList();
                _activeMentions = fresh.Mentions.ToList();
                _docFormat = fresh.FormatIsi == "secfmt"
                    ? SecarikDocFormat.FromJson(fresh.IsiFormat)
                    : new SecarikDocFormat();

                _previewMode = pertahankanModePratinjau;
                txtJudulCatatan.Text = fresh.JudulCatatan;
                lblTanggalMeta.Text = $"Diperbarui {Theme.FormatTanggal(fresh.TanggalDiubah)}";
                btnKembaliCatatan.Visible = _riwayatLompat.Count > 0;

                SegarkanHeaderDanMetaEditor();
                RenderBarisTag();

                if (_previewMode)
                    RenderIsiKeModePratinjau(fresh.IsiCatatan);
                else
                    MuatTeksBerformatKeRichTextBox(fresh.IsiCatatan, _docFormat);

                TerapkanVisibilitasModePratinjau();
                PerbaruiPlaceholderEditor();
                PerbaruiJumlahKata();
                CatatBaselineTersimpan();
                PilihItemListTanpaEvent(fresh.Id);
            }
            finally
            {
                _memuatEditor = false;
            }

            SegarkanPanelRelasiDanInspector();
        }

        private void PulihkanDrafKeEditor(NoteDraft draft)
        {
            Note? baseNote = draft.NoteId.HasValue ? DatabaseHelper.GetNote(draft.NoteId.Value) : null;

            _memuatEditor = true;
            try
            {
                _activeNoteId = baseNote?.Id;
                _isNewDraft = baseNote == null;
                _activeJenis = NoteTypes.Normalize(draft.Jenis);
                _activeFavorite = draft.IsFavorite;
                _hadLostReferenceSource = baseNote != null && baseNote.Jenis == NoteTypes.Referensi &&
                                          (baseNote.Sources.Count == 0 || baseNote.Sources.All(s => s.IsOutOfCollection));

                _activeSources = DeserializeSafe<List<NoteSource>>(draft.SourcesJson) ?? (baseNote?.Sources.ToList() ?? new List<NoteSource>());
                _activeTags = DeserializeSafe<List<string>>(draft.TagsJson) ?? (baseNote?.Tags.ToList() ?? new List<string>());
                _activeMentions = DeserializeSafe<List<NoteMention>>(draft.MentionsJson) ?? (baseNote?.Mentions.ToList() ?? new List<NoteMention>());
                _docFormat = draft.FormatIsi == "secfmt"
                    ? SecarikDocFormat.FromJson(draft.IsiFormat)
                    : new SecarikDocFormat();

                if (baseNote != null)
                {
                    _baseJenis = NoteTypes.Normalize(baseNote.Jenis);
                    _baseJudul = baseNote.JudulCatatan.Trim();
                    _baseIsi = baseNote.IsiCatatan.Trim();
                    _baseFormatJson = baseNote.FormatIsi == "secfmt" ? baseNote.IsiFormat : "";
                    _baseSourcesSig = BuildSourcesSignature(baseNote.Sources);
                    _baseTagsSig = BuildTagsSignature(baseNote.Tags);
                    _baseFav = baseNote.IsFavorite;
                }
                else
                {
                    _baseJenis = NoteTypes.Ide;
                    _baseJudul = "";
                    _baseIsi = "";
                    _baseFormatJson = "";
                    _baseSourcesSig = "";
                    _baseTagsSig = "";
                    _baseFav = false;
                }

                _previewMode = false;
                txtJudulCatatan.Text = draft.JudulCatatan;
                lblTanggalMeta.Text = $"Draf dipulihkan ({Theme.FormatTanggal(draft.SavedAt)})";
                btnKembaliCatatan.Visible = false;

                SegarkanHeaderDanMetaEditor();
                RenderBarisTag();
                MuatTeksBerformatKeRichTextBox(draft.IsiCatatan, _docFormat);
                TerapkanVisibilitasModePratinjau();
                PerbaruiPlaceholderEditor();
                PerbaruiJumlahKata();

                _draftRestoredFromCrash = true;
                _lastSaveFailed = false;
                SetStatusFooter("Draf dipulihkan · Tekan Simpan (Ctrl+S)", Theme.Accent, showRetry: false);
                PilihItemListTanpaEvent(_activeNoteId);
            }
            finally
            {
                _memuatEditor = false;
            }

            SegarkanPanelRelasiDanInspector();
        }

        private static T? DeserializeSafe<T>(string? json) where T : class
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            try { return JsonConvert.DeserializeObject<T>(json); }
            catch { return null; }
        }

        private void SegarkanHeaderDanMetaEditor()
        {
            // Tombol Sumber kiri atas
            if (_activeSources.Count == 0)
            {
                btnSumber.Text = "Pilih sumber ⌄";
                btnSumber.Variant = ButtonVariant.Ghost;
            }
            else
            {
                var utama = _activeSources.FirstOrDefault(s => !s.IsOutOfCollection) ?? _activeSources[0];
                string nama = Potong(utama.JudulBukuTampil, 22);
                if (utama.IsOutOfCollection) nama += " (Di luar koleksi)";
                if (_activeSources.Count > 1) nama += $" +{_activeSources.Count - 1}";
                btnSumber.Text = nama + " ⌄";
                btnSumber.Variant = utama.IsOutOfCollection ? ButtonVariant.Secondary : ButtonVariant.Ghost;
            }
            string allSourcesTip = _activeSources.Count == 0
                ? "Catatan mandiri tanpa buku sumber — klik untuk menautkan buku"
                : string.Join("\n", _activeSources.Select(s =>
                    $"{s.JudulBukuTampil}{(s.Halaman.HasValue ? $" (Hlm. {s.Halaman.Value})" : "")}{(s.IsOutOfCollection ? " [Di luar koleksi]" : "")}"));
            tipCatatan.SetToolTip(btnSumber, allSourcesTip);

            // Lencana jenis catatan
            btnJenisPill.Text = NoteTypes.LabelTampil(_activeJenis) + " ⌄";
            lblPlaceholderJudul.Text = _activeJenis == NoteTypes.Cepat ? "Judul opsional (Catatan cepat)" : "Judul catatan";

            // Bintang favorit
            btnFavorit.Icon = _activeFavorite ? IconKind.StarFilled : IconKind.Star;
            btnFavorit.Active = _activeFavorite;
        }

        // ==================== 7. TOOLBAR FORMAT TEKS WYSIWYG AMAN (UI-03) ====================

        private void BangunToolbarFormat()
        {
            pnlFormatToolbar.Controls.Clear();

            void AddFmtBtn(string text, string tip, Font? customFont, Action onClick, IconKind icon = IconKind.None)
            {
                var b = new RoundedButton
                {
                    Text = text,
                    Icon = icon,
                    Variant = ButtonVariant.Ghost,
                    Font = customFont ?? Theme.SmallBold,
                    Size = new Size(Theme.S(this, string.IsNullOrEmpty(text) ? 34 : (text.Length > 2 ? 42 : 34)), Theme.S(this, 30)),
                    Radius = 7,
                    Margin = new Padding(0, 0, Theme.S(this, 4), 0),
                    TabStop = false,
                    AccessibleName = tip
                };
                tipCatatan.SetToolTip(b, tip);
                b.Click += (s, e) =>
                {
                    if (_previewMode) return;
                    onClick();
                    rtbIsi.Focus();
                };
                pnlFormatToolbar.Controls.Add(b);
            }

            AddFmtBtn("H₂", "Judul bagian (Heading)", Theme.SmallBold, () => ToggleParagraphKind("h2"));
            AddFmtBtn("B", "Tebal (Ctrl+B)", new Font("Segoe UI", 9.5F, FontStyle.Bold), () => ToggleInlineStyle(FontStyle.Bold));
            AddFmtBtn("I", "Miring (Ctrl+I)", new Font("Georgia", 10F, FontStyle.Italic), () => ToggleInlineStyle(FontStyle.Italic));
            AddFmtBtn("U", "Garis bawah (Ctrl+U)", new Font("Segoe UI", 9.5F, FontStyle.Underline), () => ToggleInlineStyle(FontStyle.Underline));
            AddFmtBtn("S", "Coret", new Font("Segoe UI", 9.5F, FontStyle.Strikeout), () => ToggleInlineStyle(FontStyle.Strikeout));
            AddFmtBtn("", "Daftar butir", null, () => ToggleParagraphKind("ul"), IconKind.List);
            AddFmtBtn("1.", "Daftar bernomor", Theme.SmallBold, () => ToggleParagraphKind("ol"));
            AddFmtBtn("", "Kutipan blok", null, () => ToggleParagraphKind("quote"), IconKind.Quote);
        }

        private void ResetGayaDefaultRichTextBox()
        {
            rtbIsi.SelectionFont = _focusMode ? Theme.EditorBodyFocus : Theme.EditorBody;
            rtbIsi.SelectionColor = Theme.Ink;
            rtbIsi.SelectionBackColor = Theme.Surface;
            rtbIsi.SelectionBullet = false;
            rtbIsi.SelectionIndent = 0;
        }

        private void ToggleInlineStyle(FontStyle flag)
        {
            if (_previewMode) return;
            int start = rtbIsi.SelectionStart;
            int len = rtbIsi.SelectionLength;
            Font curFont = rtbIsi.SelectionFont ?? (_focusMode ? Theme.EditorBodyFocus : Theme.EditorBody);
            FontStyle nextStyle = (curFont.Style & flag) == flag ? (curFont.Style & ~flag) : (curFont.Style | flag);

            _applyingRichStyles = true;
            try
            {
                rtbIsi.SelectionFont = new Font(curFont.FontFamily, curFont.Size, nextStyle);
                rtbIsi.SelectionStart = start;
                rtbIsi.SelectionLength = len;
                TangkapFormatDariRichTextBox();
            }
            finally
            {
                _applyingRichStyles = false;
            }
            TandaiDrafBerubah();
        }

        private static int GetLogicalParagraphIndex(string text, int charIndex)
        {
            int limit = Math.Clamp(charIndex, 0, text.Length);
            int line = 0;
            for (int i = 0; i < limit; i++)
            {
                if (text[i] == '\n') line++;
            }
            return line;
        }

        private static bool TryGetLogicalParagraphRange(string text, int paragraphIndex, out int start, out int length)
        {
            start = 0;
            length = 0;
            if (paragraphIndex < 0) return false;

            int curLine = 0;
            int lineStart = 0;
            for (int i = 0; i <= text.Length; i++)
            {
                if (i == text.Length || text[i] == '\n')
                {
                    if (curLine == paragraphIndex)
                    {
                        start = lineStart;
                        length = i - lineStart;
                        if (length > 0 && text[start + length - 1] == '\r') length--;
                        return true;
                    }
                    curLine++;
                    lineStart = i + 1;
                }
            }
            return false;
        }

        private void ToggleParagraphKind(string kind)
        {
            if (_previewMode) return;
            int selStart = rtbIsi.SelectionStart;
            int selLen = rtbIsi.SelectionLength;
            string currentText = rtbIsi.Text;

            int firstLine = GetLogicalParagraphIndex(currentText, selStart);
            int lastLine = GetLogicalParagraphIndex(currentText, selStart + Math.Max(0, selLen));

            _applyingRichStyles = true;
            try
            {
                for (int ln = firstLine; ln <= lastLine; ln++)
                {
                    var existing = _docFormat.Paragraphs.FirstOrDefault(p => p.Line == ln);
                    string nextKind = (existing != null && existing.Kind == kind) ? "normal" : kind;
                    _docFormat.Paragraphs.RemoveAll(p => p.Line == ln);
                    if (nextKind != "normal")
                        _docFormat.Paragraphs.Add(new DocParagraphStyle { Line = ln, Kind = nextKind });

                    TerapkanGayaSatuBaris(ln, nextKind);
                }

                rtbIsi.SelectionStart = selStart;
                rtbIsi.SelectionLength = selLen;
                TangkapSpanInlineDariRichTextBox();
            }
            finally
            {
                _applyingRichStyles = false;
            }
            TandaiDrafBerubah();
        }

        private void TerapkanGayaSatuBaris(int lineIndex, string kind)
        {
            if (!TryGetLogicalParagraphRange(rtbIsi.Text, lineIndex, out int lineStart, out int lineLen))
                return;

            rtbIsi.Select(lineStart, lineLen);
            switch (kind)
            {
                case "h2":
                    rtbIsi.SelectionBullet = false;
                    rtbIsi.SelectionIndent = 0;
                    rtbIsi.SelectionFont = Theme.EditorH2;
                    rtbIsi.SelectionColor = Theme.Ink;
                    rtbIsi.SelectionBackColor = Theme.Surface;
                    break;
                case "quote":
                    rtbIsi.SelectionBullet = false;
                    rtbIsi.SelectionIndent = Theme.S(this, 18);
                    rtbIsi.SelectionFont = Theme.EditorQuote;
                    rtbIsi.SelectionColor = Color.FromArgb(65, 86, 72);
                    rtbIsi.SelectionBackColor = Color.FromArgb(242, 245, 238);
                    break;
                case "ul":
                    rtbIsi.SelectionIndent = 0;
                    rtbIsi.SelectionBullet = true;
                    rtbIsi.SelectionFont = _focusMode ? Theme.EditorBodyFocus : Theme.EditorBody;
                    rtbIsi.SelectionColor = Theme.Ink;
                    rtbIsi.SelectionBackColor = Theme.Surface;
                    break;
                case "ol":
                    rtbIsi.SelectionBullet = false;
                    rtbIsi.SelectionIndent = Theme.S(this, 14);
                    rtbIsi.SelectionFont = _focusMode ? Theme.EditorBodyFocus : Theme.EditorBody;
                    rtbIsi.SelectionColor = Theme.Ink;
                    rtbIsi.SelectionBackColor = Theme.Surface;
                    break;
                default:
                    rtbIsi.SelectionBullet = false;
                    rtbIsi.SelectionIndent = 0;
                    rtbIsi.SelectionFont = _focusMode ? Theme.EditorBodyFocus : Theme.EditorBody;
                    rtbIsi.SelectionColor = Theme.Ink;
                    rtbIsi.SelectionBackColor = Theme.Surface;
                    break;
            }
        }

        private void TangkapFormatDariRichTextBox()
        {
            if (_previewMode) return;
            string currentText = rtbIsi.Text;
            int totalLines = currentText.Length == 0 ? 1 : currentText.Count(ch => ch == '\n') + 1;
            _docFormat.Paragraphs.RemoveAll(p => p.Line < 0 || p.Line >= totalLines || p.Kind == "normal");
            _docFormat.Paragraphs.Sort((a, b) => a.Line.CompareTo(b.Line));
            TangkapSpanInlineDariRichTextBox();
        }

        private void TangkapSpanInlineDariRichTextBox()
        {
            _docFormat.Spans.Clear();
            string text = rtbIsi.Text;
            int len = text.Length;
            if (len == 0 || len > 25000) return; // Untuk dokumen sangat besar lewati scan per karakter agar selalu responsif

            int savedStart = rtbIsi.SelectionStart;
            int savedLen = rtbIsi.SelectionLength;

            var paraLines = _docFormat.Paragraphs.ToDictionary(p => p.Line, p => p.Kind);
            DocInlineSpan? cur = null;
            int logicalLine = 0;

            for (int i = 0; i < len; i++)
            {
                if (text[i] == '\n')
                {
                    if (cur != null) { _docFormat.Spans.Add(cur); cur = null; }
                    logicalLine++;
                    continue;
                }
                if (text[i] == '\r')
                {
                    if (cur != null) { _docFormat.Spans.Add(cur); cur = null; }
                    continue;
                }

                if (paraLines.TryGetValue(logicalLine, out string? pk) && pk is "h2" or "quote")
                {
                    if (cur != null) { _docFormat.Spans.Add(cur); cur = null; }
                    continue;
                }

                rtbIsi.Select(i, 1);
                Font? f = rtbIsi.SelectionFont;
                bool b = f != null && f.Bold;
                bool it = f != null && f.Italic;
                bool u = f != null && f.Underline;
                bool s = f != null && f.Strikeout;

                if (!b && !it && !u && !s)
                {
                    if (cur != null) { _docFormat.Spans.Add(cur); cur = null; }
                    continue;
                }

                if (cur != null && cur.Start + cur.Length == i && cur.Bold == b && cur.Italic == it && cur.Underline == u && cur.Strike == s)
                {
                    cur.Length++;
                }
                else
                {
                    if (cur != null) _docFormat.Spans.Add(cur);
                    cur = new DocInlineSpan { Start = i, Length = 1, Bold = b, Italic = it, Underline = u, Strike = s };
                }
            }
            if (cur != null) _docFormat.Spans.Add(cur);

            rtbIsi.Select(savedStart, savedLen);
        }

        private void MuatTeksBerformatKeRichTextBox(string? rawText, SecarikDocFormat fmt)
        {
            _applyingRichStyles = true;
            rtbIsi.SuspendLayout();
            try
            {
                rtbIsi.ReadOnly = false;
                rtbIsi.Clear();
                ResetGayaDefaultRichTextBox();
                rtbIsi.Text = rawText ?? "";

                foreach (var p in fmt.Paragraphs)
                    TerapkanGayaSatuBaris(p.Line, p.Kind);

                Font baseFont = _focusMode ? Theme.EditorBodyFocus : Theme.EditorBody;
                foreach (var sp in fmt.Spans)
                {
                    if (sp.Start < 0 || sp.Length <= 0 || sp.Start + sp.Length > rtbIsi.TextLength) continue;
                    FontStyle fs = FontStyle.Regular;
                    if (sp.Bold) fs |= FontStyle.Bold;
                    if (sp.Italic) fs |= FontStyle.Italic;
                    if (sp.Underline) fs |= FontStyle.Underline;
                    if (sp.Strike) fs |= FontStyle.Strikeout;
                    rtbIsi.Select(sp.Start, sp.Length);
                    rtbIsi.SelectionFont = new Font(baseFont.FontFamily, baseFont.Size, fs);
                }

                rtbIsi.Select(0, 0);
                rtbIsi.ScrollToCaret();
            }
            finally
            {
                rtbIsi.ResumeLayout();
                _applyingRichStyles = false;
            }
        }

        private string AmbilTeksEditorKanoni()
        {
            if (_previewMode)
                return _stashEditCanonicalText;
            // RichTextBox menggunakan \n internal; kembalikan bentuk konsisten
            return rtbIsi.Text;
        }

        // ==================== 8. MODE PRATINJAU BACA-SAJA & KLIK TAUTAN (UI-03) ====================

        private string _stashEditCanonicalText = "";

        private void SetModePratinjau(bool enable)
        {
            if (_previewMode == enable) return;

            if (enable)
            {
                TutupPopupKaitan(restoreTriggerText: false);
                _savedEditSelStart = rtbIsi.SelectionStart;
                _savedEditSelLen = rtbIsi.SelectionLength;
                _savedEditScroll = GetRichScrollPos();
                TangkapFormatDariRichTextBox();
                _stashEditCanonicalText = rtbIsi.Text;

                _previewMode = true;
                RenderIsiKeModePratinjau(_stashEditCanonicalText);
                TerapkanVisibilitasModePratinjau();
            }
            else
            {
                _previewMode = false;
                TerapkanVisibilitasModePratinjau();
                MuatTeksBerformatKeRichTextBox(_stashEditCanonicalText, _docFormat);

                // Pulihkan seleksi dan posisi gulir semula (UI_DESIGN.md §3)
                rtbIsi.SelectionStart = Math.Clamp(_savedEditSelStart, 0, rtbIsi.TextLength);
                rtbIsi.SelectionLength = Math.Clamp(_savedEditSelLen, 0, Math.Max(0, rtbIsi.TextLength - rtbIsi.SelectionStart));
                SetRichScrollPos(_savedEditScroll);
                rtbIsi.Focus();
            }
            PerbaruiPlaceholderEditor();
        }

        private void TerapkanVisibilitasModePratinjau()
        {
            txtJudulCatatan.ReadOnly = _previewMode;
            rtbIsi.ReadOnly = _previewMode;
            pnlFormatToolbar.Visible = !_previewMode;
            btnPratinjau.Active = _previewMode;
            btnPratinjau.Icon = _previewMode ? IconKind.EditPencil : IconKind.Eye;
            tipCatatan.SetToolTip(btnPratinjau, _previewMode ? "Kembali menyunting" : "Pratinjau baca-saja & buka tautan");
        }

        private void RenderIsiKeModePratinjau(string? rawText)
        {
            _applyingRichStyles = true;
            _previewSpans.Clear();
            rtbIsi.SuspendLayout();
            try
            {
                rtbIsi.ReadOnly = false;
                rtbIsi.Clear();
                ResetGayaDefaultRichTextBox();

                string isi = rawText ?? "";
                var byId = _semuaCatatan.ToDictionary(n => n.Id);
                var mentions = NoteLinkHelper.ExtractMentions(isi, _activeMentions, _semuaCatatan, _activeNoteId);

                Font baseFont = _focusMode ? Theme.EditorBodyFocus : Theme.EditorBody;
                Font linkFont = new Font(baseFont.FontFamily, baseFont.Size, FontStyle.Underline | FontStyle.Bold);

                int cursor = 0;
                int order = 0;
                foreach (Match m in NoteLinkHelper.LinkPattern.Matches(isi))
                {
                    var parsed = NoteLinkHelper.ParseRawToken(m.Groups[1].Value);
                    if (string.IsNullOrWhiteSpace(parsed.RawToken) || string.IsNullOrWhiteSpace(parsed.JudulCatatan))
                        continue;

                    if (m.Index > cursor)
                        AppendStyledPreviewSegment(isi[cursor..m.Index], baseFont, Theme.Ink, Theme.Surface);

                    var mention = mentions.FirstOrDefault(x => x.OccurrenceOrder == order)
                                  ?? new NoteMention { RawToken = parsed.RawToken, DisplayLabel = parsed.JudulCatatan, Status = "Belum terhubung" };

                    Note? target = mention.TargetNoteId.HasValue && byId.TryGetValue(mention.TargetNoteId.Value, out var tn) ? tn : null;
                    int segStart = rtbIsi.TextLength;

                    if (target != null)
                    {
                        string lbl = $" {mention.DisplayLabel} ";
                        AppendStyledPreviewSegment(lbl, linkFont, Theme.Primary, Theme.PrimarySoft);
                        _previewSpans.Add((segStart, lbl.Length, mention, target));
                    }
                    else
                    {
                        string statusTag = mention.Status == "Ambigu" ? " (Pilih tujuan)" : " (Belum terhubung)";
                        string lbl = $" [[{mention.DisplayLabel}{statusTag}]] ";
                        AppendStyledPreviewSegment(lbl, linkFont, Theme.Accent, Theme.AccentSoft);
                        _previewSpans.Add((segStart, lbl.Length, mention, null));
                    }

                    cursor = m.Index + m.Length;
                    order++;
                }

                if (cursor < isi.Length)
                    AppendStyledPreviewSegment(isi[cursor..], baseFont, Theme.Ink, Theme.Surface);

                foreach (var p in _docFormat.Paragraphs)
                {
                    if (p.Kind is "h2" or "quote" or "ul" or "ol")
                        TerapkanGayaSatuBaris(p.Line, p.Kind);
                }

                rtbIsi.Select(0, 0);
                rtbIsi.ScrollToCaret();
                rtbIsi.ReadOnly = true;
            }
            finally
            {
                rtbIsi.ResumeLayout();
                _applyingRichStyles = false;
            }
        }

        private void AppendStyledPreviewSegment(string text, Font font, Color fg, Color bg)
        {
            if (string.IsNullOrEmpty(text)) return;
            rtbIsi.SelectionStart = rtbIsi.TextLength;
            rtbIsi.SelectionLength = 0;
            rtbIsi.SelectionFont = font;
            rtbIsi.SelectionColor = fg;
            rtbIsi.SelectionBackColor = bg;
            rtbIsi.AppendText(text);
        }

        private Point GetRichScrollPos()
        {
            Point pt = Point.Empty;
            if (rtbIsi.IsHandleCreated)
                SendMessage(rtbIsi.Handle, EM_GETSCROLLPOS, 0, ref pt);
            return pt;
        }

        private void SetRichScrollPos(Point pt)
        {
            if (rtbIsi.IsHandleCreated)
                SendMessage(rtbIsi.Handle, EM_SETSCROLLPOS, 0, ref pt);
        }

        // ==================== 9. EVENT INTERAKSI EDITOR, TAGS & MENU LAINNYA ====================

        private void SiapkanEditorInteraktif()
        {
            lblPlaceholderJudul.Click += (s, e) => txtJudulCatatan.Focus();
            lblPlaceholderIsi.Click += (s, e) => rtbIsi.Focus();

            txtJudulCatatan.TextChanged += (s, e) =>
            {
                PerbaruiPlaceholderEditor();
                if (!_memuatEditor) TandaiDrafBerubah();
            };
            txtJudulCatatan.KeyDown += (s, e) =>
            {
                // Enter pada judul langsung memindahkan fokus ke isi catatan (UI_DESIGN.md §2)
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    rtbIsi.Focus();
                }
            };

            rtbIsi.TextChanged += (s, e) =>
            {
                PerbaruiPlaceholderEditor();
                PerbaruiJumlahKata();
                if (_memuatEditor || _applyingRichStyles || _previewMode) return;

                TandaiDrafBerubah();
                SegarkanPanelRelasiDanInspector();

                if (!_sedangMenyisipkanKaitan)
                    DeteksiPemicuKurungSikuGanda();
            };

            rtbIsi.KeyDown += (s, e) =>
            {
                if (_previewMode) return;
                if (e.Control && e.KeyCode == Keys.B) { e.SuppressKeyPress = true; ToggleInlineStyle(FontStyle.Bold); }
                else if (e.Control && e.KeyCode == Keys.I) { e.SuppressKeyPress = true; ToggleInlineStyle(FontStyle.Italic); }
                else if (e.Control && e.KeyCode == Keys.U) { e.SuppressKeyPress = true; ToggleInlineStyle(FontStyle.Underline); }
                else if (pnlPopupKaitan.Visible && e.KeyCode == Keys.Down)
                {
                    e.SuppressKeyPress = true;
                    lstKaitan.Focus();
                    if (lstKaitan.Items.Count > 0 && lstKaitan.SelectedIndex < 0) lstKaitan.SelectedIndex = 0;
                }
            };

            // Interaksi klik tautan pada mode Pratinjau
            rtbIsi.MouseMove += (s, e) =>
            {
                if (TidakAktif || !_previewMode) return;
                var hit = HitTestPreviewSpan(e.Location);
                rtbIsi.Cursor = hit.HasValue ? Cursors.Hand : Cursors.IBeam;
                string tip = "";
                if (hit.HasValue)
                {
                    if (hit.Value.Target != null)
                        tip = $"{hit.Value.Target.JudulTampil} ({NoteTypes.LabelTampil(hit.Value.Target.Jenis)} · {hit.Value.Target.SumberRingkas})\nKlik untuk membuka catatan ini.";
                    else if (hit.Value.Mention.Status == "Ambigu")
                        tip = "Terdapat beberapa catatan dengan judul sama. Klik untuk memilih tujuan secara eksplisit.";
                    else
                        tip = "Catatan tujuan belum ditemukan. Klik untuk memilih atau membuat ide terkait.";
                }
                if (!string.Equals(tip, _activePreviewTip, StringComparison.Ordinal))
                {
                    _activePreviewTip = tip;
                    tipCatatan.SetToolTip(rtbIsi, string.IsNullOrEmpty(tip) ? null : tip);
                }
            };

            rtbIsi.MouseUp += (s, e) =>
            {
                if (!_previewMode || e.Button != MouseButtons.Left || rtbIsi.SelectionLength > 0) return;
                var hit = HitTestPreviewSpan(e.Location);
                if (!hit.HasValue) return;

                if (hit.Value.Target != null)
                    LompatKeCatatan(hit.Value.Target.Id);
                else
                    BukaDisambiguasiUntukMention(hit.Value.Mention);
            };

            // Tombol-tombol bilah aksi
            btnSumber.Click += (s, e) => BukaDialogSumber();
            btnKaitkan.Click += (s, e) => HandleLinkShortcut();
            btnPratinjau.Click += (s, e) => SetModePratinjau(!_previewMode);
            btnFokus.Click += (s, e) => SetFocusMode(!_focusMode);
            btnFavorit.Click += (s, e) => ToggleFavoritAktif();
            btnToggleInspector.Click += (s, e) => ToggleInspectorPanel();
            btnLainnya.Click += (s, e) => TampilkanMenuLainnya();
            btnSimpanCatatan.Click += (s, e) => SimpanCatatanAktif();
            btnCobaSimpanLagi.Click += (s, e) => SimpanCatatanAktif();
            btnJenisPill.Click += (s, e) => TampilkanMenuKonversiJenis(btnJenisPill);
            btnKembaliCatatan.Click += (s, e) => KembaliKeCatatanSebelumnya();

            // Panel relasi bawah (Korelasi terdeteksi | Backlinks + Lipat)
            btnTabOutgoing.Click += (s, e) => { _showIncomingTab = false; if (_relasiFolded) SetRelasiFolded(false); RenderPanelRelasiBawah(); };
            btnTabIncoming.Click += (s, e) => { _showIncomingTab = true; if (_relasiFolded) SetRelasiFolded(false); RenderPanelRelasiBawah(); };
            btnLipatRelasi.Click += (s, e) => SetRelasiFolded(!_relasiFolded);
        }

        private (int Start, int Length, NoteMention Mention, Note? Target)? HitTestPreviewSpan(Point pt)
        {
            if (_previewSpans.Count == 0 || rtbIsi.TextLength == 0) return null;
            int idx = rtbIsi.GetCharIndexFromPosition(pt);
            foreach (var sp in _previewSpans)
            {
                if (idx >= sp.Start && idx < sp.Start + sp.Length)
                    return sp;
            }
            return null;
        }

        private void PerbaruiPlaceholderEditor()
        {
            lblPlaceholderJudul.Visible = txtJudulCatatan.TextLength == 0;
            lblPlaceholderIsi.Visible = rtbIsi.TextLength == 0 && !_previewMode;
        }

        private void PerbaruiJumlahKata()
        {
            string plain = NoteLinkHelper.DisplayPlainText(AmbilTeksEditorKanoni()).Trim();
            int chars = plain.Length;
            int words = chars == 0 ? 0 : Regex.Matches(plain, @"\S+").Count;
            lblWordCount.Text = $"{words} kata · {chars} karakter   [Ctrl+S]";
        }

        private void TandaiDrafBerubah()
        {
            if (_memuatEditor) return;
            SetStatusFooter("Menulis draf…", Theme.Muted, showRetry: false);
            tmrAutoDraft.Stop();
            tmrAutoDraft.Start();
        }

        private void SimpanDrafOtomatis()
        {
            if (TidakAktif || _memuatEditor || !HasUnsavedChanges()) return;
            try
            {
                TangkapFormatDariRichTextBox();
                var draft = new NoteDraft
                {
                    DraftKey = CurrentDraftKey,
                    NoteId = _isNewDraft ? null : _activeNoteId,
                    Jenis = _activeJenis,
                    JudulCatatan = txtJudulCatatan.Text,
                    IsiCatatan = AmbilTeksEditorKanoni(),
                    IsiFormat = _docFormat.ToJson(),
                    FormatIsi = _docFormat.IsEmpty ? "plain" : "secfmt",
                    IsFavorite = _activeFavorite,
                    SourcesJson = JsonConvert.SerializeObject(_activeSources),
                    TagsJson = JsonConvert.SerializeObject(_activeTags),
                    MentionsJson = JsonConvert.SerializeObject(_activeMentions)
                };
                DatabaseHelper.SaveDraft(draft);
                SetStatusFooter("Draf tersimpan", Theme.Muted, showRetry: false);
            }
            catch
            {
                // Jangan menghapus teks pengguna bila penyimpanan draf gagal
                SetStatusFooter("Belum tersimpan", Theme.Danger, showRetry: true);
            }
        }

        private void SetStatusFooter(string text, Color color, bool showRetry)
        {
            lblStatusSimpan.Text = text;
            lblStatusSimpan.ForeColor = color;
            btnCobaSimpanLagi.Visible = showRetry;
            if (showRetry)
                btnCobaSimpanLagi.Location = new Point(lblStatusSimpan.Right + Theme.S(this, 10), Theme.S(this, 5));
        }

        // ==================== 10. BARIS TAG CATATAN (#TAG) ====================

        private void RenderBarisTag()
        {
            flowTags.SuspendLayout();
            foreach (Control c in flowTags.Controls.Cast<Control>().ToList())
            {
                flowTags.Controls.Remove(c);
                c.Dispose();
            }

            foreach (string tg in _activeTags)
            {
                string tagCopy = tg;
                var chip = new RelationPill(
                    "#" + tagCopy,
                    IconKind.None,
                    showClose: !_previewMode,
                    bg: Color.FromArgb(237, 242, 233),
                    fg: Theme.PrimaryHover);

                tipCatatan.SetToolTip(chip, _previewMode
                    ? $"Filter daftar catatan dengan #{tagCopy}"
                    : $"Klik untuk menyaring #{tagCopy} · Klik × di kanan untuk melepas tag");

                chip.PillClicked += () =>
                {
                    _tagFilter = string.Equals(_tagFilter, tagCopy, StringComparison.OrdinalIgnoreCase) ? null : tagCopy;
                    SaringDaftarCatatanKiri(_activeNoteId);
                };
                chip.RemoveClicked += () =>
                {
                    if (_previewMode) return;
                    _activeTags.RemoveAll(x => DatabaseHelper.NormalizeTag(x) == DatabaseHelper.NormalizeTag(tagCopy));
                    RenderBarisTag();
                    TandaiDrafBerubah();
                };
                flowTags.Controls.Add(chip);
            }

            if (!_previewMode)
            {
                var btnAddTag = new RoundedButton
                {
                    Text = "+ Tag",
                    Font = Theme.SmallBold,
                    Variant = ButtonVariant.Ghost,
                    Size = new Size(Theme.S(this, 62), Theme.S(this, 26)),
                    Radius = 6,
                    Margin = new Padding(0, 2, 0, 2),
                    AccessibleName = "Tambah tag catatan"
                };
                btnAddTag.Click += (s, e) => PromptTambahTag();
                flowTags.Controls.Add(btnAddTag);
            }

            flowTags.ResumeLayout(true);
        }

        private void PromptTambahTag()
        {
            using var dlg = new Form
            {
                Text = "Tambah tag",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                BackColor = Theme.Surface,
                Font = Theme.Body,
                ClientSize = new Size(Theme.S(this, 360), Theme.S(this, 162))
            };
            int pad = Theme.S(this, 20);
            var lbl = new Label
            {
                Text = "Kelompokkan catatan dengan kata kunci (tanpa spasi atau pisahkan koma):",
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                Location = new Point(pad, Theme.S(this, 16)),
                Size = new Size(dlg.ClientSize.Width - pad * 2, Theme.S(this, 34))
            };
            var inp = new InputBox
            {
                PlaceholderText = "Contoh: algoritma, zettelkasten",
                Location = new Point(pad, Theme.S(this, 56)),
                Size = new Size(dlg.ClientSize.Width - pad * 2, Theme.S(this, 38))
            };
            var btnOk = new RoundedButton
            {
                Text = "Tambahkan",
                Variant = ButtonVariant.Primary,
                Location = new Point(dlg.ClientSize.Width - pad - Theme.S(this, 118), Theme.S(this, 108)),
                Size = new Size(Theme.S(this, 118), Theme.S(this, 36))
            };
            var btnCancel = new RoundedButton
            {
                Text = "Batal",
                Variant = ButtonVariant.Secondary,
                Location = new Point(btnOk.Left - Theme.S(this, 88), Theme.S(this, 108)),
                Size = new Size(Theme.S(this, 80), Theme.S(this, 36)),
                DialogResult = DialogResult.Cancel
            };
            btnOk.Click += (s, e) => { dlg.DialogResult = DialogResult.OK; dlg.Close(); };
            inp.Inner.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; dlg.DialogResult = DialogResult.OK; dlg.Close(); } };
            dlg.CancelButton = btnCancel;
            dlg.Controls.AddRange(new Control[] { lbl, inp, btnCancel, btnOk });
            dlg.Shown += (s, e) => inp.FocusInput();

            if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
            {
                var parts = inp.Text.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                bool added = false;
                foreach (string raw in parts)
                {
                    string clean = raw.Trim().TrimStart('#').Trim();
                    string norm = DatabaseHelper.NormalizeTag(clean);
                    if (norm.Length > 0 && !_activeTags.Any(x => DatabaseHelper.NormalizeTag(x) == norm))
                    {
                        _activeTags.Add(clean);
                        added = true;
                    }
                }
                if (added)
                {
                    RenderBarisTag();
                    TandaiDrafBerubah();
                }
            }
        }

        // ==================== 11. PEMILIH TAUTAN TERPADU ([[ / CTRL+K / TOMBOL KAITKAN) ====================

        private void SiapkanPopupPemilihKaitan()
        {
            btnTutupPopup.Click += (s, e) => TutupPopupKaitan(restoreTriggerText: true);
            txtCariKaitan.Inner.TextChanged += (s, e) => IsiHasilPopupKaitan(txtCariKaitan.Text);
            txtCariKaitan.Inner.KeyDown += PopupKaitan_KeyDown;
            lstKaitan.KeyDown += PopupKaitan_KeyDown;
            lstKaitan.DrawItem += LstKaitan_DrawItem;
            lstKaitan.Click += (s, e) => PilihItemKaitanSaatIni();
            btnBuatIdeDariPopup.Click += (s, e) => BuatIdeTerkaitDariPemilih();
        }

        private void DeteksiPemicuKurungSikuGanda()
        {
            int caret = rtbIsi.SelectionStart;
            if (caret < 2 || caret > rtbIsi.TextLength) return;

            string text = rtbIsi.Text;
            if (text[caret - 2] == '[' && text[caret - 1] == '[')
            {
                // Jangan memicu ulang jika tepat sebelumnya sudah '[' (mis. '[[[')
                if (caret >= 3 && text[caret - 3] == '[') return;

                _disambiguateOccurrenceOrder = null;
                _triggerStartIdx = caret - 2;
                _triggerReplaceLen = 2;
                _priorSelStart = caret;
                _priorSelLen = 0;

                TampilkanPopupKaitan("Kaitkan catatan", initialQuery: "");
            }
        }

        private void BukaPopupKaitanDariTombol()
        {
            _disambiguateOccurrenceOrder = null;
            _priorSelStart = rtbIsi.SelectionStart;
            _priorSelLen = rtbIsi.SelectionLength;
            _triggerStartIdx = _priorSelStart;
            _triggerReplaceLen = _priorSelLen;

            string initQuery = _priorSelLen > 0 ? rtbIsi.SelectedText.Trim() : "";
            TampilkanPopupKaitan("Kaitkan catatan", initQuery);
        }

        private void BukaDisambiguasiUntukMention(NoteMention mention)
        {
            if (_previewMode) SetModePratinjau(false);
            _disambiguateOccurrenceOrder = mention.OccurrenceOrder;
            _priorSelStart = rtbIsi.SelectionStart;
            _priorSelLen = rtbIsi.SelectionLength;
            _triggerStartIdx = mention.CharStart;
            _triggerReplaceLen = mention.CharLength;

            TampilkanPopupKaitan($"Pilih tujuan untuk \"{mention.DisplayLabel}\"", mention.TargetTitleHint);
        }

        private void TampilkanPopupKaitan(string judulPopup, string initialQuery)
        {
            lblPopupJudul.Text = judulPopup;
            PosisikanPopupKaitan();
            txtCariKaitan.Text = initialQuery;
            IsiHasilPopupKaitan(initialQuery);
            pnlPopupKaitan.Visible = true;
            pnlPopupKaitan.BringToFront();
            txtCariKaitan.FocusInput();
            txtCariKaitan.Inner.SelectionStart = txtCariKaitan.Text.Length;
        }

        private void PosisikanPopupKaitan()
        {
            int pw = Theme.S(this, 415);
            int ph = Theme.S(this, 286);
            pnlPopupKaitan.Size = new Size(pw, ph);

            // Posisikan di dekat kursor teks bila ruang mencukupi (UI_DESIGN.md §3)
            Point caretInRtb = rtbIsi.GetPositionFromCharIndex(Math.Clamp(_triggerStartIdx, 0, rtbIsi.TextLength));
            Point caretInUc = PointToClient(rtbIsi.PointToScreen(caretInRtb));

            int x = Math.Clamp(caretInUc.X, Theme.S(this, 16), Math.Max(Theme.S(this, 16), ClientSize.Width - pw - Theme.S(this, 16)));
            int y = caretInUc.Y + Theme.S(this, 28);
            if (y + ph > ClientSize.Height - Theme.S(this, 16))
                y = Math.Max(Theme.S(this, 16), caretInUc.Y - ph - Theme.S(this, 8));

            pnlPopupKaitan.Location = new Point(x, y);
        }

        private void IsiHasilPopupKaitan(string kataKunci)
        {
            string kw = (kataKunci ?? "").Trim();
            // Kecualikan catatan aktif dari pemilih (ZETTELKASTEN.md §3)
            IEnumerable<Note> pool = _semuaCatatan.Where(n => !_activeNoteId.HasValue || n.Id != _activeNoteId.Value);

            if (kw.Length > 0)
            {
                pool = pool.Where(n =>
                    n.JudulTampil.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    n.JudulBuku.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    n.SumberRingkas.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    NoteLinkHelper.DisplayPlainText(n.IsiCatatan).Contains(kw, StringComparison.OrdinalIgnoreCase));
            }

            var list = pool.Take(40).ToList();
            lstKaitan.BeginUpdate();
            lstKaitan.Items.Clear();
            foreach (var n in list) lstKaitan.Items.Add(n);
            lstKaitan.EndUpdate();
            if (lstKaitan.Items.Count > 0) lstKaitan.SelectedIndex = 0;
        }

        private void LstKaitan_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstKaitan.Items.Count) return;
            if (lstKaitan.Items[e.Index] is not Note n) return;

            var g = e.Graphics;
            bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var bg = new SolidBrush(sel ? Theme.SelectedSoft : Theme.Surface))
                g.FillRectangle(bg, e.Bounds);

            int dotSz = Theme.S(this, 7);
            using (var db = new SolidBrush(Theme.NoteTypeColor(n.Jenis)))
                g.FillEllipse(db, e.Bounds.X + Theme.S(this, 8), e.Bounds.Y + Theme.S(this, 11), dotSz, dotSz);

            // Tampilkan judul, ID, jenis, sumber, dan cuplikan untuk membedakan judul kembar bahkan dari buku yang sama!
            string titleLine = $"{n.JudulTampil}   (#{n.Id})";
            string subLine = $"{NoteTypes.LabelTampil(n.Jenis)} · {n.SumberRingkas} — {Potong(NoteLinkHelper.DisplayPlainText(n.IsiCatatan).Replace('\n', ' '), 46)}";

            int tx = e.Bounds.X + Theme.S(this, 22);
            int tw = Math.Max(40, e.Bounds.Width - Theme.S(this, 28));
            const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

            TextRenderer.DrawText(g, titleLine, Theme.BodyMedium,
                new Rectangle(tx, e.Bounds.Y + Theme.S(this, 4), tw, Theme.S(this, 20)), Theme.Primary, tf);
            TextRenderer.DrawText(g, subLine, Theme.Small,
                new Rectangle(tx, e.Bounds.Y + Theme.S(this, 24), tw, Theme.S(this, 19)), Theme.Muted, tf);
        }

        private void PopupKaitan_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                TutupPopupKaitan(restoreTriggerText: true);
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                PilihItemKaitanSaatIni();
            }
            else if (e.KeyCode == Keys.Down && lstKaitan.Items.Count > 0)
            {
                e.SuppressKeyPress = true;
                lstKaitan.SelectedIndex = (lstKaitan.SelectedIndex + 1) % lstKaitan.Items.Count;
            }
            else if (e.KeyCode == Keys.Up && lstKaitan.Items.Count > 0)
            {
                e.SuppressKeyPress = true;
                lstKaitan.SelectedIndex = (lstKaitan.SelectedIndex - 1 + lstKaitan.Items.Count) % lstKaitan.Items.Count;
            }
        }

        /// <summary>
        /// Membatalkan atau menutup pemilih tautan.
        /// Jika dibatalkan via Esc, mengembalikan teks &amp; seleksi persis ke keadaan semula tanpa menyisipkan tautan (ZETTELKASTEN.md §3).
        /// </summary>
        private void TutupPopupKaitan(bool restoreTriggerText)
        {
            if (!pnlPopupKaitan.Visible) return;
            pnlPopupKaitan.Visible = false;

            if (restoreTriggerText && !_previewMode)
            {
                rtbIsi.Focus();
                rtbIsi.SelectionStart = Math.Clamp(_priorSelStart, 0, rtbIsi.TextLength);
                rtbIsi.SelectionLength = Math.Clamp(_priorSelLen, 0, Math.Max(0, rtbIsi.TextLength - rtbIsi.SelectionStart));
            }
        }

        private void PilihItemKaitanSaatIni()
        {
            if (lstKaitan.SelectedItem is not Note target) return;
            SisipkanTautanKeTarget(target);
        }

        private void SisipkanTautanKeTarget(Note target)
        {
            pnlPopupKaitan.Visible = false;
            string token = NoteLinkHelper.FormatToken(target, _semuaCatatan);
            string innerToken = token[2..^2];

            _sedangMenyisipkanKaitan = true;
            try
            {
                int start = Math.Clamp(_triggerStartIdx, 0, rtbIsi.TextLength);
                int len = Math.Clamp(_triggerReplaceLen, 0, Math.Max(0, rtbIsi.TextLength - start));

                rtbIsi.Select(start, len);
                rtbIsi.SelectedText = token;
                int afterCaret = start + token.Length;

                // Hitung urutan kemunculan token yang baru disisipkan agar terikat tegas ke target.Id
                int occOrder = NoteLinkHelper.LinkPattern.Matches(rtbIsi.Text[..start]).Count;
                if (_disambiguateOccurrenceOrder.HasValue)
                    _activeMentions.RemoveAll(m => m.OccurrenceOrder == _disambiguateOccurrenceOrder.Value);

                // Geser indeks kemunculan sesudahnya bila ini sisipan baru
                if (!_disambiguateOccurrenceOrder.HasValue)
                {
                    foreach (var m in _activeMentions.Where(x => x.OccurrenceOrder >= occOrder))
                        m.OccurrenceOrder++;
                }

                _activeMentions.Add(new NoteMention
                {
                    SourceNoteId = _activeNoteId ?? 0,
                    OccurrenceOrder = occOrder,
                    RawToken = innerToken,
                    DisplayLabel = target.JudulTampil,
                    TargetNoteId = target.Id,
                    Status = "Terhubung"
                });
                _activeMentions = _activeMentions.OrderBy(m => m.OccurrenceOrder).ToList();

                rtbIsi.Focus();
                rtbIsi.Select(afterCaret, 0);
            }
            finally
            {
                _sedangMenyisipkanKaitan = false;
                _disambiguateOccurrenceOrder = null;
            }

            TandaiDrafBerubah();
            SegarkanPanelRelasiDanInspector();
        }

        private void BuatIdeTerkaitDariPemilih()
        {
            string seedTitle = txtCariKaitan.Text.Trim();
            TutupPopupKaitan(restoreTriggerText: false);

            using var dlg = new FormBuatIdeTerkait(
                string.IsNullOrWhiteSpace(txtJudulCatatan.Text) ? "Catatan aktif" : txtJudulCatatan.Text.Trim(),
                seedTitle);

            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            if (dlg.SaveAsDraftOnly)
            {
                DatabaseHelper.SaveDraft(new NoteDraft
                {
                    DraftKey = "new",
                    Jenis = NoteTypes.Ide,
                    JudulCatatan = dlg.JudulIde,
                    IsiCatatan = dlg.IsiIde
                });
                MessageBox.Show(FindForm(), "Ide baru disimpan sebagai draf dan siap dilanjutkan kapan saja.",
                    "Draf Tersimpan", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var newIdea = new Note
            {
                Jenis = NoteTypes.Ide,
                JudulCatatan = dlg.JudulIde,
                IsiCatatan = dlg.IsiIde
            };
            int newId = DatabaseHelper.SaveNoteV3(newIdea, new List<NoteSource>(), _activeTags, null);
            _semuaCatatan = DatabaseHelper.GetNotes();
            var created = _semuaCatatan.FirstOrDefault(n => n.Id == newId);
            if (created != null)
            {
                // Masukkan A -> B saja (jangan tambahkan B -> A palsu!)
                SisipkanTautanKeTarget(created);
                SaringDaftarCatatanKiri(_activeNoteId);
            }
        }

        // ==================== 12. PANEL RELASI BAWAH & PANEL INSPECTOR GRAF LOKAL ====================

        private void SetRelasiFolded(bool folded)
        {
            _relasiFolded = folded;
            flowRelasiPills.Visible = !folded;
            pnlRelasiBar.Height = Theme.S(this, folded ? 42 : 96);
            btnLipatRelasi.Icon = folded ? IconKind.ChevronDown : IconKind.ChevronUp;
        }

        private void SegarkanPanelRelasiDanInspector()
        {
            RenderPanelRelasiBawah();
            if (pnlInspector.Visible)
                RenderIsiInspector();
        }

        private void RenderPanelRelasiBawah()
        {
            string currentBody = AmbilTeksEditorKanoni();
            var mentions = NoteLinkHelper.ExtractMentions(currentBody, _activeMentions, _semuaCatatan, _activeNoteId);
            _activeMentions = mentions;

            var byId = _semuaCatatan.ToDictionary(n => n.Id);

            // Himpunan ID tujuan unik yang sudah pasti terhubung (ZETTELKASTEN.md §3)
            var resolvedTargets = mentions
                .Where(m => m.TargetNoteId.HasValue && byId.ContainsKey(m.TargetNoteId.Value))
                .Select(m => byId[m.TargetNoteId!.Value])
                .GroupBy(n => n.Id)
                .Select(g => g.First())
                .ToList();

            var unresolvedMentions = mentions.Where(m => !m.TargetNoteId.HasValue).ToList();

            // Himpunan ID asal unik yang merujuk catatan ini (Backlinks)
            var incomingNotes = new List<Note>();
            if (!_isNewDraft && _activeNoteId.HasValue)
            {
                int myId = _activeNoteId.Value;
                incomingNotes = _semuaCatatan
                    .Where(n => n.Id != myId && n.Mentions.Any(m => m.TargetNoteId == myId))
                    .ToList();
            }

            btnTabOutgoing.Text = $"Korelasi terdeteksi ({resolvedTargets.Count})";
            btnTabIncoming.Text = $"Backlinks ({incomingNotes.Count})";
            btnTabOutgoing.Selected = !_showIncomingTab;
            btnTabIncoming.Selected = _showIncomingTab;

            flowRelasiPills.SuspendLayout();
            foreach (Control c in flowRelasiPills.Controls.Cast<Control>().ToList())
            {
                flowRelasiPills.Controls.Remove(c);
                c.Dispose();
            }

            if (!_showIncomingTab)
            {
                foreach (var target in resolvedTargets)
                {
                    int tid = target.Id;
                    var pill = new RelationPill(
                        target.JudulTampil,
                        IconKind.ArrowUpRight,
                        showClose: !_previewMode,
                        bg: Theme.Surface,
                        fg: Theme.Primary);
                    tipCatatan.SetToolTip(pill, $"{target.JudulTampil} ({NoteTypes.LabelTampil(target.Jenis)} · {target.SumberRingkas})\nKlik untuk membuka catatan tujuan.");
                    pill.PillClicked += () => LompatKeCatatan(tid);
                    pill.RemoveClicked += () => LepasSemuaPenyebutanTarget(tid);
                    flowRelasiPills.Controls.Add(pill);
                }

                // Tampilkan token yang belum terhubung / ambigu tanpa menghitungnya ke angka korelasi aktif!
                foreach (var um in unresolvedMentions)
                {
                    var captured = um;
                    string statusLbl = um.Status == "Ambigu" ? "Pilih tujuan" : "Belum terhubung";
                    var pill = new RelationPill(
                        $"{um.DisplayLabel} · {statusLbl}",
                        IconKind.Info,
                        showClose: !_previewMode,
                        bg: Theme.AccentSoft,
                        fg: Theme.Accent);
                    tipCatatan.SetToolTip(pill, "Klik untuk memilih catatan tujuan secara eksplisit atau membuat ide baru.");
                    pill.PillClicked += () => BukaDisambiguasiUntukMention(captured);
                    pill.RemoveClicked += () =>
                    {
                        if (_previewMode) return;
                        _sedangMenyisipkanKaitan = true;
                        try { rtbIsi.Text = NoteLinkHelper.RemoveLinkToken(rtbIsi.Text, captured.RawToken); }
                        finally { _sedangMenyisipkanKaitan = false; }
                        TandaiDrafBerubah();
                        SegarkanPanelRelasiDanInspector();
                    };
                    flowRelasiPills.Controls.Add(pill);
                }

                if (resolvedTargets.Count == 0 && unresolvedMentions.Count == 0)
                {
                    flowRelasiPills.Controls.Add(new Label
                    {
                        AutoSize = true,
                        Font = Theme.Small,
                        ForeColor = Theme.Muted,
                        Text = "Ketik [[ atau tekan Ctrl+K untuk menghubungkan catatan lain.",
                        Margin = new Padding(2, 6, 0, 0)
                    });
                }
            }
            else
            {
                if (incomingNotes.Count == 0)
                {
                    flowRelasiPills.Controls.Add(new Label
                    {
                        AutoSize = true,
                        Font = Theme.Small,
                        ForeColor = Theme.Muted,
                        Text = "Belum ada catatan lain yang menautkan catatan ini.",
                        Margin = new Padding(2, 6, 0, 0)
                    });
                }
                else
                {
                    foreach (var src in incomingNotes)
                    {
                        int sid = src.Id;
                        var pill = new RelationPill(
                            src.JudulTampil,
                            IconKind.ArrowDownLeft,
                            showClose: false,
                            bg: Theme.Surface,
                            fg: Theme.Slate);
                        tipCatatan.SetToolTip(pill, $"Ditautkan dari: {src.JudulTampil} ({src.SumberRingkas})\nKlik untuk membuka.");
                        pill.PillClicked += () => LompatKeCatatan(sid);
                        flowRelasiPills.Controls.Add(pill);
                    }
                }
            }

            flowRelasiPills.ResumeLayout(true);
        }

        private void LepasSemuaPenyebutanTarget(int targetNoteId)
        {
            if (_previewMode) return;
            _sedangMenyisipkanKaitan = true;
            try
            {
                string updated = NoteLinkHelper.ConvertMentionsToPlainTextForDeletedTarget(rtbIsi.Text, _activeMentions, targetNoteId);
                _activeMentions.RemoveAll(m => m.TargetNoteId == targetNoteId);
                MuatTeksBerformatKeRichTextBox(updated, _docFormat);
            }
            finally
            {
                _sedangMenyisipkanKaitan = false;
            }
            TandaiDrafBerubah();
            SegarkanPanelRelasiDanInspector();
        }

        private void BangunPanelInspectorKanan()
        {
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = Theme.S(this, 30), BackColor = Theme.Surface };
            var lblHead = new Label
            {
                Text = "Graf lokal & sumber",
                UseMnemonic = false,
                Font = Theme.BodyMedium,
                ForeColor = Theme.Primary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var btnExpandGraph = new NavButton { Icon = IconKind.FocusCorners, Text = "", Dock = DockStyle.Right, Width = Theme.S(this, 28), AccessibleName = "Buka Graf Pengetahuan penuh" };
            btnExpandGraph.Click += (s, e) => (FindForm() as Form1)?.BukaStatistik("graph");
            var btnCloseInsp = new NavButton { Icon = IconKind.Close, Text = "", Dock = DockStyle.Right, Width = Theme.S(this, 28), AccessibleName = "Tutup panel" };
            btnCloseInsp.Click += (s, e) => ToggleInspectorPanel();
            pnlTop.Controls.Add(lblHead);
            pnlTop.Controls.Add(btnExpandGraph);
            pnlTop.Controls.Add(btnCloseInsp);

            _pnlLocalGraphCanvas = new Panel
            {
                Dock = DockStyle.Top,
                Height = Theme.S(this, 184),
                BackColor = Color.FromArgb(246, 244, 238),
                Cursor = Cursors.Hand
            };
            _pnlLocalGraphCanvas.Paint += PaintLocalGraphCanvas;
            _pnlLocalGraphCanvas.MouseClick += (s, e) =>
            {
                foreach (var h in _localGraphHits)
                {
                    if (h.Bounds.Contains(e.Location) && h.NoteId != (_activeNoteId ?? -1))
                    {
                        LompatKeCatatan(h.NoteId);
                        break;
                    }
                }
            };

            var pnlScroll = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Theme.Surface,
                Padding = new Padding(0, Theme.S(this, 10), 0, 0)
            };

            var lblSrcHead = new Label { Text = "Sumber bacaan", Font = Theme.SmallBold, ForeColor = Theme.Ink, AutoSize = true, Margin = new Padding(0, 4, 0, 4) };
            _flowInspectorSources = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Theme.Surface };

            var lblUnlinkedHead = new Label { Text = "Penyebutan belum ditautkan", Font = Theme.SmallBold, ForeColor = Theme.Ink, AutoSize = true, Margin = new Padding(0, 12, 0, 4) };
            _flowInspectorUnlinked = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Theme.Surface };

            pnlScroll.Controls.AddRange(new Control[] { lblSrcHead, _flowInspectorSources, lblUnlinkedHead, _flowInspectorUnlinked });

            pnlInspector.Controls.Add(pnlScroll);
            pnlInspector.Controls.Add(_pnlLocalGraphCanvas);
            pnlInspector.Controls.Add(pnlTop);
        }

        private void ToggleInspectorPanel()
        {
            if (_focusMode) SetFocusMode(false);
            pnlInspector.Visible = !pnlInspector.Visible;
            btnToggleInspector.Active = pnlInspector.Visible;
            SesuaikanProporsiPanel();
            if (pnlInspector.Visible) RenderIsiInspector();
        }

        private void RenderIsiInspector()
        {
            _pnlLocalGraphCanvas.Invalidate();
            int itemW = Math.Max(160, pnlInspector.Width - Theme.S(this, 42));

            // 1. Daftar Sumber
            _flowInspectorSources.SuspendLayout();
            foreach (Control c in _flowInspectorSources.Controls.Cast<Control>().ToList())
            {
                _flowInspectorSources.Controls.Remove(c);
                c.Dispose();
            }

            if (_activeSources.Count == 0)
            {
                _flowInspectorSources.Controls.Add(new Label
                {
                    Text = "Belum ada buku sumber.",
                    Font = Theme.Small,
                    ForeColor = Theme.Muted,
                    AutoSize = true
                });
            }
            else
            {
                foreach (var src in _activeSources)
                {
                    var captured = src;
                    string lbl = captured.JudulBukuTampil;
                    if (captured.Halaman.HasValue) lbl += $" · Hlm. {captured.Halaman.Value}";
                    if (captured.IsOutOfCollection) lbl += " (Di luar koleksi)";
                    var btn = new RoundedButton
                    {
                        Text = Potong(lbl, 28),
                        Icon = IconKind.OpenBook,
                        Variant = ButtonVariant.Secondary,
                        Size = new Size(itemW, Theme.S(this, 34)),
                        Margin = new Padding(0, 0, 0, Theme.S(this, 4))
                    };
                    btn.Click += (s, e) =>
                    {
                        if (captured.EbookId.HasValue)
                            BukuActionHelper.BukaPembacaPdf(this, captured.EbookId.Value, captured.Halaman);
                        else
                            BukaDialogSumber();
                    };
                    _flowInspectorSources.Controls.Add(btn);
                }
            }
            _flowInspectorSources.ResumeLayout(true);

            // 2. Penyebutan judul dalam teks biasa tanpa tautan (CR-020 — hubungkan HANYA setelah pengguna memilih!)
            _flowInspectorUnlinked.SuspendLayout();
            foreach (Control c in _flowInspectorUnlinked.Controls.Cast<Control>().ToList())
            {
                _flowInspectorUnlinked.Controls.Remove(c);
                c.Dispose();
            }

            var unlinked = DatabaseHelper.FindUnlinkedMentions(_activeNoteId, AmbilTeksEditorKanoni());
            if (unlinked.Count == 0)
            {
                _flowInspectorUnlinked.Controls.Add(new Label
                {
                    Text = "Tidak ada penyebutan judul lain.",
                    Font = Theme.Small,
                    ForeColor = Theme.Muted,
                    AutoSize = true
                });
            }
            else
            {
                foreach (var cand in unlinked.Take(6))
                {
                    var captured = cand;
                    var btn = new RoundedButton
                    {
                        Text = $"Tautkan: {Potong(captured.JudulCatatan, 20)}",
                        Icon = IconKind.Link,
                        Variant = ButtonVariant.Ghost,
                        Size = new Size(itemW, Theme.S(this, 32)),
                        Margin = new Padding(0, 0, 0, Theme.S(this, 3))
                    };
                    tipCatatan.SetToolTip(btn, $"Ubah penyebutan \"{captured.JudulCatatan}\" ({captured.SumberRingkas}) menjadi tautan eksplisit");
                    btn.Click += (s, e) => TautkanPenyebutanBiasaSecaraEksplisit(captured);
                    _flowInspectorUnlinked.Controls.Add(btn);
                }
            }
            _flowInspectorUnlinked.ResumeLayout(true);
        }

        private void TautkanPenyebutanBiasaSecaraEksplisit(UnlinkedMentionCandidate cand)
        {
            if (_previewMode) SetModePratinjau(false);
            var target = _semuaCatatan.FirstOrDefault(n => n.Id == cand.CandidateNoteId);
            if (target == null) return;

            int idx = rtbIsi.Text.IndexOf(cand.JudulCatatan, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return;

            _triggerStartIdx = idx;
            _triggerReplaceLen = cand.JudulCatatan.Length;
            SisipkanTautanKeTarget(target);
        }

        private void PaintLocalGraphCanvas(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            _localGraphHits.Clear();

            var r = new Rectangle(0, 0, _pnlLocalGraphCanvas.Width - 1, _pnlLocalGraphCanvas.Height - 1);
            using (var borderPen = new Pen(Theme.Border))
                g.DrawRectangle(borderPen, r);

            // Titik grid halus seperti Secarik-Preview-V3.html .graphbox
            using (var dotBrush = new SolidBrush(Color.FromArgb(220, 216, 206)))
            {
                int step = Theme.S(this, 14);
                for (int y = step; y < r.Height; y += step)
                    for (int x = step; x < r.Width; x += step)
                        g.FillRectangle(dotBrush, x, y, 1, 1);
            }

            string centerTitle = string.IsNullOrWhiteSpace(txtJudulCatatan.Text) ? "Catatan aktif" : Potong(txtJudulCatatan.Text.Trim(), 16);
            int cx = r.Width / 2;
            int cy = r.Height / 2;

            var byId = _semuaCatatan.ToDictionary(n => n.Id);
            var outNeighbors = _activeMentions
                .Where(m => m.TargetNoteId.HasValue && byId.ContainsKey(m.TargetNoteId.Value))
                .Select(m => (Note: byId[m.TargetNoteId!.Value], IsOut: true))
                .GroupBy(x => x.Note.Id).Select(grp => grp.First()).ToList();

            var inNeighbors = (!_isNewDraft && _activeNoteId.HasValue)
                ? _semuaCatatan.Where(n => n.Id != _activeNoteId.Value && n.Mentions.Any(m => m.TargetNoteId == _activeNoteId.Value))
                    .Where(n => outNeighbors.All(o => o.Note.Id != n.Id))
                    .Select(n => (Note: n, IsOut: false)).ToList()
                : new List<(Note Note, bool IsOut)>();

            var neighbors = outNeighbors.Concat(inNeighbors).Take(8).ToList();
            float rx = r.Width * 0.34f;
            float ry = r.Height * 0.33f;

            var positions = new List<(Point Pt, Note Note, bool IsOut)>();
            for (int i = 0; i < neighbors.Count; i++)
            {
                double ang = (i * 2.0 * Math.PI / Math.Max(1, neighbors.Count)) - Math.PI / 2.0;
                int nx = cx + (int)Math.Round(Math.Cos(ang) * rx);
                int ny = cy + (int)Math.Round(Math.Sin(ang) * ry);
                positions.Add((new Point(nx, ny), neighbors[i].Note, neighbors[i].IsOut));
            }

            using (var edgePen = new Pen(Color.FromArgb(170, 33, 78, 60), 1.35f))
            {
                foreach (var p in positions)
                {
                    g.DrawLine(edgePen, cx, cy, p.Pt.X, p.Pt.Y);
                    // Panah arah kecil
                    Point from = p.IsOut ? new Point(cx, cy) : p.Pt;
                    Point to = p.IsOut ? p.Pt : new Point(cx, cy);
                    double ang = Math.Atan2(to.Y - from.Y, to.X - from.X);
                    float tx = to.X - (float)Math.Cos(ang) * Theme.S(this, 10);
                    float ty = to.Y - (float)Math.Sin(ang) * Theme.S(this, 10);
                    var arrowPts = new[]
                    {
                        new PointF(tx, ty),
                        new PointF(tx - 6f * (float)Math.Cos(ang - 0.5), ty - 6f * (float)Math.Sin(ang - 0.5)),
                        new PointF(tx - 6f * (float)Math.Cos(ang + 0.5), ty - 6f * (float)Math.Sin(ang + 0.5))
                    };
                    using var ab = new SolidBrush(Theme.Primary);
                    g.FillPolygon(ab, arrowPts);
                }
            }

            // Gambar tetangga
            int nr = Theme.S(this, 7);
            foreach (var p in positions)
            {
                var box = new Rectangle(p.Pt.X - nr, p.Pt.Y - nr, nr * 2, nr * 2);
                using (var nb = new SolidBrush(Theme.NoteTypeColor(p.Note.Jenis)))
                    g.FillEllipse(nb, box);
                using (var wp = new Pen(Theme.Surface, 1.5f))
                    g.DrawEllipse(wp, box);

                var hitBox = new Rectangle(p.Pt.X - 36, p.Pt.Y - 22, 72, 44);
                _localGraphHits.Add((hitBox, p.Note.Id, p.Note.JudulTampil));

                int lblY = p.Pt.Y < cy ? p.Pt.Y - nr - Theme.S(this, 17) : p.Pt.Y + nr + 3;
                TextRenderer.DrawText(g, Potong(p.Note.JudulTampil, 15), Theme.Badge,
                    new Rectangle(p.Pt.X - 52, lblY, 104, 16),
                    Theme.Ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            // Gambar simpul pusat aktif
            int cr = Theme.S(this, 10);
            using (var halo = new SolidBrush(Color.FromArgb(32, 33, 78, 60)))
                g.FillEllipse(halo, cx - cr - 5, cy - cr - 5, (cr + 5) * 2, (cr + 5) * 2);
            using (var cb = new SolidBrush(Theme.Primary))
                g.FillEllipse(cb, cx - cr, cy - cr, cr * 2, cr * 2);
            using (var cwp = new Pen(Theme.Surface, 2f))
                g.DrawEllipse(cwp, cx - cr, cy - cr, cr * 2, cr * 2);

            TextRenderer.DrawText(g, centerTitle, Theme.SmallBold,
                new Rectangle(cx - 60, cy + cr + 3, 120, 18),
                Theme.Primary, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        // ==================== 13. SIMPAN, KONVERSI, LOMPAT, PROYEK, EKSPOR & HAPUS ====================

        private bool SimpanCatatanAktif()
        {
            if (_previewMode)
            {
                // Dalam mode pratinjau, gunakan teks kanonis yang sedang dipegang
            }
            else
            {
                TangkapFormatDariRichTextBox();
            }

            string judul = txtJudulCatatan.Text.Trim();
            string isi = _previewMode ? _stashEditCanonicalText : AmbilTeksEditorKanoni();

            if (!DatabaseHelper.ValidateNoteForSave(_activeJenis, judul, isi, _activeSources, _hadLostReferenceSource, out string pesanVal))
            {
                MessageBox.Show(FindForm(), pesanVal, "Validasi Catatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (_activeJenis != NoteTypes.Cepat && judul.Length == 0) txtJudulCatatan.Focus();
                else rtbIsi.Focus();
                return false;
            }

            var note = new Note
            {
                Id = _isNewDraft ? 0 : (_activeNoteId ?? 0),
                EbookId = _activeSources.FirstOrDefault(s => s.EbookId.HasValue)?.EbookId,
                Jenis = _activeJenis,
                JudulCatatan = judul,
                IsiCatatan = isi,
                IsiFormat = _docFormat.ToJson(),
                FormatIsi = _docFormat.IsEmpty ? "plain" : "secfmt",
                IsFavorite = _activeFavorite
            };

            try
            {
                tmrAutoDraft.Stop();
                string draftKeyToClear = CurrentDraftKey;

                // Simpan seleksi & kursor saat ini agar editor tidak melompat sesudah commit (ARCHITECTURE.md §5)
                int selStart = rtbIsi.SelectionStart;
                int selLen = rtbIsi.SelectionLength;
                Point scroll = GetRichScrollPos();

                int savedId = DatabaseHelper.SaveNoteV3(note, _activeSources, _activeTags, _activeMentions, clearDraftKey: draftKeyToClear);
                _activeNoteId = savedId;
                _isNewDraft = false;

                _semuaCatatan = DatabaseHelper.GetNotes();
                var savedFull = _semuaCatatan.FirstOrDefault(x => x.Id == savedId);
                if (savedFull != null)
                {
                    _activeSources = savedFull.Sources.ToList();
                    _activeTags = savedFull.Tags.ToList();
                    _activeMentions = savedFull.Mentions.ToList();
                    lblTanggalMeta.Text = $"Tersimpan {Theme.FormatTanggal(savedFull.TanggalDiubah)}";
                }

                lblListHeading.Text = $"Catatan ({_semuaCatatan.Count})";
                SaringDaftarCatatanKiri(savedId);
                SegarkanHeaderDanMetaEditor();
                CatatBaselineTersimpan();
                SegarkanPanelRelasiDanInspector();

                if (!_previewMode)
                {
                    rtbIsi.SelectionStart = Math.Clamp(selStart, 0, rtbIsi.TextLength);
                    rtbIsi.SelectionLength = Math.Clamp(selLen, 0, Math.Max(0, rtbIsi.TextLength - rtbIsi.SelectionStart));
                    SetRichScrollPos(scroll);
                }
                return true;
            }
            catch (Exception ex)
            {
                // Gagal simpan: pertahankan seluruh teks di editor dan sediakan tombol Coba Lagi (UI_DESIGN.md §2, CR-017)
                _lastSaveFailed = true;
                SetStatusFooter("Belum tersimpan", Theme.Danger, showRetry: true);
                MessageBox.Show(FindForm(),
                    "Catatan belum dapat disimpan ke basis data. Seluruh teks Anda tetap aman di editor; klik 'Coba lagi' setelah gangguan teratasi.\n\nDetail: " + ex.Message,
                    "Gagal Menyimpan Catatan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void BukaDialogCatatanBaru()
        {
            if (!ConfirmCanLeave()) return;

            bool koleksiKosong = DatabaseHelper.GetBooks(limit: 1).Count == 0;
            using var dlg = new FormCatatanBaru(koleksiKosong);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            switch (dlg.Choice)
            {
                case NewNoteStartChoice.IdePermanen:
                    MulaiCatatanBaruInternal(NoteTypes.Ide, new List<NoteSource>());
                    break;

                case NewNoteStartChoice.CatatanCepat:
                    MulaiCatatanBaruInternal(NoteTypes.Cepat, new List<NoteSource>());
                    break;

                case NewNoteStartChoice.ReferensiBuku:
                    using (var srcDlg = new FormSumberCatatan(Array.Empty<NoteSource>(), openDirectlyForAdd: true))
                    {
                        if (srcDlg.ShowDialog(FindForm()) == DialogResult.OK && srcDlg.ResultSources.Count > 0)
                            MulaiCatatanBaruInternal(NoteTypes.Referensi, srcDlg.ResultSources);
                    }
                    break;

                case NewNoteStartChoice.TambahBukuKoleksi:
                    using (var frmBuku = new FormBuku())
                    {
                        if (frmBuku.ShowDialog(FindForm()) == DialogResult.OK)
                        {
                            var newest = DatabaseHelper.GetBooks(limit: 1).FirstOrDefault();
                            var srcs = newest != null
                                ? new List<NoteSource>
                                {
                                    new NoteSource
                                    {
                                        EbookId = newest.Id,
                                        JudulBukuSnapshot = newest.Judul,
                                        PenulisSnapshot = newest.Penulis,
                                        KategoriSnapshot = newest.Kategori,
                                        FilePathSnapshot = newest.FilePath,
                                        JudulBukuAktif = newest.Judul
                                    }
                                }
                                : new List<NoteSource>();
                            MulaiCatatanBaruInternal(NoteTypes.Referensi, srcs);
                        }
                    }
                    break;
            }
        }

        private void BukaDialogSumber()
        {
            if (DatabaseHelper.GetBooks(limit: 1).Count == 0 && _activeSources.Count == 0)
            {
                var jawab = MessageBox.Show(FindForm(),
                    "Koleksi buku masih kosong. Apakah Anda ingin menambahkan buku PDF ke koleksi terlebih dahulu?",
                    "Koleksi Kosong", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (jawab == DialogResult.Yes)
                {
                    using var fb = new FormBuku();
                    if (fb.ShowDialog(FindForm()) != DialogResult.OK) return;
                }
                else return;
            }

            using var dlg = new FormSumberCatatan(_activeSources);
            if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
            {
                _activeSources = dlg.ResultSources;
                SegarkanHeaderDanMetaEditor();
                SegarkanPanelRelasiDanInspector();
                TandaiDrafBerubah();
            }
        }

        private void ToggleFavoritAktif()
        {
            _activeFavorite = !_activeFavorite;
            SegarkanHeaderDanMetaEditor();
            if (!_isNewDraft && _activeNoteId.HasValue && !HasUnsavedChangesExceptFavorite())
            {
                DatabaseHelper.ToggleNoteFavorite(_activeNoteId.Value, _activeFavorite);
                _baseFav = _activeFavorite;
                _semuaCatatan = DatabaseHelper.GetNotes();
                SaringDaftarCatatanKiri(_activeNoteId);
            }
            else
            {
                TandaiDrafBerubah();
            }
        }

        private bool HasUnsavedChangesExceptFavorite() =>
            _isNewDraft ||
            !string.Equals(_activeJenis, _baseJenis, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(txtJudulCatatan.Text.Trim(), _baseJudul, StringComparison.Ordinal) ||
            !string.Equals(AmbilTeksEditorKanoni().Trim(), _baseIsi, StringComparison.Ordinal) ||
            !string.Equals(_docFormat.ToJson(), _baseFormatJson, StringComparison.Ordinal) ||
            !string.Equals(BuildSourcesSignature(_activeSources), _baseSourcesSig, StringComparison.Ordinal) ||
            !string.Equals(BuildTagsSignature(_activeTags), _baseTagsSig, StringComparison.Ordinal);

        private void TampilkanMenuKonversiJenis(Control anchor)
        {
            var menu = new ContextMenuStrip();
            foreach (string jenis in NoteTypes.Semua)
            {
                string target = jenis;
                var item = new ToolStripMenuItem(NoteTypes.LabelTampil(target))
                {
                    Checked = string.Equals(_activeJenis, target, StringComparison.OrdinalIgnoreCase)
                };
                item.Click += (s, e) => KonversiJenisCatatanAktif(target);
                menu.Items.Add(item);
            }
            menu.Show(anchor, new Point(0, anchor.Height + 2));
        }

        private void KonversiJenisCatatanAktif(string targetJenis)
        {
            string norm = NoteTypes.Normalize(targetJenis);
            if (string.Equals(_activeJenis, norm, StringComparison.OrdinalIgnoreCase)) return;

            // Jika konversi ke Referensi membutuhkan buku sumber, kumpulkan dahulu; Batal mengembalikan keadaan semula!
            List<NoteSource> nextSources = _activeSources.ToList();
            if (norm == NoteTypes.Referensi && nextSources.Count == 0)
            {
                if (DatabaseHelper.GetBooks(limit: 1).Count == 0)
                {
                    MessageBox.Show(FindForm(),
                        "Koleksi buku masih kosong. Tambahkan buku terlebih dahulu untuk mengubah catatan menjadi Referensi.",
                        "Konversi ke Referensi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                using var srcDlg = new FormSumberCatatan(nextSources, openDirectlyForAdd: true);
                if (srcDlg.ShowDialog(FindForm()) != DialogResult.OK || srcDlg.ResultSources.Count == 0)
                    return; // Batal: keadaan semula utuh
                nextSources = srcDlg.ResultSources;
            }

            if (norm != NoteTypes.Cepat && string.IsNullOrWhiteSpace(txtJudulCatatan.Text))
            {
                // Isi judul dari baris pertama secara otomatis agar konversi Cepat -> Ide/Referensi mulus
                string firstLine = NoteLinkHelper.DisplayPlainText(AmbilTeksEditorKanoni())
                    .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(l => l.Trim())
                    .FirstOrDefault(l => l.Length > 0) ?? "";
                if (firstLine.Length > 60) firstLine = firstLine[..60].Trim();
                txtJudulCatatan.Text = firstLine;
            }

            _activeJenis = norm;
            _activeSources = nextSources;
            SegarkanHeaderDanMetaEditor();
            TandaiDrafBerubah();

            // Bila catatan sudah tersimpan di DB, simpan konversi langsung dengan mempertahankan ID
            if (!_isNewDraft && _activeNoteId.HasValue && (!string.IsNullOrWhiteSpace(txtJudulCatatan.Text) || norm == NoteTypes.Cepat) && rtbIsi.TextLength > 0)
                SimpanCatatanAktif();
        }

        private void TampilkanMenuLainnya()
        {
            ctxLainnya.Items.Clear();

            ctxLainnya.Items.Add("Buat ide terkait...", null, (s, e) => BuatIdeTerkaitDariMenu());

            var subJenis = new ToolStripMenuItem("Ubah jenis catatan");
            foreach (string j in NoteTypes.Semua)
            {
                string target = j;
                var mi = new ToolStripMenuItem(NoteTypes.LabelTampil(target))
                {
                    Checked = string.Equals(_activeJenis, target, StringComparison.OrdinalIgnoreCase)
                };
                mi.Click += (s, e) => KonversiJenisCatatanAktif(target);
                subJenis.DropDownItems.Add(mi);
            }
            ctxLainnya.Items.Add(subJenis);

            var itemProyek = new ToolStripMenuItem("Tambahkan ke proyek...") { Enabled = !_isNewDraft && _activeNoteId.HasValue };
            itemProyek.Click += (s, e) =>
            {
                if (!_activeNoteId.HasValue) return;
                using var dlg = new FormPilihProyek(_activeNoteId.Value, string.IsNullOrWhiteSpace(txtJudulCatatan.Text) ? "Catatan" : txtJudulCatatan.Text);
                dlg.ShowDialog(FindForm());
            };
            ctxLainnya.Items.Add(itemProyek);

            var itemDup = new ToolStripMenuItem("Duplikat catatan") { Enabled = !_isNewDraft && _activeNoteId.HasValue };
            itemDup.Click += (s, e) =>
            {
                if (!_activeNoteId.HasValue || !ConfirmCanLeave()) return;
                int copyId = DatabaseHelper.DuplicateNote(_activeNoteId.Value);
                _pendingNoteId = copyId;
                MuatUlang();
            };
            ctxLainnya.Items.Add(itemDup);

            var itemExport = new ToolStripMenuItem("Ekspor ke Markdown (.md)...") { Enabled = !_isNewDraft && _activeNoteId.HasValue };
            itemExport.Click += (s, e) => EksporCatatanAktifKeMarkdown();
            ctxLainnya.Items.Add(itemExport);

            if (HasUnsavedChanges())
            {
                ctxLainnya.Items.Add(new ToolStripSeparator());
                ctxLainnya.Items.Add("Batalkan edit (kembali ke versi tersimpan)", null, (s, e) => BatalkanEditKeVersiTersimpan());
            }

            ctxLainnya.Items.Add(new ToolStripSeparator());
            var itemHapus = new ToolStripMenuItem("Hapus catatan...")
            {
                ForeColor = Theme.Danger,
                Enabled = !_isNewDraft && _activeNoteId.HasValue
            };
            itemHapus.Click += (s, e) => KonfirmasiDanHapusCatatanAktif();
            ctxLainnya.Items.Add(itemHapus);

            ctxLainnya.Show(btnLainnya, new Point(0, btnLainnya.Height + 2));
        }

        private void BuatIdeTerkaitDariMenu()
        {
            if (_isNewDraft || !_activeNoteId.HasValue)
            {
                if (!SimpanCatatanAktif()) return;
            }
            if (!ConfirmCanLeave() || !_activeNoteId.HasValue) return;

            int originId = _activeNoteId.Value;
            var origin = DatabaseHelper.GetNote(originId);
            if (origin == null) return;

            using var dlg = new FormBuatIdeTerkait(origin.JudulTampil);
            if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;

            if (dlg.SaveAsDraftOnly)
            {
                DatabaseHelper.SaveDraft(new NoteDraft
                {
                    DraftKey = "new",
                    Jenis = NoteTypes.Ide,
                    JudulCatatan = dlg.JudulIde,
                    IsiCatatan = dlg.IsiIde
                });
                PulihkanDrafKeEditor(DatabaseHelper.GetDraft("new")!);
                return;
            }

            int newIdeaId = DatabaseHelper.CreateLinkedIdeaFromNote(originId, dlg.JudulIde, dlg.IsiIde, appendLinkToOrigin: true);
            _riwayatLompat.Push(originId);
            _pendingNoteId = newIdeaId;
            MuatUlang();
        }

        private void BatalkanEditKeVersiTersimpan()
        {
            var jawab = MessageBox.Show(FindForm(),
                "Batalkan seluruh perubahan draf dan kembalikan ke versi terakhir yang tersimpan?",
                "Batalkan Edit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (jawab != DialogResult.Yes) return;

            HapusDrafAktif();
            _draftRestoredFromCrash = false;
            _lastSaveFailed = false;

            if (!_isNewDraft && _activeNoteId.HasValue)
            {
                var saved = DatabaseHelper.GetNote(_activeNoteId.Value);
                if (saved != null) { MuatCatatanKeEditor(saved, pertahankanModePratinjau: false); return; }
            }
            MulaiCatatanBaruInternal(NoteTypes.Ide, new List<NoteSource>());
        }

        private void EksporCatatanAktifKeMarkdown()
        {
            if (!_activeNoteId.HasValue) return;
            var n = DatabaseHelper.GetNote(_activeNoteId.Value);
            if (n == null) return;

            using var fbd = new FolderBrowserDialog { Description = "Pilih folder tujuan ekspor Markdown (.md)" };
            if (fbd.ShowDialog(FindForm()) != DialogResult.OK) return;

            var files = DatabaseHelper.ExportNotesToMarkdown(fbd.SelectedPath, new[] { n });
            MessageBox.Show(FindForm(), $"Catatan berhasil diekspor ke:\n{files.FirstOrDefault()}",
                "Ekspor Markdown", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void KonfirmasiDanHapusCatatanAktif()
        {
            if (_isNewDraft || !_activeNoteId.HasValue) return;
            int id = _activeNoteId.Value;
            var note = DatabaseHelper.GetNote(id);
            if (note == null) return;

            var (incoming, projects) = DatabaseHelper.GetNoteDeleteImpact(id);
            string detailDampak = $"• Ditautkan masuk (backlinks) dari: {incoming} catatan\n" +
                                  $"• Termasuk dalam kerangka: {projects} proyek\n\n" +
                                  "Penyebutan pada catatan lain akan diubah menjadi teks biasa (tanpa memindahkannya ke catatan lain yang berjudul sama).";

            var jawab = MessageBox.Show(FindForm(),
                $"Hapus catatan \"{note.JudulTampil}\"?\n\n{detailDampak}",
                "Konfirmasi Hapus Catatan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (jawab != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.DeleteNote(id);
                _activeNoteId = null;
                _riwayatLompat.Clear();
                MuatUlang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(FindForm(), "Gagal menghapus catatan:\n" + ex.Message,
                    "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LompatKeCatatan(int targetNoteId)
        {
            var target = _semuaCatatan.FirstOrDefault(n => n.Id == targetNoteId) ?? DatabaseHelper.GetNote(targetNoteId);
            if (target == null) return;
            if (!ConfirmCanLeave()) return;

            if (!_isNewDraft && _activeNoteId.HasValue && _activeNoteId.Value != targetNoteId)
                _riwayatLompat.Push(_activeNoteId.Value);

            if (!_catatanTampil.Any(n => n.Id == targetNoteId))
                ResetSemuaFilterDaftar();

            MuatCatatanKeEditor(target, pertahankanModePratinjau: _previewMode);
        }

        private void KembaliKeCatatanSebelumnya()
        {
            if (!ConfirmCanLeave()) return;
            while (_riwayatLompat.Count > 0)
            {
                int prevId = _riwayatLompat.Pop();
                var prev = DatabaseHelper.GetNote(prevId);
                if (prev != null)
                {
                    MuatCatatanKeEditor(prev, pertahankanModePratinjau: _previewMode);
                    return;
                }
            }
            btnKembaliCatatan.Visible = false;
        }

        private static string Potong(string? s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string t = s.Trim();
            return t.Length <= max ? t : t[..(max - 1)] + "…";
        }

        // ==================== 14. KONTROL PIL RELASI & TAG GDI+ ====================

        private sealed class RelationPill : Control
        {
            private readonly IconKind _icon;
            private readonly bool _showClose;
            private readonly Color _bg;
            private readonly Color _fg;
            private bool _hover;

            public event Action? PillClicked;
            public event Action? RemoveClicked;

            public RelationPill(string text, IconKind icon, bool showClose, Color bg, Color fg)
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                Text = text;
                Font = Theme.SmallBold;
                _icon = icon;
                _showClose = showClose;
                _bg = bg;
                _fg = fg;
                Cursor = Cursors.Hand;
                Margin = new Padding(0, 2, 6, 3);
                RecalcSize();
            }

            private void RecalcSize()
            {
                Size sz = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                int w = sz.Width + Theme.S(this, 18)
                      + (_icon != IconKind.None ? Theme.S(this, 16) : 0)
                      + (_showClose ? Theme.S(this, 16) : 0);
                Width = Math.Min(Theme.S(this, 270), w);
                Height = Math.Max(Theme.S(this, 26), sz.Height + Theme.S(this, 8));
            }

            protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnMouseClick(MouseEventArgs e)
            {
                base.OnMouseClick(e);
                if (e.Button != MouseButtons.Left) return;
                if (_showClose && e.X >= Width - Theme.S(this, 22))
                    RemoveClicked?.Invoke();
                else
                    PillClicked?.Invoke();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Theme.ParentColor(this));
                if (Width < 4 || Height < 4) return;

                Color fill = _hover ? Theme.SelectedSoft : _bg;
                var r = new Rectangle(0, 0, Width - 1, Height - 1);
                using var path = Theme.RoundRect(r, Theme.S(this, 8));
                using (var b = new SolidBrush(fill)) g.FillPath(b, path);
                using (var p = new Pen(Color.FromArgb(95, _fg))) g.DrawPath(p, path);

                int pad = Theme.S(this, 8);
                int left = pad;
                int right = Width - pad;

                if (_icon != IconKind.None)
                {
                    int isz = Theme.S(this, 12);
                    UiIcons.Draw(g, _icon, new Rectangle(left, (Height - isz) / 2, isz, isz), _fg, 1.6f);
                    left += isz + Theme.S(this, 5);
                }

                if (_showClose)
                {
                    int csz = Theme.S(this, 9);
                    UiIcons.Draw(g, IconKind.Close, new Rectangle(right - csz, (Height - csz) / 2, csz, csz), _fg, 1.6f);
                    right -= csz + Theme.S(this, 5);
                }

                TextRenderer.DrawText(g, Text, Font, new Rectangle(left, 0, Math.Max(6, right - left), Height), _fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
        }
    }
}
