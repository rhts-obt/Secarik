// ============================================================================
// FILE        : FormZettelkastenDialogs.cs
// PERAN       : Kumpulan dialog modal V3 yang ringan, responsif, dan ramah keyboard
//               sesuai Secarik-Preview-V3.html, UI_DESIGN.md, dan ZETTELKASTEN.md:
//               1. PdfPageHelper       : Deteksi jumlah halaman PDF lokal secara ringan
//               2. FormCatatCepat      : Tangkap ide cepat ke Kotak Masuk (Ctrl+N)
//               3. FormCatatanBaru     : Pilihan memulai Ide, Referensi, atau Cepat
//               4. FormSumberCatatan   : Multi-sumber buku, nomor halaman PDF (>=1),
//                                        kutipan, buka pembaca, & Hubungkan Ulang
//               5. FormBuatIdeTerkait  : Kembangkan Ide baru B dari A (A -> B saja)
//               6. FormPilihProyek     : Tambahkan catatan aktif ke satu/lebih Proyek
// ============================================================================

using System.Text;
using System.Text.RegularExpressions;

namespace AppPerpustakaan
{
    // ==================== 1. DETEKSI HALAMAN PDF LOKAL RINGAN (CR-018) ====================

    public static class PdfPageHelper
    {
        private static readonly Regex PagesCountRegex =
            new(@"/Type\s*/Pages\b[^>]*?/Count\s+(\d+)|/Count\s+(\d+)[^>]*?/Type\s*/Pages\b",
                RegexOptions.Compiled | RegexOptions.Singleline);

        /// <summary>
        /// Mencoba membaca jumlah halaman dokumen PDF secara lokal tanpa pustaka eksternal.
        /// Mengembalikan null jika struktur PDF terkompresi (object stream) sehingga batas atas tidak dipaksakan.
        /// </summary>
        /// <summary>
        /// Validasi tunggal nomor halaman PDF (ZETTELKASTEN.md §5): kosong diizinkan, harus bilangan bulat >= 1,
        /// dan tidak boleh melebihi jumlah halaman bila jumlah tersebut diketahui.
        /// Mengembalikan null bila valid, atau pesan kesalahan berbahasa Indonesia.
        /// </summary>
        public static string? ValidatePageNumber(string? raw, int? maxPages, out int? page)
        {
            page = null;
            string t = (raw ?? "").Trim();
            if (t.Length == 0) return null;
            if (!int.TryParse(t, out int p) || p < 1)
                return "Nomor halaman PDF harus berupa bilangan bulat mulai dari 1.";
            if (maxPages.HasValue && p > maxPages.Value)
                return $"Nomor halaman ({p}) melebihi jumlah halaman dokumen PDF ini ({maxPages.Value} halaman).";
            page = p;
            return null;
        }

