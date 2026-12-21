// ============================================================================
// FILE        : Program.cs
// PERAN       : Titik masuk (entry point) utama aplikasi desktop Secarik.
// DAFTAR ISI  :
//   - Main()  : Konfigurasi DPI/WinForms, inisialisasi database SQLite
//               secara fail-fast, lalu menjalankan jendela utama Form1.
// TERKAIT     : DatabaseHelper.cs, Form1.cs
// ============================================================================

namespace AppPerpustakaan
{
    internal static class Program
    {
        /// <summary>
        /// Titik masuk utama aplikasi Secarik.
        /// Atribut [STAThread] wajib untuk komponen COM Windows (OpenFileDialog, Drag-Drop, WebView2).
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Mengaktifkan konfigurasi standar WinForms .NET 8 (Visual Styles, High-DPI, font default)
            ApplicationConfiguration.Initialize();

            try
            {
                // Prinsip fail-fast: buat folder & skema database SQLite sebelum UI tampil
                // Jika DB gagal dibuka, aplikasi berhenti aman tanpa error beruntun di tiap halaman
                DatabaseHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database tidak dapat dibuka:\n" + ex.Message, "Secarik",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Memulai Windows Message Loop dengan jendela utama Single-Shell (Form1)
            Application.Run(new Form1());
        }
    }
}
