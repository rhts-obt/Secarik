// ============================================================================
// FILE        : FormPembaca.cs
// PERAN       : Jendela non-modal pembaca e-book PDF lokal (11-Pembaca-PDF.png
//               + Tahap C1 · CR-004, CR-018, CR-019):
//               - Menggunakan Microsoft Edge WebView2 dengan fallback pembaca OS.
//               - Bilah atas ringkas untuk penanda Halaman manual (tersimpan per
//                 buku di HalamanTerakhir dan dipulihkan saat dibuka kembali),
//                 tombol "+ Catat halaman / kutipan" tanpa menulis ke file PDF,
//                 serta pintasan "Pembaca eksternal".
// TERKAIT     : WebViewHelper.cs, DatabaseHelper.cs, Models.cs, FormDetailBuku.cs
// ============================================================================

using System.Diagnostics;
using Microsoft.Web.WebView2.WinForms;

namespace AppPerpustakaan
{
    /// <summary>Pembaca PDF lokal non-modal di dalam aplikasi menggunakan runtime WebView2.</summary>
    public class FormPembaca : Form
    {
        private readonly Ebook _buku;
        private readonly int? _totalHalamanDiketahui;
        private int? _halamanTarget;

        private readonly Panel pnlBar = new() { Dock = DockStyle.Top, BackColor = Theme.Surface };
        private readonly InputBox txtHalaman = new() { ShowNumericStepper = true, StepMin = 1, StepMax = 99999, PlaceholderText = "Hlm." };
        private readonly Label lblInfoHal = new() { AutoSize = true, ForeColor = Theme.Muted, Font = Theme.Small, UseMnemonic = false };
        private readonly WebView2 _web = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Theme.Canvas };

        public FormPembaca(Ebook buku, int? initialPage = null)
        {
            _buku = buku;
            _totalHalamanDiketahui = PdfPageHelper.TryGetPageCount(buku.FilePath);
            if (_totalHalamanDiketahui.HasValue)
                txtHalaman.StepMax = _totalHalamanDiketahui.Value;

            _halamanTarget = initialPage ?? buku.HalamanTerakhir;

            AutoScaleMode = AutoScaleMode.None;
            Font = Theme.Body;
            BackColor = Theme.Canvas;

            string namaFile = string.IsNullOrWhiteSpace(buku.FilePath) ? buku.Judul : Path.GetFileName(buku.FilePath);
            Text = $"{namaFile} — {buku.Judul} · Secarik";

            StartPosition = FormStartPosition.CenterParent;
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            ClientSize = new Size(
                Math.Min(Theme.S(this, 1080), Math.Max(Theme.S(this, 680), workArea.Width - 80)),
                Math.Min(Theme.S(this, 780), Math.Max(Theme.S(this, 500), workArea.Height - 80)));
            MinimumSize = new Size(Theme.S(this, 640), Theme.S(this, 480));

            BangunBilahAtas();
            Controls.Add(_web);
            Controls.Add(pnlBar);

            Shown += async (s, e) => await MuatPdfAsync();
        }

        private void BangunBilahAtas()
        {
            pnlBar.Height = Theme.S(this, 46);
            pnlBar.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawLine(pen, 0, pnlBar.Height - 1, pnlBar.Width, pnlBar.Height - 1);
            };

