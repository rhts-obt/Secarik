using Microsoft.Web.WebView2.Core;

namespace AppPerpustakaan
{
    /// <summary>Menyediakan satu environment WebView2 yang dipakai bersama (pembaca PDF &amp; grafik).</summary>
    public static class WebViewHelper
    {
        private static Task<CoreWebView2Environment>? _env;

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
