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
        // ===== Palet warna =====
        public static readonly Color Canvas = Color.FromArgb(251, 249, 245);        // kertas hangat
        public static readonly Color Sidebar = Color.FromArgb(242, 239, 233);       // pasir lembut
        public static readonly Color Surface = Color.White;                         // kartu & tabel
        public static readonly Color Border = Color.FromArgb(228, 223, 213);        // garis tipis
        public static readonly Color BorderStrong = Color.FromArgb(205, 198, 185);
        public static readonly Color Primary = Color.FromArgb(30, 77, 59);          // British Library Green
        public static readonly Color PrimaryHover = Color.FromArgb(42, 102, 79);
        public static readonly Color PrimarySoft = Color.FromArgb(226, 236, 230);
        public static readonly Color Accent = Color.FromArgb(184, 93, 59);          // Terracotta
        public static readonly Color AccentSoft = Color.FromArgb(247, 232, 225);
        public static readonly Color Ink = Color.FromArgb(35, 32, 29);              // espresso
        public static readonly Color Muted = Color.FromArgb(110, 103, 95);
        public static readonly Color Danger = Color.FromArgb(160, 48, 40);
        public static readonly Color DangerSoft = Color.FromArgb(250, 235, 232);
        public static readonly Color Slate = Color.FromArgb(95, 122, 138);
        public static readonly Color RowAlt = Color.FromArgb(252, 251, 248);

        // ===== Tipografi =====
        public static readonly Font Body = new Font("Segoe UI", 9.75F);
        public static readonly Font BodyBold = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        public static readonly Font Small = new Font("Segoe UI", 8.75F);
        public static readonly Font SmallBold = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        public static readonly Font Heading = new Font("Georgia", 21F, FontStyle.Bold);
        public static readonly Font SubHeading = new Font("Georgia", 13F, FontStyle.Bold);
        public static readonly Font Metric = new Font("Georgia", 24F, FontStyle.Bold);
        public static readonly Font Mono = new Font("Consolas", 9.5F);

        public static readonly string[] StatusBaca = { "Belum Dibaca", "Sedang Dibaca", "Selesai", "Referensi" };

        public static bool IsDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime;

        /// <summary>Skala piksel sesuai DPI kontrol (basis 96 DPI).</summary>
        public static int S(Control c, int value) => (int)Math.Round(value * c.DeviceDpi / 96f);

        public static Color ParentColor(Control c) => c.Parent?.BackColor ?? Canvas;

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

        public static Color StatusColor(string? status) => status switch
        {
            "Selesai" => Primary,
            "Sedang Dibaca" => Accent,
            "Referensi" => Slate,
            _ => Muted
        };

        /// <summary>Memberi gaya tabel bergaya katalog perpustakaan.</summary>
        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Surface;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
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

        /// <summary>Mewarnai kolom status sesuai nilainya.</summary>
        public static void ApplyStatusFormatting(DataGridView g, DataGridViewColumn col)
        {
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == col.Index && e.Value is string st && e.CellStyle != null)
                {
                    var c = StatusColor(st);
                    e.CellStyle.ForeColor = c;
                    e.CellStyle.SelectionForeColor = c;
                    e.CellStyle.Font = BodyBold;
                }
            };
        }

        public static DateTime? ParseDate(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            return DateTime.TryParse(text, System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var d) ? d : null;
        }

        public static string FormatTanggal(string? text)
        {
            var d = ParseDate(text);
            return d.HasValue ? d.Value.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("id-ID")) : "-";
        }
    }
}