            var lblBuku = new Label
            {
                Text = _buku.Judul,
                Font = Theme.BodyMedium,
                ForeColor = Theme.Primary,
                AutoEllipsis = true,
                UseMnemonic = false,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblHalCap = new Label
            {
                Text = "Halaman:",
                Font = Theme.SmallBold,
                ForeColor = Theme.Ink,
                AutoSize = true
            };

            if (_halamanTarget.HasValue && _halamanTarget.Value >= 1)
                txtHalaman.Text = _halamanTarget.Value.ToString();

            lblInfoHal.Text = _totalHalamanDiketahui.HasValue ? $"/ {_totalHalamanDiketahui.Value}" : "";

            var btnLompat = new RoundedButton
            {
                Text = "Simpan hlm.",
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 104), Theme.S(this, 32))
            };
            btnLompat.Click += (s, e) => SimpanDanBukaHalamanManual();
            txtHalaman.Inner.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    SimpanDanBukaHalamanManual();
                }
            };

            var btnCatat = new RoundedButton
            {
                Text = "Catat halaman / kutipan",
                Icon = IconKind.NoteEdit,
                Variant = ButtonVariant.Primary,
                Size = new Size(Theme.S(this, 198), Theme.S(this, 32))
            };
            btnCatat.Click += (s, e) => CatatKutipanDariPembaca();

            var btnEksternal = new RoundedButton
            {
                Text = "Aplikasi PDF luar",
                Icon = IconKind.ArrowUpRight,
                Variant = ButtonVariant.Ghost,
                Size = new Size(Theme.S(this, 168), Theme.S(this, 32))
            };
            btnEksternal.Click += (s, e) => BukaEksternal();

            pnlBar.Controls.AddRange(new Control[] { lblBuku, lblHalCap, txtHalaman, lblInfoHal, btnLompat, btnCatat, btnEksternal });
            pnlBar.Resize += (s, e) =>
            {
                int pad = Theme.S(this, 14);
                int cy = (pnlBar.Height - Theme.S(this, 32)) / 2;

                btnEksternal.Location = new Point(pnlBar.Width - pad - btnEksternal.Width, cy);
                btnCatat.Location = new Point(btnEksternal.Left - Theme.S(this, 8) - btnCatat.Width, cy);
                btnLompat.Location = new Point(btnCatat.Left - Theme.S(this, 12) - btnLompat.Width, cy);

                int infoW = string.IsNullOrEmpty(lblInfoHal.Text) ? 0 : lblInfoHal.PreferredWidth + Theme.S(this, 6);
                if (infoW > 0)
                    lblInfoHal.Location = new Point(btnLompat.Left - infoW, (pnlBar.Height - lblInfoHal.Height) / 2);

                int txtW = Theme.S(this, 84);
                int txtX = (infoW > 0 ? lblInfoHal.Left : btnLompat.Left) - Theme.S(this, 6) - txtW;
                txtHalaman.SetBounds(txtX, (pnlBar.Height - Theme.S(this, 34)) / 2, txtW, Theme.S(this, 34));

                lblHalCap.Location = new Point(txtHalaman.Left - lblHalCap.PreferredWidth - Theme.S(this, 6), (pnlBar.Height - lblHalCap.Height) / 2);
                lblBuku.SetBounds(pad, 0, Math.Max(60, lblHalCap.Left - pad - Theme.S(this, 12)), pnlBar.Height);
            };
        }

        private bool TryReadValidPage(out int? page)
        {
            string? err = PdfPageHelper.ValidatePageNumber(txtHalaman.Text, _totalHalamanDiketahui, out page);
            if (err != null)
            {
                MessageBox.Show(this, err, "Halaman Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void SimpanDanBukaHalamanManual()
        {
            if (!TryReadValidPage(out int? page)) return;
            _halamanTarget = page;
            DatabaseHelper.UpdateBookLastPage(_buku.Id, page);
            _buku.HalamanTerakhir = page;

            if (_web.CoreWebView2 != null && File.Exists(_buku.FilePath))
            {
                string baseUri = new Uri(_buku.FilePath).AbsoluteUri;
                string targetUri = page.HasValue ? $"{baseUri}#page={page.Value}" : baseUri;
                _web.CoreWebView2.Navigate(targetUri);
            }
        }

        private void CatatKutipanDariPembaca()
        {
            if (!TryReadValidPage(out int? page)) return;
            if (page.HasValue)
            {
                _halamanTarget = page;
                DatabaseHelper.UpdateBookLastPage(_buku.Id, page);
            }

            string kutipanAwal = "";
            try
            {
                if (Clipboard.ContainsText())
                {
                    // Pengguna dapat menyalin teks dari PDF lalu menekan tombol Catat kutipan
                }
            }
            catch { }

            using var dlg = new FormCatatReferensiDariPdf(_buku, page, _totalHalamanDiketahui, kutipanAwal);
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.CreatedNoteId.HasValue)
            {
                var main = Application.OpenForms.OfType<Form1>().FirstOrDefault();
                main?.BukaCatatan(pilihCatatanId: dlg.CreatedNoteId.Value);
            }
        }

        private void BukaEksternal()
        {
            if (string.IsNullOrWhiteSpace(_buku.FilePath) || !File.Exists(_buku.FilePath)) return;
            try
            {
                Process.Start(new ProcessStartInfo(_buku.FilePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Tidak dapat membuka aplikasi pembaca PDF eksternal:\n" + ex.Message,
                    "Pembaca Eksternal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task MuatPdfAsync()
        {
            if (string.IsNullOrWhiteSpace(_buku.FilePath) || !File.Exists(_buku.FilePath))
            {
                MessageBox.Show(this,
                    $"Berkas PDF tidak ditemukan:\n{_buku.FilePath}\n\nPastikan berkas masih berada di lokasi tersebut atau perbarui lokasinya melalui menu Ubah buku.",
                    "Berkas PDF Tidak Ditemukan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
                return;
            }

            var segar = DatabaseHelper.GetBook(_buku.Id);
            if (segar != null && segar.StatusBaca == "Belum Dibaca")
                DatabaseHelper.UpdateBookStatus(segar.Id, "Sedang Dibaca");

            try
            {
                var env = await WebViewHelper.GetEnvironmentAsync();
                if (IsDisposed) return;
                await _web.EnsureCoreWebView2Async(env);
                if (IsDisposed || _web.CoreWebView2 == null) return;
                _web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;

                string baseUri = new Uri(_buku.FilePath).AbsoluteUri;
                string navUri = (_halamanTarget.HasValue && _halamanTarget.Value >= 1)
                    ? $"{baseUri}#page={_halamanTarget.Value}"
                    : baseUri;
                _web.CoreWebView2.Navigate(navUri);
            }
            catch
            {
                BukaEksternal();
                Close();
            }
        }

        /// <summary>Dialog ringkas pencatatan kutipan &amp; komentar referensi langsung dari Pembaca PDF (CR-018, CR-019).</summary>
        private sealed class FormCatatReferensiDariPdf : Form
        {
            public int? CreatedNoteId { get; private set; }

            private readonly Ebook _book;
            private readonly int? _maxPages;
            private readonly InputBox txtJudul = new() { PlaceholderText = "Judul catatan referensi (contoh: Penjadwalan FCFS)" };
            private readonly InputBox txtHal = new() { PlaceholderText = "Halaman (mis. 42)" };
            private readonly InputBox txtKutipan = new() { Multiline = true, PlaceholderText = "Tempel atau ketik kutipan penting dari halaman PDF (opsional — tidak mengubah file PDF asli)..." };
            private readonly InputBox txtIsi = new() { Multiline = true, PlaceholderText = "Tulis rangkuman atau pemikiranmu atas halaman ini..." };

            public FormCatatReferensiDariPdf(Ebook book, int? page, int? maxPages, string initialQuote)
            {
                _book = book;
                _maxPages = maxPages;

                AutoScaleMode = AutoScaleMode.Dpi;
                Font = Theme.Body;
                BackColor = Theme.Surface;
                Text = $"Catat dari PDF — {book.Judul}";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                MinimizeBox = false;
                MaximizeBox = false;
                ShowInTaskbar = false;
                ClientSize = new Size(Theme.S(this, 520), Theme.S(this, 450));

                int pad = Theme.S(this, 22);
                int w = ClientSize.Width - pad * 2;

                var lblHead = new Label
                {
                    Text = "Catat referensi & kutipan",
                    Font = Theme.DialogHeading,
                    ForeColor = Theme.Primary,
                    Location = new Point(pad, Theme.S(this, 14)),
                    Size = new Size(w, Theme.S(this, 32))
                };
                var lblMeta = new Label
                {
                    Text = $"Sumber: {book.Judul} — {book.Penulis}",
                    Font = Theme.Small,
                    ForeColor = Theme.Muted,
                    AutoEllipsis = true,
                    UseMnemonic = false,
                    Location = new Point(pad, Theme.S(this, 48)),
                    Size = new Size(w, Theme.S(this, 20))
                };

                txtJudul.SetBounds(pad, Theme.S(this, 76), w - Theme.S(this, 132), Theme.S(this, 40));
                txtHal.SetBounds(pad + w - Theme.S(this, 122), Theme.S(this, 76), Theme.S(this, 122), Theme.S(this, 40));
                if (page.HasValue) txtHal.Text = page.Value.ToString();

                txtKutipan.SetBounds(pad, Theme.S(this, 126), w, Theme.S(this, 96));
                txtKutipan.Text = initialQuote;

                txtIsi.SetBounds(pad, Theme.S(this, 232), w, Theme.S(this, 146));

                var btnBatal = new RoundedButton
                {
                    Text = "Batal",
                    Variant = ButtonVariant.Secondary,
                    Location = new Point(ClientSize.Width - pad - Theme.S(this, 256), Theme.S(this, 394)),
                    Size = new Size(Theme.S(this, 96), Theme.S(this, 40)),
                    DialogResult = DialogResult.Cancel
                };
                var btnSimpan = new RoundedButton
                {
                    Text = "Simpan referensi",
                    Icon = IconKind.SaveFloppy,
                    Variant = ButtonVariant.Primary,
                    Location = new Point(ClientSize.Width - pad - Theme.S(this, 150), Theme.S(this, 394)),
                    Size = new Size(Theme.S(this, 150), Theme.S(this, 40))
                };
                btnSimpan.Click += (s, e) => Simpan();

                CancelButton = btnBatal;
                Controls.AddRange(new Control[] { lblHead, lblMeta, txtJudul, txtHal, txtKutipan, txtIsi, btnBatal, btnSimpan });
                Shown += (s, e) => txtJudul.FocusInput();
            }

            private void Simpan()
            {
                string? errHal = PdfPageHelper.ValidatePageNumber(txtHal.Text, _maxPages, out int? hal);
                if (errHal != null)
                {
                    MessageBox.Show(this, errHal, "Halaman Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string isiUtama = txtIsi.Text.Trim();
                if (isiUtama.Length == 0 && !string.IsNullOrWhiteSpace(txtKutipan.Text))
                    isiUtama = txtKutipan.Text.Trim();

                var src = new NoteSource
                {
                    EbookId = _book.Id,
                    JudulBukuSnapshot = _book.Judul,
                    PenulisSnapshot = _book.Penulis,
                    KategoriSnapshot = _book.Kategori,
                    FilePathSnapshot = _book.FilePath,
                    Halaman = hal,
                    Kutipan = txtKutipan.Text.Trim()
                };

                if (!DatabaseHelper.ValidateNoteForSave(NoteTypes.Referensi, txtJudul.Text, isiUtama, new[] { src }, false, out string err))
                {
                    MessageBox.Show(this, err, "Validasi Catatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (hal.HasValue) DatabaseHelper.UpdateBookLastPage(_book.Id, hal);

                var note = new Note
                {
                    EbookId = _book.Id,
                    Jenis = NoteTypes.Referensi,
                    JudulCatatan = txtJudul.Text.Trim(),
                    IsiCatatan = isiUtama
                };
                CreatedNoteId = DatabaseHelper.SaveNoteV3(note, new[] { src }, null, null);
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
