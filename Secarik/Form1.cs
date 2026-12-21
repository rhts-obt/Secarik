// ============================================================================
// FILE        : Form1.cs
// PERAN       : Jendela utama (Single-Shell Window) aplikasi Secarik.
//               Mengelola navigasi sidebar kiri, pergantian UserControl di area
//               konten, serta sinkronisasi kartu progres target & status SQLite.
// DESAIN UI   : Form1.Designer.cs
// DAFTAR ISI  :
//   1. Konstruktor        : Setup docking, subscribe AppEvents.DataChanged, buka Dashboard
//   2. Navigasi Konten    : ShowUserControl() (ganti halaman & Dispose kontrol lama)
//   3. Sinkronisasi Data  : RefreshSidebar() (update target tahunan & jumlah buku)
//   4. Event Handler Menu : btnDashboard_Click, btnMenuUtama_Click,
//                           btnSettings_Click, btnAbout_Click, pnlSidebar_Paint
// TERKAIT     : Models.cs (AppEvents), DatabaseHelper.cs, UC_Dashbord.cs,
//               UC_MenuUtama.cs, UC_Setting.cs, UC_About.cs
// ============================================================================

using System;
using System.Runtime;
using System.Windows.Forms;

namespace AppPerpustakaan
{
    /// <summary>Jendela induk Single-Shell yang menampung sidebar navigasi dan area konten dinamis.</summary>
    public partial class Form1 : Form
    {
        // ==================== 1. KONSTRUKTOR & INISIALISASI ====================

        public Form1()
        {
            InitializeComponent();

            // Memastikan pnlSidebar terkunci di kiri dan pnlContent memenuhi sisa layar
            pnlSidebar.Dock = DockStyle.Left;
            pnlContent.Dock = DockStyle.Fill;

            // Berlangganan event global agar kartu target & status DB di sidebar selalu terbaru;
            // wajib di-unsubscribe saat FormClosed untuk mencegah memory leak
            AppEvents.DataChanged += RefreshSidebar;
            FormClosed += (s, e) => AppEvents.DataChanged -= RefreshSidebar;
            RefreshSidebar();

            // Tampilan awal langsung membuka halaman Dashboard
            ShowUserControl(new UC_Dashbord(), btnDashboard);
        }

        // ==================== 2. NAVIGASI HALAMAN (SINGLE-SHELL) ====================

        /// <summary>
        /// Menampilkan UserControl yang dipilih pada pnlContent, membuang kontrol lama dari memori
        /// (Dispose GDI handle), serta menandai tombol navigasi sidebar yang aktif.
        /// </summary>
        private void ShowUserControl(UserControl uc, NavButton? aktif = null)
        {
            // Bebaskan kontrol lama agar tidak menumpuk di memori maupun GDI handle
            foreach (Control lama in pnlContent.Controls.Cast<Control>().ToList())
            {
                pnlContent.Controls.Remove(lama);
                lama.Dispose();
            }

            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
            uc.BringToFront();

            // Sorot hanya satu tombol navigasi yang sedang aktif
            foreach (var nav in new[] { btnDashboard, btnMenuUtama, btnsettings, btnAbout })
                nav.Active = nav == aktif;
        }

        // ==================== 3. SINKRONISASI SIDEBAR REAL-TIME ====================

        /// <summary>
        /// Memperbarui kartu progres target membaca tahun berjalan dan teks status SQLite di sidebar.
        /// Dipanggil otomatis setiap kali DatabaseHelper memicu AppEvents.DataChanged.
        /// </summary>
        private void RefreshSidebar()
        {
            if (Theme.IsDesignMode || IsDisposed) return;
            try
            {
                int tahun = DateTime.Now.Year;
                int target = DatabaseHelper.GetTarget(tahun);
                int selesai = DatabaseHelper.CountFinishedInYear(tahun);
                var ringkasan = DatabaseHelper.GetRingkasan();

                lblTargetTitle.Text = $"TARGET {tahun}";
                if (target > 0)
                {
                    int persen = Math.Min(100, (int)Math.Round(selesai * 100.0 / target));
                    progressTarget.Value = persen;
                    lblTargetPersen.Text = $"{selesai}/{target} buku ({persen}%)";
                }
                else
                {
                    progressTarget.Value = 0;
                    lblTargetPersen.Text = "Target belum diatur";
                }
                lblDbStatus.Text = $"SQLite terhubung · {ringkasan.Total} buku";
            }
            catch
            {
                lblDbStatus.Text = "Database tidak terhubung";
            }
        }

        // ==================== 4. EVENT HANDLER MENU & VISUAL ====================

        /// <summary>Membuka halaman ringkasan beranda (UC_Dashbord).</summary>
        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            ShowUserControl(new UC_Dashbord(), btnDashboard);
        }

        /// <summary>Membuka kontainer 4 tab utama: Koleksi, Catatan, Target, dan Grafik (UC_MenuUtama).</summary>
        private void btnMenuUtama_Click(object? sender, EventArgs e)
        {
            ShowUserControl(new UC_MenuUtama(), btnMenuUtama);
        }

        /// <summary>Membuka halaman Pengaturan kategori &amp; lokasi database (UC_Setting).</summary>
        private void btnSettings_Click(object? sender, EventArgs e)
        {
            ShowUserControl(new UC_Setting(), btnsettings);
        }

        /// <summary>Membuka halaman informasi aplikasi &amp; panduan singkat fitur (UC_About).</summary>
        private void btnAbout_Click(object? sender, EventArgs e)
        {
            ShowUserControl(new UC_About(), btnAbout);
        }

        /// <summary>Menggambar garis pemisah tipis (1px) di sisi kanan panel sidebar.</summary>
        private void pnlSidebar_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
        }
    }
}
