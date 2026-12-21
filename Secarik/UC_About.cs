// ============================================================================
// FILE        : UC_About.cs
// PERAN       : Halaman "Tentang Aplikasi" — menampilkan versi Secarik (v1.4),
//               deskripsi singkat, dan kartu 4 pilar fitur utama secara statis.
// DESAIN UI   : Seluruh teks & tata letak kartu didefinisikan di UC_About.Designer.cs
// TERKAIT     : UC_About.Designer.cs, dipanggil dari Form1.cs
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
    /// <summary>Halaman statis informasi aplikasi Secarik dan ringkasan 4 fitur utamanya.</summary>
    public partial class UC_About : UserControl
    {
        /// <summary>Memuat komponen tampilan dari UC_About.Designer.cs.</summary>
        public UC_About()
        {
            InitializeComponent();
        }
    }
}
