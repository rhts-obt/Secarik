// ============================================================================
// FILE        : FormPembaca.cs
// PERAN       : Jendela non-modal pembaca e-book PDF tersemat menggunakan
//               mesin Microsoft Edge WebView2 (dibuka berdampingan dengan Form1).
// DAFTAR ISI  :
//   - FormPembaca(Ebook) : Setup ukuran jendela, pasang WebView2, muat saat Shown
//   - MuatPdfAsync()     : Inisialisasi shared WebView2 & navigasi ke URI file PDF;
//                          fallback membuka pembaca PDF bawaan Windows bila gagal
// TERKAIT     : WebViewHelper.cs, Models.cs (Ebook), dipanggil dari UC_Koleksi.cs
// ============================================================================

using System.Diagnostics;
using Microsoft.Web.WebView2.WinForms;

namespace AppPerpustakaan
{
    /// <summary>Pembaca PDF sederhana di dalam aplikasi (memakai mesin WebView2/Edge).</summary>
    public class FormPembaca : Form
    {
        private readonly Ebook _buku;
        private readonly WebView2 _web = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Theme.Canvas };

        /// <summary>Membuat jendela pembaca PDF untuk satu buku (ditampilkan non-modal lewat Show()).</summary>
        public FormPembaca(Ebook buku)
        {
            _buku = buku;
            AutoScaleMode = AutoScaleMode.None;
            Font = Theme.Body;
            BackColor = Theme.Canvas;
            Text = $"{buku.Judul} — Secarik";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(Theme.S(this, 1000), Theme.S(this, 760));
            MinimumSize = new Size(Theme.S(this, 640), Theme.S(this, 480));
            Controls.Add(_web);

            // WebView2 membutuhkan Window Handle (HWND) aktif sehingga baru diinisialisasi pada event Shown
            Shown += async (s, e) => await MuatPdfAsync();
        }

        /// <summary>
        /// Membuka file PDF lokal di dalam WebView2 memakai skema file:///.
        /// Jika WebView2 Runtime tidak terpasang/error, otomatis beralih membuka PDF via aplikasi bawaan Windows.
        /// </summary>
        private async Task MuatPdfAsync()
        {
            try
            {
                var env = await WebViewHelper.GetEnvironmentAsync();
                await _web.EnsureCoreWebView2Async(env);
                _web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
                // Konversi path lokal Windows menjadi URI file:/// ter-encode
                _web.CoreWebView2.Navigate(new Uri(_buku.FilePath).AbsoluteUri);
            }
            catch
            {
                // Fallback OS: WebView2 Runtime tidak tersedia, buka dengan aplikasi PDF default Windows
                try { Process.Start(new ProcessStartInfo(_buku.FilePath) { UseShellExecute = true }); }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "File PDF tidak dapat dibuka:\n" + ex.Message, "Kesalahan",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                Close();
            }
        }
    }
}
