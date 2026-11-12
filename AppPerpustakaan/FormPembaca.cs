using System.Diagnostics;
using Microsoft.Web.WebView2.WinForms;

namespace AppPerpustakaan
{
    /// <summary>Pembaca PDF sederhana di dalam aplikasi (memakai mesin WebView2/Edge).</summary>
    public class FormPembaca : Form
    {
        private readonly Ebook _buku;
        private readonly WebView2 _web = new() { Dock = DockStyle.Fill, DefaultBackgroundColor = Theme.Canvas };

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
            Shown += async (s, e) => await MuatPdfAsync();
        }

        private async Task MuatPdfAsync()
        {
            try
            {
                var env = await WebViewHelper.GetEnvironmentAsync();
                await _web.EnsureCoreWebView2Async(env);
                _web.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
                _web.CoreWebView2.Navigate(new Uri(_buku.FilePath).AbsoluteUri);
            }
            catch
            {
                // WebView2 Runtime tidak tersedia: buka dengan aplikasi PDF bawaan Windows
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
