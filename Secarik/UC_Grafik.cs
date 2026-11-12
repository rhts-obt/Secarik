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
    public partial class UC_Grafik : UserControl
    {
        private bool _memuat;
        private bool _perluUlang;
        private bool _webSiap;
        private string _view = "stat";

        public UC_Grafik()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            cmbPriode.Items.Add("Bulan Ini");
            cmbPriode.Items.Add("Tahun Ini");
            cmbPriode.Items.Add("Semua Waktu");
            cmbPriode.SelectedIndex = 1;
            cmbPriode.Inner.SelectedIndexChanged += (s, e) => MuatUlang();

            // WebView2 hanya dapat diinisialisasi saat kontrol benar-benar tampil
            VisibleChanged += (s, e) => { if (Visible) MuatUlang(); };
        }

        private void UC_Grafik_Load(object? sender, EventArgs e)
        {

        }

        /// <summary>Membangun ulang Knowledge Graph, menghitung statistik, dan menampilkannya di WebView2.</summary>
        public async void MuatUlang()
        {
            if (Theme.IsDesignMode) return;
            if (_memuat) { _perluUlang = true; return; }

            _memuat = true;
            try
            {
                do
                {
                    _perluUlang = false;

                    DateTime sekarang = DateTime.Now;
                    DateTime? dari = cmbPriode.SelectedIndex switch
                    {
                        0 => new DateTime(sekarang.Year, sekarang.Month, 1),
                        1 => new DateTime(sekarang.Year, 1, 1),
                        _ => null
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

        private async Task SiapkanWebAsync()
        {
            if (_webSiap && webView.CoreWebView2 != null) return;

            var env = await WebViewHelper.GetEnvironmentAsync();
            await webView.EnsureCoreWebView2Async(env);
            if (webView.CoreWebView2 == null) return;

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