        public static int? TryGetPageCount(string? pdfPath)
        {
            if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath)) return null;
            try
            {
                var fi = new FileInfo(pdfPath);
                if (fi.Length < 32 || fi.Length > 80 * 1024 * 1024) return null;

                byte[] bytes = File.ReadAllBytes(pdfPath);
                string content = Encoding.Latin1.GetString(bytes);
                int maxCount = 0;
                foreach (Match m in PagesCountRegex.Matches(content))
                {
                    string numStr = m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value;
                    if (int.TryParse(numStr, out int c) && c > maxCount)
                        maxCount = c;
                }
                return maxCount > 0 ? maxCount : null;
            }
            catch
            {
                return null;
            }
        }
    }

    // ==================== 2. DIALOG CATAT CEPAT (CTRL+N / KOTAK MASUK) ====================

    /// <summary>Dialog tangkap ide cepat ke Kotak Masuk tanpa wajib judul maupun buku (CR-011).</summary>
    public sealed class FormCatatCepat : Form
    {
        public int? CreatedNoteId { get; private set; }

        private readonly InputBox txtJudul = new() { PlaceholderText = "Judul singkat (opsional — baris pertama dipakai bila kosong)" };
        private readonly InputBox txtIsi = new() { Multiline = true, PlaceholderText = "Apa yang sedang kamu pikirkan? Ketik [[Judul]] bila ingin langsung menautkan ide..." };
        private readonly InputBox txtTags = new() { PlaceholderText = "Tag opsional (pisahkan dengan koma, contoh: riset, ide)" };

        public FormCatatCepat()
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Surface;
            Text = "Catat Cepat";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            KeyPreview = true;
            ClientSize = new Size(Theme.S(this, 500), Theme.S(this, 410));

            int pad = Theme.S(this, 24);
            int w = ClientSize.Width - pad * 2;

            var lblTitle = new Label
            {
                Text = "Catat Cepat",
                Font = Theme.DialogHeading,
                ForeColor = Theme.Primary,
                Location = new Point(pad, Theme.S(this, 18)),
                Size = new Size(w, Theme.S(this, 34)),
                UseMnemonic = false
            };

            var lblSub = new Label
            {
                Text = "Tangkap idemu sekarang. Kamu bisa mengolahnya nanti di Kotak Masuk.",
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                Location = new Point(pad, Theme.S(this, 54)),
                Size = new Size(w, Theme.S(this, 22)),
                UseMnemonic = false
            };

            txtJudul.SetBounds(pad, Theme.S(this, 86), w, Theme.S(this, 40));
            txtIsi.SetBounds(pad, Theme.S(this, 136), w, Theme.S(this, 146));
            txtTags.SetBounds(pad, Theme.S(this, 292), w, Theme.S(this, 40));

            var btnBatal = new RoundedButton
            {
                Text = "Batal",
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 102), Theme.S(this, 40)),
                Location = new Point(ClientSize.Width - pad - Theme.S(this, 266), Theme.S(this, 348)),
                DialogResult = DialogResult.Cancel
            };

            var btnSimpan = new RoundedButton
            {
                Text = "Simpan catatan",
                Icon = IconKind.SaveFloppy,
                Variant = ButtonVariant.Primary,
                Size = new Size(Theme.S(this, 154), Theme.S(this, 40)),
                Location = new Point(ClientSize.Width - pad - Theme.S(this, 154), Theme.S(this, 348))
            };
            btnSimpan.Click += (s, e) => Simpan();

            CancelButton = btnBatal;
            KeyDown += (s, e) =>
            {
                if (e.Control && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.S))
                {
                    e.SuppressKeyPress = true;
                    Simpan();
                }
            };

            Controls.AddRange(new Control[] { lblTitle, lblSub, txtJudul, txtIsi, txtTags, btnBatal, btnSimpan });
            Shown += (s, e) => txtIsi.FocusInput();
        }

        private void Simpan()
        {
            string isi = txtIsi.Text.Trim();
            if (isi.Length == 0)
            {
                MessageBox.Show(this, "Tuliskan isi catatan terlebih dahulu (tidak boleh hanya berisi spasi).",
                    "Catat Cepat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIsi.FocusInput();
                return;
            }

            var tags = txtTags.Text
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            try
            {
                var note = new Note
                {
                    Jenis = NoteTypes.Cepat,
                    JudulCatatan = txtJudul.Text.Trim(),
                    IsiCatatan = isi
                };
                CreatedNoteId = DatabaseHelper.SaveNoteV3(note, new List<NoteSource>(), tags, null);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Catatan belum dapat disimpan ke basis data. Teks Anda tetap aman di jendela ini.\n\nDetail: " + ex.Message,
                    "Gagal Menyimpan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // ==================== 3. DIALOG PILIHAN CATATAN BARU (V3) ====================

    public enum NewNoteStartChoice
    {
        None,
        IdePermanen,
        ReferensiBuku,
        CatatanCepat,
        TambahBukuKoleksi
    }

    /// <summary>Dialog "Catatan baru" dengan 3 pilihan alur Zettelkasten sesuai Secarik-Preview-V3.html.</summary>
    public sealed class FormCatatanBaru : Form
    {
        public NewNoteStartChoice Choice { get; private set; } = NewNoteStartChoice.None;

        public FormCatatanBaru(bool koleksiKosong)
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Surface;
            Text = "Catatan baru";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(Theme.S(this, 460), Theme.S(this, koleksiKosong ? 372 : 326));

            int pad = Theme.S(this, 24);
            int w = ClientSize.Width - pad * 2;

            var lblTitle = new Label
            {
                Text = "Catatan baru",
                Font = Theme.DialogHeading,
                ForeColor = Theme.Primary,
                Location = new Point(pad, Theme.S(this, 18)),
                Size = new Size(w, Theme.S(this, 34))
            };
            var lblSub = new Label
            {
                Text = "Pilih cara memulai catatan.",
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                Location = new Point(pad, Theme.S(this, 52)),
                Size = new Size(w, Theme.S(this, 20))
            };

            int y = Theme.S(this, 82);
            var btnIde = BuildChoiceButton(pad, y, w, IconKind.EditPencil, "Ide permanen", "Mandiri — tulis gagasan tanpa wajib buku", Theme.TypeIde);
            btnIde.Click += (s, e) => { Choice = NewNoteStartChoice.IdePermanen; DialogResult = DialogResult.OK; Close(); };
            y += Theme.S(this, 62);

            var btnRef = BuildChoiceButton(pad, y, w, IconKind.OpenBook, "Catatan referensi",
                koleksiKosong ? "Koleksi masih kosong — tambah buku dahulu" : "Dari buku — catat sumber, halaman & kutipan",
                Theme.TypeReferensi);
            btnRef.Click += (s, e) =>
            {
                if (koleksiKosong)
                {
                    var res = MessageBox.Show(this,
                        "Koleksi buku masih kosong. Catatan Referensi memerlukan sedikitnya satu buku sumber.\n\nApakah Anda ingin menambahkan buku PDF sekarang?",
                        "Koleksi Buku Kosong", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (res == DialogResult.Yes)
                    {
                        Choice = NewNoteStartChoice.TambahBukuKoleksi;
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    return;
                }
                Choice = NewNoteStartChoice.ReferensiBuku;
                DialogResult = DialogResult.OK;
                Close();
            };
            y += Theme.S(this, 62);

            var btnCepat = BuildChoiceButton(pad, y, w, IconKind.Inbox, "Catatan cepat", "Kotak Masuk — tangkap kilat tanpa perlu judul", Theme.TypeCepat);
            btnCepat.Click += (s, e) => { Choice = NewNoteStartChoice.CatatanCepat; DialogResult = DialogResult.OK; Close(); };
            y += Theme.S(this, 66);

            var btnBatal = new RoundedButton
            {
                Text = "Batal",
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 96), Theme.S(this, 36)),
                Location = new Point(ClientSize.Width - pad - Theme.S(this, 96), ClientSize.Height - Theme.S(this, 52)),
                DialogResult = DialogResult.Cancel
            };
            CancelButton = btnBatal;
            AcceptButton = btnIde;

            Controls.AddRange(new Control[] { lblTitle, lblSub, btnIde, btnRef, btnCepat, btnBatal });
        }

        private RoundedButton BuildChoiceButton(int x, int y, int w, IconKind icon, string title, string subtitle, Color accent)
        {
            var btn = new RoundedButton
            {
                Text = $"{title}   ·   {subtitle}",
                Icon = icon,
                Variant = ButtonVariant.Secondary,
                Location = new Point(x, y),
                Size = new Size(w, Theme.S(this, 52)),
                AccessibleName = title
            };
            return btn;
        }
    }

    // ==================== 4. DIALOG KELOLA MULTI-SUMBER, HALAMAN PDF & RELINK ====================

    /// <summary>
    /// Dialog pengelolaan daftar rujukan buku (NoteSources) pada sebuah catatan (CR-010, CR-012, CR-018, CR-019):
    /// - Mendukung banyak buku atau banyak halaman berbeda dari buku yang sama.
    /// - Memvalidasi nomor halaman PDF mulai dari 1 (dan menolak halaman di atas total halaman PDF bila diketahui).
    /// - Menyediakan tindakan Buka PDF, Pilih Ulang File (bila PDF pindah), dan Hubungkan Ulang (bila buku Di luar koleksi).
    /// </summary>
    public sealed class FormSumberCatatan : Form
    {
        public List<NoteSource> ResultSources { get; private set; }

        private readonly List<NoteSource> _working;
        private readonly List<Ebook> _allBooks;

        private readonly ListBox lstSources = new() { BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawFixed, IntegralHeight = false };
        private readonly InputCombo cmbBook = new();
        private readonly InputBox txtHalaman = new() { PlaceholderText = "Contoh: 42 (opsional)" };
        private readonly InputBox txtKutipan = new() { PlaceholderText = "Kutipan atau catatan halaman (opsional)" };
        private readonly RoundedButton btnBukaPdf = new() { Text = "Buka PDF", Icon = IconKind.OpenBook, Variant = ButtonVariant.Secondary };
        private readonly RoundedButton btnRelink = new() { Text = "Hubungkan ulang", Icon = IconKind.Link, Variant = ButtonVariant.Secondary };
        private readonly RoundedButton btnHapusSumber = new() { Text = "Lepas sumber", Icon = IconKind.Trash, Variant = ButtonVariant.Danger };

        public FormSumberCatatan(IEnumerable<NoteSource> currentSources, bool openDirectlyForAdd = false)
        {
            _working = currentSources.Select(CloneSource).ToList();
            ResultSources = _working.Select(CloneSource).ToList();
            _allBooks = DatabaseHelper.GetBooks();

            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Surface;
            Text = "Sumber bacaan & halaman PDF";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(Theme.S(this, 590), Theme.S(this, 515));

            int pad = Theme.S(this, 24);
            int w = ClientSize.Width - pad * 2;

            var lblTitle = new Label
            {
                Text = "Sumber bacaan catatan",
                Font = Theme.DialogHeading,
                ForeColor = Theme.Primary,
                Location = new Point(pad, Theme.S(this, 16)),
                Size = new Size(w, Theme.S(this, 34))
            };
            var lblSub = new Label
            {
                Text = "Satu catatan dapat merujuk beberapa buku atau beberapa halaman berbeda beserta kutipannya.",
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                Location = new Point(pad, Theme.S(this, 50)),
                Size = new Size(w, Theme.S(this, 20))
            };

            var pnlListWrap = new RoundedPanel
            {
                Location = new Point(pad, Theme.S(this, 78)),
                Size = new Size(w, Theme.S(this, 168)),
                Padding = new Padding(Theme.S(this, 8)),
                FillColor = Theme.Canvas,
                Radius = 12
            };
            lstSources.BackColor = Theme.Canvas;
            lstSources.Dock = DockStyle.Fill;
            lstSources.ItemHeight = Theme.S(this, 48);
            lstSources.DrawItem += DrawSourceItem;
            lstSources.SelectedIndexChanged += (s, e) => SyncActionButtons();
            pnlListWrap.Controls.Add(lstSources);

            int actY = Theme.S(this, 254);
            btnBukaPdf.SetBounds(pad, actY, Theme.S(this, 128), Theme.S(this, 34));
            btnBukaPdf.Click += (s, e) => BukaPdfTerpilih();

            btnRelink.SetBounds(pad + Theme.S(this, 136), actY, Theme.S(this, 170), Theme.S(this, 34));
            btnRelink.Click += (s, e) => HubungkanUlangTerpilih();

            btnHapusSumber.SetBounds(ClientSize.Width - pad - Theme.S(this, 142), actY, Theme.S(this, 142), Theme.S(this, 34));
            btnHapusSumber.Click += (s, e) => LepasSumberTerpilih();

            // Form tambah rujukan baru
            int addY = Theme.S(this, 302);
            var lblTambah = new Label
            {
                Text = "Tambah rujukan buku / halaman",
                Font = Theme.SmallBold,
                ForeColor = Theme.Ink,
                Location = new Point(pad, addY),
                Size = new Size(w, Theme.S(this, 20))
            };

            foreach (var b in _allBooks)
                cmbBook.Items.Add(new BookComboEntry(b));
            if (cmbBook.Items.Count > 0) cmbBook.SelectedIndex = 0;

            int bookW = w - Theme.S(this, 152);
            cmbBook.SetBounds(pad, addY + Theme.S(this, 24), bookW, Theme.S(this, 40));
            txtHalaman.SetBounds(pad + bookW + Theme.S(this, 12), addY + Theme.S(this, 24), Theme.S(this, 140), Theme.S(this, 40));

            int qW = w - Theme.S(this, 146);
            txtKutipan.SetBounds(pad, addY + Theme.S(this, 74), qW, Theme.S(this, 40));

            var btnTambah = new RoundedButton
            {
                Text = "Tambah sumber",
                Icon = IconKind.Plus,
                Variant = ButtonVariant.Secondary,
                Location = new Point(pad + qW + Theme.S(this, 10), addY + Theme.S(this, 74)),
                Size = new Size(Theme.S(this, 136), Theme.S(this, 40))
            };
            btnTambah.Click += (s, e) => TambahSumber();

            // Footer
            var btnBatal = new RoundedButton
            {
                Text = "Batal",
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 100), Theme.S(this, 40)),
                Location = new Point(ClientSize.Width - pad - Theme.S(this, 250), Theme.S(this, 458)),
                DialogResult = DialogResult.Cancel
            };
            var btnSelesai = new RoundedButton
            {
                Text = "Terapkan sumber",
                Icon = IconKind.Check,
                Variant = ButtonVariant.Primary,
                Size = new Size(Theme.S(this, 140), Theme.S(this, 40)),
                Location = new Point(ClientSize.Width - pad - Theme.S(this, 140), Theme.S(this, 458))
            };
            btnSelesai.Click += (s, e) =>
            {
                // Bila pengguna sudah memilih buku di dropdown dan daftar masih kosong saat mode tambah cepat, bantu tambahkan
                if (openDirectlyForAdd && _working.Count == 0 && cmbBook.SelectedItem is BookComboEntry)
                {
                    if (!TambahSumber()) return;
                }
                ResultSources = _working.Select(CloneSource).ToList();
                DialogResult = DialogResult.OK;
                Close();
            };

            CancelButton = btnBatal;
            Controls.AddRange(new Control[]
            {
                lblTitle, lblSub, pnlListWrap, btnBukaPdf, btnRelink, btnHapusSumber,
                lblTambah, cmbBook, txtHalaman, txtKutipan, btnTambah, btnBatal, btnSelesai
            });

            SegarkanList();
        }

        private sealed class BookComboEntry
        {
            public Ebook Book { get; }
            public BookComboEntry(Ebook b) => Book = b;
            public override string ToString() => string.IsNullOrWhiteSpace(Book.Penulis) ? Book.Judul : $"{Book.Judul} — {Book.Penulis}";
        }

        private static NoteSource CloneSource(NoteSource s) => new()
        {
            Id = s.Id,
            NoteId = s.NoteId,
            EbookId = s.EbookId,
            JudulBukuSnapshot = s.JudulBukuSnapshot,
            PenulisSnapshot = s.PenulisSnapshot,
            KategoriSnapshot = s.KategoriSnapshot,
            FilePathSnapshot = s.FilePathSnapshot,
            Halaman = s.Halaman,
            Kutipan = s.Kutipan,
            Urutan = s.Urutan,
            JudulBukuAktif = s.JudulBukuAktif,
            PenulisAktif = s.PenulisAktif,
            KategoriAktif = s.KategoriAktif,
            FilePathAktif = s.FilePathAktif
        };

        private void SegarkanList()
        {
            lstSources.BeginUpdate();
            lstSources.Items.Clear();
            foreach (var s in _working) lstSources.Items.Add(s);
            lstSources.EndUpdate();
            if (lstSources.Items.Count > 0 && lstSources.SelectedIndex < 0)
                lstSources.SelectedIndex = 0;
            SyncActionButtons();
        }

        private void SyncActionButtons()
        {
            var sel = lstSources.SelectedItem as NoteSource;
            btnBukaPdf.Enabled = sel != null;
            btnHapusSumber.Enabled = sel != null;
            btnRelink.Enabled = sel != null && sel.IsOutOfCollection && _allBooks.Count > 0;
        }

        private void DrawSourceItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstSources.Items.Count) return;
            if (lstSources.Items[e.Index] is not NoteSource s) return;

            var g = e.Graphics;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var bg = new SolidBrush(selected ? Theme.SelectedSoft : Theme.Surface))
                g.FillRectangle(bg, e.Bounds);

            int cw = Theme.S(this, 24), ch = Theme.S(this, 34);
            var cr = new Rectangle(e.Bounds.X + Theme.S(this, 8), e.Bounds.Y + (e.Bounds.Height - ch) / 2, cw, ch);
            BookCoverRenderer.DrawCover(g, cr, s.JudulBukuTampil, s.PenulisTampil);

            string title = s.JudulBukuTampil;
            if (s.Halaman.HasValue) title += $"   ·   Hlm. {s.Halaman.Value}";
            if (s.IsOutOfCollection) title += "   [Di luar koleksi]";

            string sub = string.IsNullOrWhiteSpace(s.Kutipan)
                ? (string.IsNullOrWhiteSpace(s.PenulisTampil) ? "Tanpa kutipan halaman" : s.PenulisTampil)
                : $"\"{s.Kutipan}\"";

            int tx = cr.Right + Theme.S(this, 10);
            int tw = Math.Max(40, e.Bounds.Right - tx - Theme.S(this, 10));
            const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                       TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

            TextRenderer.DrawText(g, title, Theme.BodyMedium,
                new Rectangle(tx, e.Bounds.Y + Theme.S(this, 5), tw, Theme.S(this, 20)),
                s.IsOutOfCollection ? Theme.Accent : Theme.Ink, tf);
            TextRenderer.DrawText(g, sub, Theme.Small,
                new Rectangle(tx, e.Bounds.Y + Theme.S(this, 24), tw, Theme.S(this, 18)),
                Theme.Muted, tf);
        }

        private bool TambahSumber()
        {
            if (cmbBook.SelectedItem is not BookComboEntry entry)
            {
                MessageBox.Show(this, "Belum ada buku di koleksi yang dapat dipilih.", "Sumber", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string? errHal = PdfPageHelper.ValidatePageNumber(
                txtHalaman.Text, PdfPageHelper.TryGetPageCount(entry.Book.FilePath), out int? halaman);
            if (errHal != null)
            {
                MessageBox.Show(this, errHal, "Nomor Halaman Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHalaman.FocusInput();
                return false;
            }

            string kutipan = txtKutipan.Text.Trim();
            bool duplikatPersis = _working.Any(x =>
                x.EbookId == entry.Book.Id &&
                x.Halaman == halaman &&
                string.Equals(x.Kutipan.Trim(), kutipan, StringComparison.OrdinalIgnoreCase));

            if (duplikatPersis)
            {
                MessageBox.Show(this, "Rujukan buku dengan nomor halaman dan kutipan yang sama persis sudah ada di daftar.",
                    "Sumber Sudah Ada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            _working.Add(new NoteSource
            {
                EbookId = entry.Book.Id,
                JudulBukuSnapshot = entry.Book.Judul,
                PenulisSnapshot = entry.Book.Penulis,
                KategoriSnapshot = entry.Book.Kategori,
                FilePathSnapshot = entry.Book.FilePath,
                JudulBukuAktif = entry.Book.Judul,
                PenulisAktif = entry.Book.Penulis,
                KategoriAktif = entry.Book.Kategori,
                FilePathAktif = entry.Book.FilePath,
                Halaman = halaman,
                Kutipan = kutipan,
                Urutan = _working.Count
            });

            txtHalaman.Clear();
            txtKutipan.Clear();
            SegarkanList();
            lstSources.SelectedIndex = _working.Count - 1;
            return true;
        }

        private void LepasSumberTerpilih()
        {
            int idx = lstSources.SelectedIndex;
            if (idx < 0 || idx >= _working.Count) return;
            _working.RemoveAt(idx);
            SegarkanList();
        }

        private void HubungkanUlangTerpilih()
        {
            if (lstSources.SelectedItem is not NoteSource sel || !sel.IsOutOfCollection) return;
            if (cmbBook.SelectedItem is not BookComboEntry entry)
            {
                MessageBox.Show(this, "Pilih buku tujuan pada kotak pilihan buku di bawah terlebih dahulu.",
                    "Hubungkan Ulang", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var b = entry.Book;
            if (sel.Id > 0)
                DatabaseHelper.RelinkNoteSource(sel.Id, b.Id);

            sel.EbookId = b.Id;
            sel.JudulBukuSnapshot = b.Judul;
            sel.PenulisSnapshot = b.Penulis;
            sel.KategoriSnapshot = b.Kategori;
            sel.FilePathSnapshot = b.FilePath;
            sel.JudulBukuAktif = b.Judul;
            sel.PenulisAktif = b.Penulis;
            sel.KategoriAktif = b.Kategori;
            sel.FilePathAktif = b.FilePath;
            SegarkanList();
        }

        private void BukaPdfTerpilih()
        {
            if (lstSources.SelectedItem is not NoteSource sel) return;
            if (sel.IsOutOfCollection)
            {
                MessageBox.Show(this,
                    $"Buku \"{sel.JudulBukuTampil}\" saat ini berstatus Di luar koleksi (telah dihapus dari katalog).\n\nPilih buku pengganti di dropdown bawah lalu klik 'Hubungkan ulang' untuk menyambungkannya kembali.",
                    "Sumber Di Luar Koleksi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var book = DatabaseHelper.GetBook(sel.EbookId!.Value);
            if (book == null) return;

            if (string.IsNullOrWhiteSpace(book.FilePath) || !File.Exists(book.FilePath))
            {
                var jawab = MessageBox.Show(this,
                    $"Berkas PDF untuk \"{book.Judul}\" tidak ditemukan di lokasi:\n{book.FilePath}\n\nApakah Anda ingin memilih ulang lokasi berkas PDF tersebut sekarang?",
                    "Berkas PDF Berpindah / Hilang", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (jawab == DialogResult.Yes)
                {
                    using var ofd = new OpenFileDialog { Filter = "PDF Files (*.pdf)|*.pdf", Title = "Pilih Ulang Berkas PDF" };
                    if (ofd.ShowDialog(this) == DialogResult.OK)
                    {
                        book.FilePath = ofd.FileName;
                        DatabaseHelper.UpdateBook(book);
                        sel.FilePathAktif = book.FilePath;
                        sel.FilePathSnapshot = book.FilePath;
                    }
                    else return;
                }
                else return;
            }

            BukuActionHelper.BukaPembacaPdf(this, book.Id, sel.Halaman);
        }
    }

    // ==================== 5. DIALOG BUAT IDE TERKAIT (ZETTELKASTEN.md §2) ====================

    /// <summary>Membuat catatan Ide permanen baru (B) dari catatan aktif (A) dengan hubungan searah A -> B.</summary>
    public sealed class FormBuatIdeTerkait : Form
    {
        public string JudulIde => txtJudul.Text.Trim();
        public string IsiIde => txtIsi.Text.Trim();
        public bool SaveAsDraftOnly { get; private set; }

        private readonly InputBox txtJudul = new() { PlaceholderText = "Judul ide dengan kalimat sendiri" };
        private readonly InputBox txtIsi = new() { Multiline = true, PlaceholderText = "Jelaskan gagasan ini dengan bahasamu sendiri..." };

        public FormBuatIdeTerkait(string judulAsal, string initialTitle = "")
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Surface;
            Text = "Buat ide terkait";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(Theme.S(this, 510), Theme.S(this, 376));

            int pad = Theme.S(this, 24);
            int w = ClientSize.Width - pad * 2;

            var lblTitle = new Label
            {
                Text = "Buat ide terkait",
                Font = Theme.DialogHeading,
                ForeColor = Theme.Primary,
                Location = new Point(pad, Theme.S(this, 16)),
                Size = new Size(w, Theme.S(this, 34))
            };
            var lblSub = new Label
            {
                Text = $"Dikembangkan dari: {judulAsal} (menciptakan tautan keluar menuju ide baru ini).",
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoEllipsis = true,
                UseMnemonic = false,
                Location = new Point(pad, Theme.S(this, 50)),
                Size = new Size(w, Theme.S(this, 22))
            };

            txtJudul.Text = initialTitle;
            txtJudul.SetBounds(pad, Theme.S(this, 82), w, Theme.S(this, 40));
            txtIsi.SetBounds(pad, Theme.S(this, 132), w, Theme.S(this, 166));

            var btnBatal = new RoundedButton
            {
                Text = "Batal",
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 88), Theme.S(this, 40)),
                Location = new Point(pad, Theme.S(this, 316)),
                DialogResult = DialogResult.Cancel
            };

            var btnDraf = new RoundedButton
            {
                Text = "Simpan sbg draf",
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 146), Theme.S(this, 40)),
                Location = new Point(ClientSize.Width - pad - Theme.S(this, 306), Theme.S(this, 316))
            };
            btnDraf.Click += (s, e) =>
            {
                SaveAsDraftOnly = true;
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnSimpan = new RoundedButton
            {
                Text = "Buat & tautkan",
                Icon = IconKind.Link,
                Variant = ButtonVariant.Primary,
                Size = new Size(Theme.S(this, 150), Theme.S(this, 40)),
                Location = new Point(ClientSize.Width - pad - Theme.S(this, 150), Theme.S(this, 316))
            };
            btnSimpan.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(JudulIde) || string.IsNullOrWhiteSpace(IsiIde))
                {
                    MessageBox.Show(this,
                        "Ide permanen membutuhkan judul dan isi penjelasan.\nJika belum lengkap, klik 'Simpan sbg draf'.",
                        "Data Belum Lengkap", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                SaveAsDraftOnly = false;
                DialogResult = DialogResult.OK;
                Close();
            };

            CancelButton = btnBatal;
            Controls.AddRange(new Control[] { lblTitle, lblSub, txtJudul, txtIsi, btnBatal, btnDraf, btnSimpan });
            Shown += (s, e) => { if (string.IsNullOrWhiteSpace(txtJudul.Text)) txtJudul.FocusInput(); else txtIsi.FocusInput(); };
        }
    }

    // ==================== 6. DIALOG TAMBAHKAN CATATAN KE PROYEK (CR-021) ====================

    public sealed class FormPilihProyek : Form
    {
        private readonly int _noteId;
        private readonly ListBox lstProjects = new() { BorderStyle = BorderStyle.None, IntegralHeight = false };
        private readonly InputBox txtProyekBaru = new() { PlaceholderText = "Atau ketik nama proyek baru..." };

        public FormPilihProyek(int noteId, string judulCatatan)
        {
            _noteId = noteId;
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Body;
            BackColor = Theme.Surface;
            Text = "Tambahkan ke proyek";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(Theme.S(this, 450), Theme.S(this, 380));

            int pad = Theme.S(this, 24);
            int w = ClientSize.Width - pad * 2;

            var lblTitle = new Label
            {
                Text = "Tambahkan ke proyek",
                Font = Theme.DialogHeading,
                ForeColor = Theme.Primary,
                Location = new Point(pad, Theme.S(this, 16)),
                Size = new Size(w, Theme.S(this, 34))
            };
            var lblSub = new Label
            {
                Text = $"Catatan: {judulCatatan}",
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                AutoEllipsis = true,
                UseMnemonic = false,
                Location = new Point(pad, Theme.S(this, 50)),
                Size = new Size(w, Theme.S(this, 20))
            };

            var pnlList = new RoundedPanel
            {
                Location = new Point(pad, Theme.S(this, 78)),
                Size = new Size(w, Theme.S(this, 174)),
                Padding = new Padding(Theme.S(this, 10)),
                FillColor = Theme.Canvas,
                Radius = 12
            };
            lstProjects.BackColor = Theme.Canvas;
            lstProjects.Dock = DockStyle.Fill;
            lstProjects.Font = Theme.Body;
            pnlList.Controls.Add(lstProjects);

            txtProyekBaru.SetBounds(pad, Theme.S(this, 264), w - Theme.S(this, 114), Theme.S(this, 40));
            var btnBuat = new RoundedButton
            {
                Text = "Buat",
                Icon = IconKind.Plus,
                Variant = ButtonVariant.Secondary,
                Location = new Point(pad + w - Theme.S(this, 104), Theme.S(this, 264)),
                Size = new Size(Theme.S(this, 104), Theme.S(this, 40))
            };
            btnBuat.Click += (s, e) =>
            {
                string nama = txtProyekBaru.Text.Trim();
                if (string.IsNullOrEmpty(nama)) return;
                int pid = DatabaseHelper.CreateProject(nama);
                txtProyekBaru.Clear();
                MuatProyek(pid);
            };

            var btnBatal = new RoundedButton
            {
                Text = "Tutup",
                Variant = ButtonVariant.Secondary,
                Location = new Point(ClientSize.Width - pad - Theme.S(this, 250), Theme.S(this, 322)),
                Size = new Size(Theme.S(this, 96), Theme.S(this, 40)),
                DialogResult = DialogResult.Cancel
            };
            var btnTambah = new RoundedButton
            {
                Text = "Tambahkan",
                Icon = IconKind.Folder,
                Variant = ButtonVariant.Primary,
                Location = new Point(ClientSize.Width - pad - Theme.S(this, 144), Theme.S(this, 322)),
                Size = new Size(Theme.S(this, 144), Theme.S(this, 40))
            };
            btnTambah.Click += (s, e) =>
            {
                if (lstProjects.SelectedItem is ProjectEntry pe)
                {
                    DatabaseHelper.AddNoteToProject(pe.Proj.Id, _noteId);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };

            CancelButton = btnBatal;
            Controls.AddRange(new Control[] { lblTitle, lblSub, pnlList, txtProyekBaru, btnBuat, btnBatal, btnTambah });
            MuatProyek(null);
        }

        private sealed class ProjectEntry
        {
            public Project Proj { get; }
            public ProjectEntry(Project p) => Proj = p;
            public override string ToString() => $"{Proj.NamaProyek}   ·   {Proj.JumlahCatatan} catatan";
        }

        private void MuatProyek(int? selectId)
        {
            lstProjects.Items.Clear();
            var list = DatabaseHelper.GetProjects(includeArchived: false);
            foreach (var p in list)
            {
                int idx = lstProjects.Items.Add(new ProjectEntry(p));
                if (selectId.HasValue && p.Id == selectId.Value)
                    lstProjects.SelectedIndex = idx;
            }
            if (lstProjects.Items.Count > 0 && lstProjects.SelectedIndex < 0)
                lstProjects.SelectedIndex = 0;
        }
    }
}
