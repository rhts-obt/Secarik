// ============================================================================
// FILE        : UC_Grafik.cs
// PERAN       : Tab 4 Menu Utama — Visualisasi Statistik & Knowledge Graph
//               interaktif secara 100% offline di dalam Microsoft Edge WebView2.
// DESAIN UI   : UC_Grafik.Designer.cs
// DAFTAR ISI  :
//   1. State & Konstruktor : Filter periode (Bulan Ini, Tahun Ini, Semua Waktu) & VisibleChanged
//   2. MuatUlang()         : Antrean re-entrancy, RebuildGraph, hitung statistik, render HTML
//   3. SiapkanWebAsync()   : Inisialisasi shared WebView2, hardening UI, & bridge pesan JS → C#
// TERKAIT     : DatabaseHelper.cs, GrafikHtml.cs, WebViewHelper.cs, UC_MenuUtama.cs
// ============================================================================

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppPerpustakaan
{
    /// <summary>Host WebView2 untuk menampilkan halaman Statistik Koleksi dan Knowledge Graph interaktif.</summary>
    public partial class UC_Grafik : UserControl
    {
        // ==================== 1. STATE & KONSTRUKTOR ====================

        // Mekanisme antrean re-entrancy asinkron agar pemanggilan MuatUlang() beruntun tidak saling tumpang tindih
        private bool _memuat;
        private bool _perluUlang;
        private bool _webSiap;
        // Menyimpan tab terakhir di dalam HTML ("stat" atau "graph") agar tidak reset saat filter periode diubah
        private string _view = "stat";

        public UC_Grafik()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            cmbPriode.Items.Add("Bulan Ini");
            cmbPriode.Items.Add("Tahun Ini");
            cmbPriode.Items.Add("Semua Waktu");
            cmbPriode.SelectedIndex = 1; // Default: Tahun Ini
            cmbPriode.Inner.SelectedIndexChanged += (s, e) => MuatUlang();

            // WebView2 hanya dapat diinisialisasi saat kontrol benar-benar tampil (memiliki HWND aktif)
            VisibleChanged += (s, e) => { if (Visible) MuatUlang(); };
        }

        private void UC_Grafik_Load(object? sender, EventArgs e)
        {

        }

        // ==================== 2. PEMUATAN DATA & RENDER HTML OFFLINE ====================

        /// <summary>
        /// Membangun ulang tabel Knowledge Graph, menghitung statistik sesuai filter periode,
        /// merakit HTML offline via GrafikHtml.Build(), lalu menampilkannya ke WebView2.
        /// </summary>
        public async void MuatUlang()
        {
            if (Theme.IsDesignMode) return;
            // Jika sedang memuat, tandai _perluUlang agar diulang otomatis segera setelah selesai
            if (_memuat) { _perluUlang = true; return; }

            _memuat = true;
            try
            {
                do
                {
                    _perluUlang = false;

                    // Tentukan batas awal tanggal statistik sesuai pilihan dropdown periode
                    DateTime sekarang = DateTime.Now;
                    DateTime? dari = cmbPriode.SelectedIndex switch
                    {
                        0 => new DateTime(sekarang.Year, sekarang.Month, 1), // Bulan Ini
                        1 => new DateTime(sekarang.Year, 1, 1),              // Tahun Ini
                        _ => null                                            // Semua Waktu
                    };

                    DatabaseHelper.RebuildGraph();
                    var statistik = DatabaseHelper.GetStatistik(dari);
                    var graf = DatabaseHelper.GetGraph();
                    string html = GrafikHtml.Build(statistik, graf, cmbPriode.Inner.Text, _view);

                    await SiapkanWebAsync();
                    webView.NavigateToString(html);
                    lblPlaceholderGrafik.Visible = false;
                }
                while (_perluUlang);
            }
            catch (Exception ex)
            {
                lblPlaceholderGrafik.Text = "Grafik tidak dapat ditampilkan.\n\n" + ex.Message +
                    "\n\nPastikan Microsoft Edge WebView2 Runtime sudah terpasang.";
                lblPlaceholderGrafik.Visible = true;
            }
            finally
            {
                _memuat = false;
            }
        }

        // ==================== 3. INISIALISASI, HARDENING & BRIDGE JS → C# ====================

        /// <summary>
        /// Menyiapkan CoreWebView2 sekali pakai (shared environment), menonaktifkan menu klik kanan/DevTools,
        /// serta mendengarkan pesan postMessage dari JavaScript untuk mengingat tab aktif.
        /// </summary>
        private async Task SiapkanWebAsync()
        {
            if (_webSiap && webView.CoreWebView2 != null) return;

            var env = await WebViewHelper.GetEnvironmentAsync();
            await webView.EnsureCoreWebView2Async(env);
            if (webView.CoreWebView2 == null) return;

            // Hardening agar tampilan terasa seperti komponen desktop native, bukan browser
            webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            webView.CoreWebView2.Settings.IsStatusBarEnabled = false;
            webView.CoreWebView2.Settings.AreDevToolsEnabled = false;
            webView.CoreWebView2.WebMessageReceived += (s, e) =>
            {
                // Mengingat tab terakhir (Statistik / Knowledge Graph) agar tidak kembali ke awal saat dimuat ulang
                string? pesan = e.TryGetWebMessageAsString();
                if (pesan == "stat" || pesan == "graph") _view = pesan;
            };
            _webSiap = true;
        }
    }
}
