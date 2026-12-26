// ============================================================================
// FILE        : UC_About.cs
// PERAN       : Halaman "Tentang Secarik" — menampilkan informasi versi (v1.4)
//               dan panduan lengkap 4 pilar fitur utama, dapat diakses dari
//               Pengaturan maupun tautan "Tentang" di bilah status bawah.
// DESAIN UI   : UC_About.Designer.cs
// TERKAIT     : UC_About.Designer.cs, UC_Setting.cs, Form1.cs
// ============================================================================

namespace AppPerpustakaan
{
    /// <summary>Halaman informasi aplikasi Secarik v1.4 dan panduan singkat 4 fitur utamanya.</summary>
    public partial class UC_About : UserControl
    {
        public UC_About()
        {
            InitializeComponent();
        }

        private void btnKembaliSetting_Click(object? sender, EventArgs e) =>
            (FindForm() as Form1)?.BukaPengaturan();
    }
}
