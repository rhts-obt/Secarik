// ============================================================================
// FILE        : UC_Grafik.cs
// PERAN       : Halaman Statistik & Pengetahuan (06-Statistik.png &
//               07-Knowledge-Graph.png). Menggabungkan switcher segmen
//               WinForms (Statistik / Knowledge Graph), filter periode,
//               visualisasi HTML offline di WebView2, serta kendali perbesar
//               dan kembalikan area Knowledge Graph.
// DESAIN UI   : UC_Grafik.Designer.cs
// TERKAIT     : DatabaseHelper.cs, GrafikHtml.cs, WebViewHelper.cs, Form1.cs
// ============================================================================

namespace AppPerpustakaan
{
    /// <summary>Host WebView2 untuk menampilkan halaman Statistik Koleksi dan Knowledge Graph interaktif.</summary>
    public partial class UC_Grafik : UserControl
    {
        private bool _memuat;
        private bool _perluUlang;
        private bool _webSiap;
        private bool _subscribed;
        private bool _disposing;
        private bool _wasHidden;
        private bool _expandedGraph;
        private string _view = "stat";

        private bool TidakAktif => Theme.IsDesignMode || _disposing || Disposing || IsDisposed;

        public UC_Grafik() : this(null)
        {
        }

        public UC_Grafik(string? initialView)
        {
            if (initialView == "graph" || initialView == "stat")
                _view = initialView;

            InitializeComponent();
            if (Theme.IsDesignMode) return;

            cmbPriode.Items.Add("Bulan ini");
            cmbPriode.Items.Add("Tahun ini");
            cmbPriode.Items.Add("Semua waktu");
            cmbPriode.SelectedIndex = 1;
            cmbPriode.Inner.SelectedIndexChanged += (s, e) => MuatUlang();

            btnSegStat.Click += (s, e) => AlihkanMode("stat");
            btnSegGraph.Click += (s, e) => AlihkanMode("graph");
            SinkronkanTombolSegmen();

            AppEvents.DataChanged += OnDataChanged;
            _subscribed = true;

            VisibleChanged += (s, e) =>
            {
                if (TidakAktif) return;
                if (!Visible)
                {
                    _wasHidden = true;
                    if (_expandedGraph) AturPerbesarGraf(false);
                }
                else if (_wasHidden && Parent != null)
                {
                    _wasHidden = false;
                    MuatUlang();
                }
            };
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

        private void UC_Grafik_Load(object? sender, EventArgs e)
        {
            if (!TidakAktif)
                MuatUlang();
        }

        private void SinkronkanTombolSegmen()
        {
            bool isGraph = _view == "graph";
            btnSegStat.Selected = !isGraph;
            btnSegGraph.Selected = isGraph;
            pnlFilterRight.Visible = !isGraph;
        }

        private async void AlihkanMode(string mode)
        {
            if (_view == mode) return;
            _view = mode;
            if (_view != "graph" && _expandedGraph)
                AturPerbesarGraf(false);

            SinkronkanTombolSegmen();

            if (_webSiap && webView.CoreWebView2 != null && !lblPlaceholderGrafik.Visible)
            {
                try
                {
                    await webView.CoreWebView2.ExecuteScriptAsync($"window.setSecarikView('{_view}');");
                    return;
                }
                catch { }
            }
            MuatUlang();
        }

        /// <summary>Memperbesar area Knowledge Graph memenuhi ruang jendela atau mengembalikannya ke ukuran normal.</summary>
        private async void AturPerbesarGraf(bool expand)
        {
            _expandedGraph = expand;
            pnlHeader.Visible = !expand;
            pnlToolbar.Visible = !expand;
            int padX = Theme.S(this, expand ? 16 : Theme.PageMarginX);
            int padY = Theme.S(this, expand ? 14 : 18);
            Padding = new Padding(padX, padY, padX, padY);
            (FindForm() as Form1)?.SetChromeExpanded(expand);

            if (_webSiap && webView.CoreWebView2 != null)
            {
                try
                {
                    string arg = expand ? "true" : "false";
                    await webView.CoreWebView2.ExecuteScriptAsync($"if(window.setExpandedState)window.setExpandedState({arg});");
                }
                catch { }
            }
        }

        /// <summary>Membangun ulang Knowledge Graph, menghitung statistik sesuai periode asli, dan merendernya di WebView2.</summary>
        public async void MuatUlang()
        {
            if (TidakAktif) return;
            if (_memuat) { _perluUlang = true; return; }

            _memuat = true;
            try
            {
                do
                {
                    _perluUlang = false;
                    if (TidakAktif) return;

                    DateTime sekarang = DateTime.Now;
                    DateTime? dari = cmbPriode.SelectedIndex switch
                    {
                        0 => new DateTime(sekarang.Year, sekarang.Month, 1), // Bulan ini
                        1 => new DateTime(sekarang.Year, 1, 1),              // Tahun ini
                        _ => null                                            // Semua waktu
                    };

                    DatabaseHelper.RebuildGraph();
                    var statistik = DatabaseHelper.GetStatistik(dari);
                    var graf = DatabaseHelper.GetGraph();
                    string html = GrafikHtml.Build(statistik, graf, cmbPriode.Inner.Text, _view);

                    await SiapkanWebAsync();
                    if (TidakAktif || webView.CoreWebView2 == null) return;
                    webView.NavigateToString(html);
                    lblPlaceholderGrafik.Visible = false;

                    if (_expandedGraph)
                    {
                        try
                        {
                            await webView.CoreWebView2.ExecuteScriptAsync("if(window.setExpandedState)window.setExpandedState(true);");
                        }
                        catch { }
                    }
                }
                while (_perluUlang);
            }
            catch (Exception ex)
            {
                if (TidakAktif) return;
                lblPlaceholderGrafik.Text = "Statistik & graf tidak dapat ditampilkan.\n\n" + ex.Message +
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
                string? pesan = e.TryGetWebMessageAsString();
                if (pesan == "stat" || pesan == "graph")
                {
                    _view = pesan;
                    SinkronkanTombolSegmen();
                }
                else if (pesan == "toggle-expand")
                {
                    AturPerbesarGraf(!_expandedGraph);
                }
                else if (pesan == "collapse" && _expandedGraph)
                {
                    AturPerbesarGraf(false);
                }
                else if (pesan != null && pesan.StartsWith("open-note:", StringComparison.Ordinal))
                {
                    if (int.TryParse(pesan["open-note:".Length..], out int noteId))
                    {
                        if (_expandedGraph) AturPerbesarGraf(false);
                        (FindForm() as Form1)?.BukaCatatan(pilihCatatanId: noteId);
                    }
                }
                else if (pesan != null && pesan.StartsWith("open-book:", StringComparison.Ordinal))
                {
                    if (int.TryParse(pesan["open-book:".Length..], out int bookId))
                    {
                        BukuActionHelper.BukaDetailBuku(this, bookId);
                    }
                }
            };
            _webSiap = true;
        }
    }
}
