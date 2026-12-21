// ============================================================================
// FILE        : Theme.cs
// PERAN       : Pusat token desain visual (warna, tipografi, status baca) dan
//               utilitas UI bersama (DPI scaling, rounded rect, styling tabel, tanggal).
// DAFTAR ISI  :
//   1. Palet Warna        : Canvas, Sidebar, Surface, Border, Primary, Accent, Ink, Danger, Slate
//   2. Tipografi & Status : Font Georgia/Segoe UI/Consolas, daftar StatusBaca
//   3. Utilitas Grafis    : IsDesignMode, S() (DPI), ParentColor(), RoundRect(), StatusColor()
//   4. Styling Tabel      : StyleGrid(), ApplyStatusFormatting()
//   5. Utilitas Tanggal   : ParseDate() (InvariantCulture), FormatTanggal() (id-ID)
// TERKAIT     : CustomControls.cs, FormBuku.cs, seluruh UC_*.cs, GrafikHtml.cs (CSS mirror)
// ============================================================================

using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace AppPerpustakaan
{
    /// <summary>
    /// Tema visual "Warm Paper &amp; British Library": kertas krem hangat, tinta espresso,
    /// aksen hijau perpustakaan klasik dan terracotta.
    /// </summary>
    public static class Theme
    {
        // ==================== 1. PALET WARNA (DESIGN TOKENS) ====================

        public static readonly Color Canvas = Color.FromArgb(251, 249, 245);        // Latar halaman utama (kertas hangat)
        public static readonly Color Sidebar = Color.FromArgb(242, 239, 233);       // Latar sidebar, header tabel, dropzone
        public static readonly Color Surface = Color.White;                         // Permukaan kartu, kotak input, baris ganjil
        public static readonly Color Border = Color.FromArgb(228, 223, 213);        // Garis tepi tipis 1px
        public static readonly Color BorderStrong = Color.FromArgb(205, 198, 185);  // Garis tepi tombol sekunder & dropzone
        public static readonly Color Primary = Color.FromArgb(30, 77, 59);          // British Library Green (warna merek & selesai)
        public static readonly Color PrimaryHover = Color.FromArgb(42, 102, 79);    // Warna hover tombol utama
        public static readonly Color PrimarySoft = Color.FromArgb(226, 236, 230);   // Sorotan baris terseleksi pada tabel
        public static readonly Color Accent = Color.FromArgb(184, 93, 59);          // Terracotta (status sedang dibaca & target 100%)
        public static readonly Color AccentSoft = Color.FromArgb(247, 232, 225);    // Latar aksen lembut
        public static readonly Color Ink = Color.FromArgb(35, 32, 29);              // Teks utama (espresso)
        public static readonly Color Muted = Color.FromArgb(110, 103, 95);          // Teks sekunder, placeholder, status belum dibaca
        public static readonly Color Danger = Color.FromArgb(160, 48, 40);          // Aksi destruktif (hapus)
        public static readonly Color DangerSoft = Color.FromArgb(250, 235, 232);    // Latar hover tombol hapus
        public static readonly Color Slate = Color.FromArgb(95, 122, 138);          // Status referensi & metrik catatan
        public static readonly Color RowAlt = Color.FromArgb(252, 251, 248);        // Warna zebra halus untuk baris genap tabel

        // ==================== 2. TIPOGRAFI & KONSTANTA STATUS ====================

        public static readonly Font Body = new Font("Segoe UI", 9.75F);
        public static readonly Font BodyBold = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        public static readonly Font Small = new Font("Segoe UI", 8.75F);
        public static readonly Font SmallBold = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        public static readonly Font Heading = new Font("Georgia", 21F, FontStyle.Bold);
        public static readonly Font SubHeading = new Font("Georgia", 13F, FontStyle.Bold);
        public static readonly Font Metric = new Font("Georgia", 24F, FontStyle.Bold);
        public static readonly Font Mono = new Font("Consolas", 9.5F);

        /// <summary>Daftar baku 4 status bacaan yang dipakai di FormBuku, UC_Koleksi, dan DatabaseHelper.</summary>
        public static readonly string[] StatusBaca = { "Belum Dibaca", "Sedang Dibaca", "Selesai", "Referensi" };

        // ==================== 3. UTILITAS DPI & GRAFIS GDI+ ====================

        /// <summary>Bernilai true saat dibuka di Visual Studio Designer untuk mencegah eksekusi query SQLite.</summary>
        public static bool IsDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        /// <summary>Mengonversi ukuran piksel basis 96 DPI menjadi ukuran proporsional sesuai DPI monitor.</summary>
        public static int S(Control c, int value) => (int)Math.Round(value * c.DeviceDpi / 96f);

        /// <summary>Mengambil warna latar kontainer induk agar tepian kontrol membulat menyatu bersih.</summary>
        public static Color ParentColor(Control c) => c.Parent?.BackColor ?? Canvas;

        /// <summary>Membentuk jalur geometri GDI+ persegi panjang bersudut membulat untuk FillPath/DrawPath.</summary>
        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d < 1) d = 1;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Memetakan teks status bacaan ke warna semantik masing-masing.</summary>
        public static Color StatusColor(string? status) => status switch
        {
            "Selesai" => Primary,
            "Sedang Dibaca" => Accent,
            "Referensi" => Slate,
            _ => Muted
        };

        // ==================== 4. STYLING DATAGRIDVIEW ====================

        /// <summary>Menerapkan gaya tabel katalog seragam (zebra row, full-row select, read-only, header flat) pada DataGridView.</summary>
        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Surface;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            // Wajib false agar tema bawaan OS tidak menimpa warna BackColor header
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
            g.ColumnHeadersDefaultCellStyle.Font = BodyBold;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Sidebar;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Ink;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = S(g, 38);
            g.RowHeadersVisible = false;
            g.DefaultCellStyle.BackColor = Surface;
            g.DefaultCellStyle.ForeColor = Ink;
            g.DefaultCellStyle.Font = Body;
            g.DefaultCellStyle.SelectionBackColor = PrimarySoft;
            g.DefaultCellStyle.SelectionForeColor = Ink;
            g.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = RowAlt;
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = PrimarySoft;
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Ink;
            g.RowTemplate.Height = S(g, 36);
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.AllowUserToOrderColumns = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>Mendaftarkan event CellFormatting agar kolom status otomatis diwarnai tebal sesuai nilainya.</summary>
        public static void ApplyStatusFormatting(DataGridView g, DataGridViewColumn col)
        {
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == col.Index && e.Value is string st && e.CellStyle != null)
                {
                    var c = StatusColor(st);
                    e.CellStyle.ForeColor = c;
                    e.CellStyle.SelectionForeColor = c; // Warna status tetap terjaga meski baris sedang dipilih
                    e.CellStyle.Font = BodyBold;
                }
            };
        }

        // ==================== 5. UTILITAS PARSING & FORMAT TANGGAL ====================

        /// <summary>Mengurai string tanggal ISO-8601 dari SQLite menggunakan InvariantCulture agar aman dari perbedaan lokal OS.</summary>
        public static DateTime? ParseDate(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            return DateTime.TryParse(text, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var d) ? d : null;
        }

        /// <summary>Memformat tanggal SQLite menjadi tampilan ringkas berbahasa Indonesia (contoh: "21 Des 2026").</summary>
        public static string FormatTanggal(string? text)
        {
            var d = ParseDate(text);
            return d.HasValue ? d.Value.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("id-ID")) : "-";
        }
    }
}
