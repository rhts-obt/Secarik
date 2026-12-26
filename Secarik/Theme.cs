// ============================================================================
// FILE        : Theme.cs
// PERAN       : Pusat token desain visual (warna, ukuran layout, tipografi,
//               status baca) dan utilitas UI bersama (DPI scaling, rounded rect,
//               lencana status, styling tabel, tanggal).
// DAFTAR ISI  :
//   1. Palet Warna        : Canvas (#F3F1EB), Surface (#FFFEFA), Primary (#214E3C),
//                           Accent (#A95135), Slate (#526B78), Ink, Muted, Border
//   2. Ukuran Layout      : Header 78px, Margin 36px, Gap 16px, Radius, Input 42px
//   3. Tipografi & Status : Font Georgia & Segoe UI / Semibold, daftar StatusBaca
//   4. Utilitas Grafis    : IsDesignMode, S() (DPI), RoundRect(), DrawStatusBadge()
//   5. Styling Tabel      : StyleGrid(), ApplyStatusFormatting()
//   6. Utilitas Tanggal   : ParseDate() (InvariantCulture), FormatTanggal() (id-ID)
// TERKAIT     : UiIcons.cs, CustomControls.cs, Form1.cs, seluruh UC_*.cs, GrafikHtml.cs
// ============================================================================

