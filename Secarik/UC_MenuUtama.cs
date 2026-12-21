// ============================================================================
// FILE        : UC_MenuUtama.cs
// PERAN       : Kontainer 4 tab utama aplikasi menggunakan strip TabButton kustom
//               (menggantikan header TabControl standar WinForms yang disembunyikan).
// DESAIN UI   : UC_MenuUtama.Designer.cs
// DAFTAR ISI  :
//   1. Konstruktor               : Memuat 4 modul tab & menghubungkan klik TabButton
//   2. MuatSemuaModul()          : Menempatkan UC_Koleksi, UC_Catatan, UC_Target, UC_Grafik
//   3. tabControl1_SelectedIndexChanged & PerbaruiTombolTab() : Sinkronisasi indikator tab aktif
// TERKAIT     : UC_Koleksi.cs, UC_Catatan.cs, UC_Target.cs, UC_Grafik.cs, Form1.cs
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
    /// <summary>Kontainer Menu Utama yang menyatukan tab Koleksi Buku, Catatan Membaca, Target, dan Grafik.</summary>
    public partial class UC_MenuUtama : UserControl
    {
        private TabButton[] _tombolTab = Array.Empty<TabButton>();

        // ==================== 1. KONSTRUKTOR & PENGHUBUNG TAB ====================

        public UC_MenuUtama()
        {
            InitializeComponent();
            MuatSemuaModul();

            // Hubungkan 4 tombol tab kustom ke indeks halaman tabControl1
            _tombolTab = new[] { btnTabKoleksi, btnTabCatatan, btnTabTarget, btnTabGrafik };
            for (int i = 0; i < _tombolTab.Length; i++)
            {
                int indeks = i; // Salinan lokal agar lambda tidak menangkap nilai akhir loop (closure bug)
                _tombolTab[i].Click += (s, e) => tabControl1.SelectedIndex = indeks;
            }
            PerbaruiTombolTab();
        }

        // ==================== 2. INISIALISASI 4 SUB-MODUL TAB ====================

        /// <summary>Memasukkan keempat UserControl ke masing-masing TabPage (tetap hidup selama di Menu Utama).</summary>
        private void MuatSemuaModul()
        {
            // Tab 1: Koleksi Buku
            UC_Koleksi ucKoleksi = new UC_Koleksi { Dock = DockStyle.Fill };
            tabPage1.Controls.Add(ucKoleksi);

            // Tab 2: Catatan Membaca
            UC_Catatan ucCatatan = new UC_Catatan { Dock = DockStyle.Fill };
            tabPage2.Controls.Add(ucCatatan);

            // Tab 3: Target Membaca
            UC_Target ucTarget = new UC_Target { Dock = DockStyle.Fill };
            tabPage3.Controls.Add(ucTarget);

            // Tab 4: Grafik Statistik & Knowledge Graph
            UC_Grafik ucGrafik = new UC_Grafik { Dock = DockStyle.Fill };
            tabPage4.Controls.Add(ucGrafik);
        }

        // ==================== 3. SINKRONISASI INDIKATOR TAB AKTIF ====================

        private void tabControl1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            PerbaruiTombolTab();
        }

        /// <summary>Menyorot TabButton yang sesuai dengan indeks tab aktif.</summary>
        private void PerbaruiTombolTab()
        {
            for (int i = 0; i < _tombolTab.Length; i++)
                _tombolTab[i].Selected = i == tabControl1.SelectedIndex;
        }
    }
}
