// ============================================================================
// FILE        : WebViewHelper.cs
// PERAN       : Penyedia singleton CoreWebView2Environment bersama agar seluruh
//               komponen WebView2 (Pembaca PDF & Grafik) berbagi satu folder cache.
// LOKASI CACHE: %LocalAppData%\Secarik\WebView2
// DAFTAR ISI  :
//   - GetEnvironmentAsync() : Membuat/mengembalikan environment WebView2 bersama
// TERKAIT     : DatabaseHelper.cs, FormPembaca.cs, UC_Grafik.cs
// ============================================================================

using Microsoft.Web.WebView2.Core;

namespace AppPerpustakaan
{
    /// <summary>Menyediakan satu environment WebView2 yang dipakai bersama (pembaca PDF &amp; grafik).</summary>
    public static class WebViewHelper
    {
        // Menyimpan Task environment agar inisialisasi hanya dilakukan sekali selama aplikasi berjalan
        private static Task<CoreWebView2Environment>? _env;

        /// <summary>
        /// Mengembalikan CoreWebView2Environment dengan User Data Folder di dalam DbFolder.
        /// Jika inisialisasi gagal, cache _env direset agar percobaan berikutnya bisa mengulang.
        /// </summary>
        public static async Task<CoreWebView2Environment> GetEnvironmentAsync()
        {
            try
            {
                _env ??= CoreWebView2Environment.CreateAsync(null, Path.Combine(DatabaseHelper.DbFolder, "WebView2"));
                return await _env;
            }
            catch
            {
                _env = null;
                throw;
            }
        }
    }
}