using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace AppPerpustakaan
{
    /// <summary>
    /// Sistem token visual Secarik: latar kertas hangat (#F3F1EB), kartu gading (#FFFEFA),
    /// hijau perpustakaan (#214E3C), terakota (#A95135), dan biru batu tulis (#526B78).
    /// </summary>
    public static class Theme
    {
        // ==================== 1. PALET WARNA (DESIGN TOKENS) ====================

        public static readonly Color Canvas = Color.FromArgb(243, 241, 235);        // #F3F1EB Latar utama aplikasi
        public static readonly Color Sidebar = Color.FromArgb(248, 248, 243);       // #F8F8F3 Permukaan lembut sekunder
        public static readonly Color Surface = Color.FromArgb(255, 254, 250);       // #FFFEFA Permukaan kartu, header & input
        public static readonly Color SurfaceMuted = Color.FromArgb(245, 246, 240);  // #F5F6F0 Kartu item sekunder & panel relasi
        public static readonly Color Border = Color.FromArgb(223, 228, 217);        // #DFE4D9 Garis tepi V3 1px
        public static readonly Color BorderStrong = Color.FromArgb(196, 206, 192);  // #C4CEC0 Garis tepi fokus/sekunder
        public static readonly Color Primary = Color.FromArgb(33, 78, 60);          // #214E3C Hijau utama Secarik
        public static readonly Color PrimaryHover = Color.FromArgb(50, 100, 77);    // #32644D Hover tombol utama V3
        public static readonly Color PrimarySoft = Color.FromArgb(229, 238, 229);   // #E5EEE5 Sorotan menu aktif & status Selesai
        public static readonly Color SelectedSoft = Color.FromArgb(223, 233, 222);  // #DFE9DE Item daftar terpilih V3
        public static readonly Color Accent = Color.FromArgb(184, 93, 59);          // #B85D3B Terakota V3 (Sedang Dibaca)
        public static readonly Color AccentSoft = Color.FromArgb(247, 235, 226);    // #F7EBE2 Permukaan terakota lembut
        public static readonly Color Ink = Color.FromArgb(37, 44, 38);              // #252C26 Teks utama
        public static readonly Color Muted = Color.FromArgb(104, 116, 106);         // #68746A Teks sekunder & placeholder
        public static readonly Color MutedSoft = Color.FromArgb(235, 236, 230);     // #EBECE6 Latar badge Belum Dibaca / track
        public static readonly Color Danger = Color.FromArgb(160, 48, 40);          // #A03028 Aksi bahaya V3
        public static readonly Color DangerSoft = Color.FromArgb(249, 234, 231);    // #F9EAE7 Hover tombol hapus
        public static readonly Color Slate = Color.FromArgb(82, 107, 120);          // #526B78 Biru abu (Referensi & Catatan)
        public static readonly Color SlateSoft = Color.FromArgb(231, 237, 240);     // #E7EDF0 Latar badge Referensi & ikon Catatan
        public static readonly Color Gold = Color.FromArgb(166, 124, 46);           // #A67C2E Warna simpul Kategori
        public static readonly Color StarGold = Color.FromArgb(177, 138, 67);       // #B18A43 Warna bintang Favorit V3
        public static readonly Color HeroCream = Color.FromArgb(246, 239, 222);     // #F6EFDE Tombol & ilustrasi pada kartu hero
        public static readonly Color HeroCreamHover = Color.FromArgb(237, 228, 206);
        public static readonly Color RowAlt = Color.FromArgb(251, 250, 245);        // #FBFAF5 Baris genap tabel

        // Warna jenis catatan Zettelkasten V3 (Secarik-Preview-V3.html)
        public static readonly Color TypeIde = Color.FromArgb(102, 135, 117);       // #668775 Ide permanen
        public static readonly Color TypeReferensi = Color.FromArgb(177, 140, 89);  // #B18C59 Referensi
        public static readonly Color TypeCepat = Color.FromArgb(174, 105, 99);      // #AE6963 Catatan cepat

        public static Color NoteTypeColor(string? jenis) => NoteTypes.Normalize(jenis) switch
        {
            NoteTypes.Referensi => TypeReferensi,
            NoteTypes.Cepat => TypeCepat,
            _ => TypeIde
        };

        public static Color NoteTypeSoftColor(string? jenis) => NoteTypes.Normalize(jenis) switch
        {
            NoteTypes.Referensi => Color.FromArgb(246, 239, 227),
            NoteTypes.Cepat => Color.FromArgb(248, 236, 234),
            _ => Color.FromArgb(237, 242, 233)
        };

        // ==================== 2. TOKEN UKURAN LAYOUT (BASIS 96 DPI) ====================

        public const int HeaderHeight = 72;
        public const int FooterHeight = 34;
        public const int PageMarginX = 32;
        public const int PageMarginY = 20;
        public const int CardGap = 18;
        public const int CardPadding = 22;
        public const int PanelRadius = 18;
        public const int HeroRadius = 18;
        public const int ButtonRadius = 10;
        public const int InputRadius = 10;
        public const int InputHeight = 40;

        // ==================== 3. TIPOGRAFI & KONSTANTA STATUS ====================

        private static Font CreateUiFont(float sizePt, bool semibold = false, bool bold = false)
        {
            if (semibold)
            {
                try
                {
                    var f = new Font("Segoe UI Semibold", sizePt, FontStyle.Regular);
                    if (string.Equals(f.Name, "Segoe UI Semibold", StringComparison.OrdinalIgnoreCase))
                        return f;
                    f.Dispose();
                }
                catch { }
                return new Font("Segoe UI", sizePt, FontStyle.Bold);
            }
            return new Font("Segoe UI", sizePt, bold ? FontStyle.Bold : FontStyle.Regular);
        }

        public static readonly Font Brand = new Font("Georgia", 17.5F, FontStyle.Regular);
        public static readonly Font Heading = new Font("Georgia", 22.5F, FontStyle.Regular);
        public static readonly Font HeroHeading = new Font("Georgia", 23.5F, FontStyle.Regular);
        public static readonly Font DialogHeading = new Font("Georgia", 19.5F, FontStyle.Regular);
        public static readonly Font SubHeading = CreateUiFont(13F, semibold: true);
        public static readonly Font CardHeading = CreateUiFont(11F, semibold: true);
        public static readonly Font Metric = new Font("Georgia", 20.5F, FontStyle.Regular);
        public static readonly Font MetricSmall = new Font("Georgia", 18.5F, FontStyle.Regular);
        public static readonly Font Body = CreateUiFont(10F);
        public static readonly Font BodyMedium = CreateUiFont(10F, semibold: true);
        public static readonly Font BodyBold = CreateUiFont(10F, bold: true);
        public static readonly Font Small = CreateUiFont(9F);
        public static readonly Font SmallBold = CreateUiFont(9F, semibold: true);
        public static readonly Font Badge = CreateUiFont(8.5F, semibold: true);
        public static readonly Font Mono = new Font("Consolas", 9.5F);
        public static readonly Font EditorTitle = new Font("Georgia", 24F, FontStyle.Regular);
        public static readonly Font EditorH2 = new Font("Georgia", 16.5F, FontStyle.Regular);
        public static readonly Font EditorBody = CreateUiFont(12F);
        public static readonly Font EditorBodyFocus = CreateUiFont(13F);
        public static readonly Font EditorQuote = new Font("Georgia", 11.5F, FontStyle.Italic);

        /// <summary>Daftar baku 4 status bacaan yang dipakai di seluruh modul aplikasi.</summary>
        public static readonly string[] StatusBaca = { "Belum Dibaca", "Sedang Dibaca", "Selesai", "Referensi" };

        // ==================== 4. UTILITAS DPI, GRAFIS GDI+ & LENCANA STATUS ====================

        /// <summary>Bernilai true saat dibuka di Visual Studio Designer untuk mencegah eksekusi query SQLite.</summary>
        public static bool IsDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        /// <summary>Mengonversi ukuran piksel basis 96 DPI menjadi ukuran proporsional sesuai DPI kontrol.</summary>
        public static int S(Control c, int value) => (int)Math.Round(value * (c.DeviceDpi > 0 ? c.DeviceDpi : 96) / 96f);

        /// <summary>Mengonversi ukuran float basis 96 DPI menjadi float terskala DPI.</summary>
        public static float Sf(Control c, float value) => value * (c.DeviceDpi > 0 ? c.DeviceDpi : 96) / 96f;

        /// <summary>Mengambil warna latar kontainer induk yang tidak transparan agar sudut membulat bersih.</summary>
        public static Color ParentColor(Control c)
        {
            Control? p = c.Parent;
            while (p != null)
            {
                if (p.BackColor.A == 255) return p.BackColor;
                p = p.Parent;
            }
            return Canvas;
        }

        /// <summary>Membentuk jalur geometri GDI+ persegi panjang bersudut membulat untuk FillPath/DrawPath.</summary>
        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            if (r.Width <= 0 || r.Height <= 0)
            {
                path.AddRectangle(new Rectangle(r.X, r.Y, Math.Max(1, r.Width), Math.Max(1, r.Height)));
                return path;
            }
            if (radius <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d < 2)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>Memetakan teks status bacaan ke warna teks semantik.</summary>
        public static Color StatusColor(string? status) => status switch
        {
            "Selesai" => Primary,
            "Sedang Dibaca" => Accent,
            "Referensi" => Slate,
            _ => Muted
        };

        /// <summary>Memetakan teks status bacaan ke warna latar pil/lencana semantik.</summary>
        public static Color StatusBackColor(string? status) => status switch
        {
            "Selesai" => PrimarySoft,
            "Sedang Dibaca" => AccentSoft,
            "Referensi" => SlateSoft,
            _ => MutedSoft
        };

        /// <summary>Menghitung ukuran pil lencana status agar teks tidak pernah terpotong.</summary>
        public static Size MeasureStatusBadge(Control dpiSource, string? status)
        {
            string label = string.IsNullOrWhiteSpace(status) ? "Belum Dibaca" : status;
            Size textSz = TextRenderer.MeasureText(label, Badge, new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            return new Size(textSz.Width + S(dpiSource, 24), Math.Max(S(dpiSource, 26), textSz.Height + S(dpiSource, 8)));
        }

        /// <summary>Menggambar lencana status berbentuk pil membulat beserta label teksnya.</summary>
        public static void DrawStatusBadge(Graphics g, Control dpiSource, string? status, Rectangle bounds)
        {
            if (bounds.Width < 4 || bounds.Height < 4) return;
            string label = string.IsNullOrWhiteSpace(status) ? "Belum Dibaca" : status;
            Color bg = StatusBackColor(label);
            Color fg = StatusColor(label);

            var prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using (var path = RoundRect(r, bounds.Height / 2))
            using (var fill = new SolidBrush(bg))
            {
                g.FillPath(fill, path);
            }
            g.SmoothingMode = prev;

            TextRenderer.DrawText(g, label, Badge, bounds, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }

        // ==================== 5. STYLING DATAGRIDVIEW ====================

        /// <summary>Menerapkan gaya tabel bersih seragam pada DataGridView.</summary>
        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Surface;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersDefaultCellStyle.BackColor = Surface;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
            g.ColumnHeadersDefaultCellStyle.Font = SmallBold;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Surface;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = S(g, 42);
            g.CellPainting += (s, e) =>
            {
                if (e.RowIndex == -1 && e.Graphics != null)
                {
                    e.PaintBackground(e.ClipBounds, false);
                    e.PaintContent(e.ClipBounds);
                    using var pen = new Pen(Border);
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                    e.Handled = true;
                }
            };
            g.RowHeadersVisible = false;
            g.DefaultCellStyle.BackColor = Surface;
            g.DefaultCellStyle.ForeColor = Ink;
            g.DefaultCellStyle.Font = Body;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 246, 241);
            g.DefaultCellStyle.SelectionForeColor = Ink;
            g.DefaultCellStyle.Padding = new Padding(12, 0, 12, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Surface;
            g.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 246, 241);
            g.AlternatingRowsDefaultCellStyle.SelectionForeColor = Ink;
            g.RowTemplate.Height = S(g, 58);
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.AllowUserToOrderColumns = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>Mendaftarkan lukisan pil status pada kolom status DataGridView.</summary>
        public static void ApplyStatusFormatting(DataGridView g, DataGridViewColumn col)
        {
            g.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != col.Index || e.Graphics == null) return;
                e.PaintBackground(e.ClipBounds, true);
                string st = e.Value as string ?? "Belum Dibaca";
                Size pillSz = MeasureStatusBadge(g, st);
                int w = Math.Min(pillSz.Width, Math.Max(20, e.CellBounds.Width - S(g, 16)));
                int h = Math.Min(pillSz.Height, Math.Max(18, e.CellBounds.Height - S(g, 12)));
                int x = e.CellBounds.X + S(g, 12);
                int y = e.CellBounds.Y + (e.CellBounds.Height - h) / 2;
                DrawStatusBadge(e.Graphics, g, st, new Rectangle(x, y, w, h));
                e.Handled = true;
            };
        }

        // ==================== 6. UTILITAS PARSING & FORMAT TANGGAL ====================

        /// <summary>Mengurai string tanggal ISO-8601 dari SQLite menggunakan InvariantCulture.</summary>
        public static DateTime? ParseDate(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            return DateTime.TryParse(text, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var d) ? d : null;
        }

        /// <summary>Memformat tanggal SQLite menjadi tampilan ringkas berbahasa Indonesia (contoh: "24 Des 2026").</summary>
        public static string FormatTanggal(string? text)
        {
            var d = ParseDate(text);
            return d.HasValue ? d.Value.ToString("d MMM yyyy", new CultureInfo("id-ID")) : "-";
        }

        /// <summary>Memformat tanggal sistem hari ini secara lengkap dalam bahasa Indonesia (contoh: "Jumat, 25 Desember 2026").</summary>
        public static string FormatHariIniLengkap()
        {
            var id = new CultureInfo("id-ID");
            string s = DateTime.Now.ToString("dddd, d MMMM yyyy", id);
            return s.Length > 0 ? char.ToUpper(s[0], id) + s[1..] : s;
        }
    }
}
