// ============================================================================
// FILE        : UiIcons.cs
// PERAN       : Pelukis ikon vektor garis GDI+ (18–22px, bebas font online/emoji)
//               serta generator sampul buku tipografi deterministik lokal.
// DAFTAR ISI  :
//   1. IconKind          : Enumerasi seluruh ikon antarmuka Secarik
//   2. UiIcons           : Draw() & DrawLogoBadge() berbasis GraphicsPath/GDI+
//   3. BookCoverRenderer : Palet warna deterministik, DrawCover(), DrawHeroBooks()
// TERKAIT     : Theme.cs, CustomControls.cs, Form1.cs, UC_*.cs, FormDetailBuku.cs
// ============================================================================

using System.Drawing.Drawing2D;

namespace AppPerpustakaan
{
    /// <summary>Jenis ikon garis vektor yang digambar secara lokal menggunakan GDI+.</summary>
    public enum IconKind
    {
        None,
        LogoBook,
        Grid,
        Bookshelf,
        NoteEdit,
        Target,
        BarChart,
        GraphNodes,
        Search,
        Settings,
        OpenBook,
        CheckCircle,
        Check,
        Plus,
        ArrowRight,
        ArrowUpRight,
        ArrowDownLeft,
        ArrowLeft,
        Document,
        List,
        EditPencil,
        MoreHorizontal,
        Trash,
        SaveFloppy,
        Folder,
        PdfUpload,
        Database,
        Tag,
        Expand,
        Collapse,
        Close,
        Link,
        Info,
        Home,
        Menu,
        Star,
        StarFilled,
        Inbox,
        Eye,
        FocusCorners,
        PanelRight,
        Quote,
        Sort,
        Clock,
        ChevronDown,
        ChevronUp
    }

    /// <summary>Renderer ikon garis vektor GDI+ yang tajam di berbagai skala DPI Windows.</summary>
    public static class UiIcons
    {
        /// <summary>Menggambar lencana logo hijau bundar-persegi dengan ikon buku terbuka berwarna putih.</summary>
        public static void DrawLogoBadge(Graphics g, Rectangle bounds)
        {
            if (bounds.Width < 8 || bounds.Height < 8) return;
            var prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var r = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            int rad = Math.Max(6, bounds.Width * 28 / 100);
            using (var path = Theme.RoundRect(r, rad))
            using (var fill = new SolidBrush(Theme.Primary))
            {
                g.FillPath(fill, path);
            }

            int pad = Math.Max(5, bounds.Width * 23 / 100);
            var iconRect = new Rectangle(bounds.X + pad, bounds.Y + pad,
                bounds.Width - pad * 2, bounds.Height - pad * 2);
            Draw(g, IconKind.OpenBook, iconRect, Color.White, Math.Max(1.6f, bounds.Width / 21f));

            g.SmoothingMode = prev;
        }

        /// <summary>Menggambar satu ikon garis vektor di dalam kotak bounds menggunakan koordinat ternormalisasi 24x24.</summary>
        public static void Draw(Graphics g, IconKind kind, Rectangle bounds, Color color, float strokeWidth = 1.75f)
        {
            if (kind == IconKind.None || bounds.Width < 4 || bounds.Height < 4) return;
            if (kind == IconKind.LogoBook)
            {
                DrawLogoBadge(g, bounds);
                return;
            }

            var prevSmooth = g.SmoothingMode;
            var prevPixel = g.PixelOffsetMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float size = Math.Min(bounds.Width, bounds.Height);
            float ox = bounds.X + (bounds.Width - size) / 2f;
            float oy = bounds.Y + (bounds.Height - size) / 2f;
            float s = size / 24f;

            float X(float v) => ox + v * s;
            float Y(float v) => oy + v * s;
            RectangleF R(float x, float y, float w, float h) => new(X(x), Y(y), Math.Max(0.5f, w * s), Math.Max(0.5f, h * s));

            using var pen = new Pen(color, Math.Max(1.25f, strokeWidth * (size / 20f)))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            switch (kind)
            {
                case IconKind.Grid:
                    DrawRoundBox(g, pen, R(3.5f, 3.5f, 7f, 7f), 1.6f * s);
                    DrawRoundBox(g, pen, R(13.5f, 3.5f, 7f, 7f), 1.6f * s);
                    DrawRoundBox(g, pen, R(3.5f, 13.5f, 7f, 7f), 1.6f * s);
                    DrawRoundBox(g, pen, R(13.5f, 13.5f, 7f, 7f), 1.6f * s);
                    break;

                case IconKind.Bookshelf:
                    DrawRoundBox(g, pen, R(4f, 4.5f, 4f, 15f), 1f * s);
                    DrawRoundBox(g, pen, R(9.5f, 4.5f, 4f, 15f), 1f * s);
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(14.8f), Y(5.2f)),
                            new PointF(X(18.5f), Y(4.4f)),
                            new PointF(X(20.6f), Y(18.8f)),
                            new PointF(X(16.9f), Y(19.6f))
                        });
                        g.DrawPath(pen, p);
                    }
                    break;

                case IconKind.NoteEdit:
                    using (var p = new GraphicsPath())
                    {
                        p.AddLines(new[]
                        {
                            new PointF(X(13f), Y(4f)),
                            new PointF(X(6f), Y(4f)),
                            new PointF(X(6f), Y(20f)),
                            new PointF(X(18f), Y(20f)),
                            new PointF(X(18f), Y(12.5f))
                        });
                        g.DrawPath(pen, p);
                    }
                    g.DrawLine(pen, X(4.3f), Y(8f), X(6.5f), Y(8f));
                    g.DrawLine(pen, X(4.3f), Y(12f), X(6.5f), Y(12f));
                    g.DrawLine(pen, X(4.3f), Y(16f), X(6.5f), Y(16f));
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(17.5f), Y(3.8f)),
                            new PointF(X(20.2f), Y(6.5f)),
                            new PointF(X(13.2f), Y(13.5f)),
                            new PointF(X(10.2f), Y(13.8f)),
                            new PointF(X(10.5f), Y(10.8f))
                        });
                        g.DrawPath(pen, p);
                    }
                    break;

                case IconKind.Target:
                    g.DrawEllipse(pen, R(3.5f, 3.5f, 17f, 17f));
                    g.DrawEllipse(pen, R(7.5f, 7.5f, 9f, 9f));
                    using (var b = new SolidBrush(color))
                        g.FillEllipse(b, R(10.6f, 10.6f, 2.8f, 2.8f));
                    break;

                case IconKind.BarChart:
                    g.DrawLines(pen, new[] { new PointF(X(4f), Y(4.5f)), new PointF(X(4f), Y(19.5f)), new PointF(X(20f), Y(19.5f)) });
                    g.DrawLine(pen, X(8.5f), Y(19.5f), X(8.5f), Y(12f));
                    g.DrawLine(pen, X(13f), Y(19.5f), X(13f), Y(8f));
                    g.DrawLine(pen, X(17.5f), Y(19.5f), X(17.5f), Y(14f));
                    break;

                case IconKind.GraphNodes:
                    DrawRoundBox(g, pen, R(9.5f, 3.5f, 5f, 4.5f), 1.1f * s);
                    DrawRoundBox(g, pen, R(3.5f, 15.5f, 5f, 4.5f), 1.1f * s);
                    DrawRoundBox(g, pen, R(15.5f, 15.5f, 5f, 4.5f), 1.1f * s);
                    g.DrawLine(pen, X(12f), Y(8f), X(12f), Y(12f));
                    g.DrawLine(pen, X(6f), Y(12f), X(18f), Y(12f));
                    g.DrawLine(pen, X(6f), Y(12f), X(6f), Y(15.5f));
                    g.DrawLine(pen, X(18f), Y(12f), X(18f), Y(15.5f));
                    break;

                case IconKind.Search:
                    g.DrawEllipse(pen, R(4f, 4f, 12.5f, 12.5f));
                    g.DrawLine(pen, X(15f), Y(15f), X(20f), Y(20f));
                    break;

                case IconKind.Settings:
                    g.DrawEllipse(pen, R(9f, 9f, 6f, 6f));
                    for (int i = 0; i < 8; i++)
                    {
                        double a = i * Math.PI / 4.0;
                        float cx = 12f + (float)Math.Cos(a) * 6.4f;
                        float cy = 12f + (float)Math.Sin(a) * 6.4f;
                        float ox2 = 12f + (float)Math.Cos(a) * 8.6f;
                        float oy2 = 12f + (float)Math.Sin(a) * 8.6f;
                        g.DrawLine(pen, X(cx), Y(cy), X(ox2), Y(oy2));
                    }
                    g.DrawEllipse(pen, R(5.4f, 5.4f, 13.2f, 13.2f));
                    break;

                case IconKind.OpenBook:
                    // Dua halaman buku terbuka simetris
                    using (var left = new GraphicsPath())
                    {
                        left.AddLines(new[]
                        {
                            new PointF(X(12f), Y(6.2f)),
                            new PointF(X(9f), Y(5f)),
                            new PointF(X(3.5f), Y(5.4f)),
                            new PointF(X(3.5f), Y(18.4f)),
                            new PointF(X(9f), Y(18f)),
                            new PointF(X(12f), Y(19.3f))
                        });
                        g.DrawPath(pen, left);
                    }
                    using (var right = new GraphicsPath())
                    {
                        right.AddLines(new[]
                        {
                            new PointF(X(12f), Y(6.2f)),
                            new PointF(X(15f), Y(5f)),
                            new PointF(X(20.5f), Y(5.4f)),
                            new PointF(X(20.5f), Y(18.4f)),
                            new PointF(X(15f), Y(18f)),
                            new PointF(X(12f), Y(19.3f))
                        });
                        g.DrawPath(pen, right);
                    }
                    g.DrawLine(pen, X(12f), Y(6.3f), X(12f), Y(19.2f));
                    break;

                case IconKind.CheckCircle:
                    g.DrawEllipse(pen, R(3.5f, 3.5f, 17f, 17f));
                    g.DrawLines(pen, new[]
                    {
                        new PointF(X(8.3f), Y(12.3f)),
                        new PointF(X(11f), Y(15f)),
                        new PointF(X(16f), Y(9.6f))
                    });
                    break;

                case IconKind.Check:
                    g.DrawLines(pen, new[]
                    {
                        new PointF(X(5f), Y(12.5f)),
                        new PointF(X(10f), Y(17.5f)),
                        new PointF(X(19.5f), Y(7.5f))
                    });
                    break;

                case IconKind.Plus:
                    g.DrawLine(pen, X(12f), Y(5.2f), X(12f), Y(18.8f));
                    g.DrawLine(pen, X(5.2f), Y(12f), X(18.8f), Y(12f));
                    break;

                case IconKind.ArrowRight:
                    g.DrawLine(pen, X(5f), Y(12f), X(19f), Y(12f));
                    g.DrawLines(pen, new[]
                    {
                        new PointF(X(13.5f), Y(6.8f)),
                        new PointF(X(19f), Y(12f)),
                        new PointF(X(13.5f), Y(17.2f))
                    });
                    break;

                case IconKind.ArrowLeft:
                    g.DrawLine(pen, X(19f), Y(12f), X(5f), Y(12f));
                    g.DrawLines(pen, new[]
                    {
                        new PointF(X(10.5f), Y(6.8f)),
                        new PointF(X(5f), Y(12f)),
                        new PointF(X(10.5f), Y(17.2f))
                    });
                    break;

                case IconKind.ArrowUpRight:
                    g.DrawLine(pen, X(6.5f), Y(17.5f), X(17.5f), Y(6.5f));
                    g.DrawLines(pen, new[]
                    {
                        new PointF(X(9.5f), Y(6.5f)),
                        new PointF(X(17.5f), Y(6.5f)),
                        new PointF(X(17.5f), Y(14.5f))
                    });
                    break;

                case IconKind.ArrowDownLeft:
                    g.DrawLine(pen, X(17.5f), Y(6.5f), X(6.5f), Y(17.5f));
                    g.DrawLines(pen, new[]
                    {
                        new PointF(X(6.5f), Y(9.5f)),
                        new PointF(X(6.5f), Y(17.5f)),
                        new PointF(X(14.5f), Y(17.5f))
                    });
                    break;

                case IconKind.Document:
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(6f), Y(3.5f)),
                            new PointF(X(14f), Y(3.5f)),
                            new PointF(X(18f), Y(7.5f)),
                            new PointF(X(18f), Y(20.5f)),
                            new PointF(X(6f), Y(20.5f))
                        });
                        g.DrawPath(pen, p);
                    }
                    g.DrawLines(pen, new[] { new PointF(X(14f), Y(3.5f)), new PointF(X(14f), Y(7.5f)), new PointF(X(18f), Y(7.5f)) });
                    g.DrawLine(pen, X(9f), Y(11.5f), X(15f), Y(11.5f));
                    g.DrawLine(pen, X(9f), Y(15.5f), X(15f), Y(15.5f));
                    break;

                case IconKind.List:
                    using (var b = new SolidBrush(color))
                    {
                        g.FillEllipse(b, R(3.5f, 5.5f, 2.2f, 2.2f));
                        g.FillEllipse(b, R(3.5f, 10.9f, 2.2f, 2.2f));
                        g.FillEllipse(b, R(3.5f, 16.3f, 2.2f, 2.2f));
                    }
                    g.DrawLine(pen, X(8.2f), Y(6.6f), X(20f), Y(6.6f));
                    g.DrawLine(pen, X(8.2f), Y(12f), X(20f), Y(12f));
                    g.DrawLine(pen, X(8.2f), Y(17.4f), X(20f), Y(17.4f));
                    break;

                case IconKind.EditPencil:
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(16.5f), Y(3.8f)),
                            new PointF(X(20.2f), Y(7.5f)),
                            new PointF(X(8.5f), Y(19.2f)),
                            new PointF(X(4.2f), Y(20f)),
                            new PointF(X(5f), Y(15.7f))
                        });
                        g.DrawPath(pen, p);
                    }
                    g.DrawLine(pen, X(14.2f), Y(6.1f), X(17.9f), Y(9.8f));
                    break;

                case IconKind.MoreHorizontal:
                    using (var b = new SolidBrush(color))
                    {
                        g.FillEllipse(b, R(4.2f, 10.5f, 3f, 3f));
                        g.FillEllipse(b, R(10.5f, 10.5f, 3f, 3f));
                        g.FillEllipse(b, R(16.8f, 10.5f, 3f, 3f));
                    }
                    break;

                case IconKind.Trash:
                    g.DrawLine(pen, X(4.5f), Y(6.5f), X(19.5f), Y(6.5f));
                    g.DrawLines(pen, new[]
                    {
                        new PointF(X(9f), Y(6.5f)),
                        new PointF(X(9f), Y(4.2f)),
                        new PointF(X(15f), Y(4.2f)),
                        new PointF(X(15f), Y(6.5f))
                    });
                    DrawRoundBox(g, pen, R(6.5f, 6.5f, 11f, 13.5f), 1.6f * s);
                    g.DrawLine(pen, X(10.2f), Y(10.2f), X(10.2f), Y(16.3f));
                    g.DrawLine(pen, X(13.8f), Y(10.2f), X(13.8f), Y(16.3f));
                    break;

                case IconKind.SaveFloppy:
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(4.5f), Y(4.5f)),
                            new PointF(X(16.5f), Y(4.5f)),
                            new PointF(X(19.5f), Y(7.5f)),
                            new PointF(X(19.5f), Y(19.5f)),
                            new PointF(X(4.5f), Y(19.5f))
                        });
                        g.DrawPath(pen, p);
                    }
                    DrawRoundBox(g, pen, R(8f, 4.5f, 7f, 4.8f), 0.8f * s);
                    DrawRoundBox(g, pen, R(7.5f, 13f, 9f, 6.5f), 0.8f * s);
                    break;

                case IconKind.Folder:
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(3.5f), Y(6f)),
                            new PointF(X(9.5f), Y(6f)),
                            new PointF(X(11.5f), Y(8.3f)),
                            new PointF(X(20.5f), Y(8.3f)),
                            new PointF(X(20.5f), Y(18.5f)),
                            new PointF(X(3.5f), Y(18.5f))
                        });
                        g.DrawPath(pen, p);
                    }
                    break;

                case IconKind.PdfUpload:
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(5.5f), Y(3.5f)),
                            new PointF(X(14.5f), Y(3.5f)),
                            new PointF(X(18.5f), Y(7.5f)),
                            new PointF(X(18.5f), Y(20.5f)),
                            new PointF(X(5.5f), Y(20.5f))
                        });
                        g.DrawPath(pen, p);
                    }
                    g.DrawLines(pen, new[] { new PointF(X(14.5f), Y(3.5f)), new PointF(X(14.5f), Y(7.5f)), new PointF(X(18.5f), Y(7.5f)) });
                    g.DrawLine(pen, X(12f), Y(16.8f), X(12f), Y(10.5f));
                    g.DrawLines(pen, new[] { new PointF(X(9.3f), Y(13.2f)), new PointF(X(12f), Y(10.5f)), new PointF(X(14.7f), Y(13.2f)) });
                    break;

                case IconKind.Database:
                    g.DrawEllipse(pen, R(5f, 4f, 14f, 5f));
                    g.DrawLine(pen, X(5f), Y(6.5f), X(5f), Y(17.5f));
                    g.DrawLine(pen, X(19f), Y(6.5f), X(19f), Y(17.5f));
                    g.DrawArc(pen, R(5f, 9.5f, 14f, 5f), 0, 180);
                    g.DrawArc(pen, R(5f, 15f, 14f, 5f), 0, 180);
                    break;

                case IconKind.Tag:
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(4f), Y(4f)),
                            new PointF(X(12.2f), Y(4f)),
                            new PointF(X(20f), Y(11.8f)),
                            new PointF(X(11.8f), Y(20f)),
                            new PointF(X(4f), Y(12.2f))
                        });
                        g.DrawPath(pen, p);
                    }
                    using (var b = new SolidBrush(color))
                        g.FillEllipse(b, R(7.2f, 7.2f, 2.4f, 2.4f));
                    break;

                case IconKind.Expand:
                    g.DrawLines(pen, new[] { new PointF(X(4.5f), Y(9f)), new PointF(X(4.5f), Y(4.5f)), new PointF(X(9f), Y(4.5f)) });
                    g.DrawLines(pen, new[] { new PointF(X(15f), Y(4.5f)), new PointF(X(19.5f), Y(4.5f)), new PointF(X(19.5f), Y(9f)) });
                    g.DrawLines(pen, new[] { new PointF(X(19.5f), Y(15f)), new PointF(X(19.5f), Y(19.5f)), new PointF(X(15f), Y(19.5f)) });
                    g.DrawLines(pen, new[] { new PointF(X(9f), Y(19.5f)), new PointF(X(4.5f), Y(19.5f)), new PointF(X(4.5f), Y(15f)) });
                    break;

                case IconKind.Collapse:
                    g.DrawLines(pen, new[] { new PointF(X(4.5f), Y(9f)), new PointF(X(9f), Y(9f)), new PointF(X(9f), Y(4.5f)) });
                    g.DrawLines(pen, new[] { new PointF(X(15f), Y(4.5f)), new PointF(X(15f), Y(9f)), new PointF(X(19.5f), Y(9f)) });
                    g.DrawLines(pen, new[] { new PointF(X(19.5f), Y(15f)), new PointF(X(15f), Y(15f)), new PointF(X(15f), Y(19.5f)) });
                    g.DrawLines(pen, new[] { new PointF(X(9f), Y(19.5f)), new PointF(X(9f), Y(15f)), new PointF(X(4.5f), Y(15f)) });
                    break;

                case IconKind.Close:
                    g.DrawLine(pen, X(6f), Y(6f), X(18f), Y(18f));
                    g.DrawLine(pen, X(18f), Y(6f), X(6f), Y(18f));
                    break;

                case IconKind.Link:
                    g.DrawArc(pen, R(4f, 8.2f, 9f, 7.6f), 90, 180);
                    g.DrawLine(pen, X(8.5f), Y(8.2f), X(11f), Y(8.2f));
                    g.DrawLine(pen, X(8.5f), Y(15.8f), X(11f), Y(15.8f));
                    g.DrawArc(pen, R(11f, 8.2f, 9f, 7.6f), 270, 180);
                    g.DrawLine(pen, X(13f), Y(8.2f), X(15.5f), Y(8.2f));
                    g.DrawLine(pen, X(13f), Y(15.8f), X(15.5f), Y(15.8f));
                    g.DrawLine(pen, X(9f), Y(12f), X(15f), Y(12f));
                    break;

                case IconKind.Info:
                    g.DrawEllipse(pen, R(3.5f, 3.5f, 17f, 17f));
                    g.DrawLine(pen, X(12f), Y(11f), X(12f), Y(16.5f));
                    using (var b = new SolidBrush(color))
                        g.FillEllipse(b, R(10.8f, 7f, 2.4f, 2.4f));
                    break;

                case IconKind.Home:
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(3.5f), Y(10.5f)),
                            new PointF(X(12f), Y(3.5f)),
                            new PointF(X(20.5f), Y(10.5f)),
                            new PointF(X(20.5f), Y(20f)),
                            new PointF(X(14.8f), Y(20f)),
                            new PointF(X(14.8f), Y(13.8f)),
                            new PointF(X(9.2f), Y(13.8f)),
                            new PointF(X(9.2f), Y(20f)),
                            new PointF(X(3.5f), Y(20f))
                        });
                        g.DrawPath(pen, p);
                    }
                    break;

                case IconKind.Menu:
                    g.DrawLine(pen, X(4f), Y(6.5f), X(20f), Y(6.5f));
                    g.DrawLine(pen, X(4f), Y(12f), X(20f), Y(12f));
                    g.DrawLine(pen, X(4f), Y(17.5f), X(20f), Y(17.5f));
                    break;

                case IconKind.Star:
                case IconKind.StarFilled:
                    {
                        var pts = new PointF[10];
                        for (int i = 0; i < 10; i++)
                        {
                            double rad = (i * 36.0 - 90.0) * Math.PI / 180.0;
                            float rr = (i % 2 == 0) ? 8.8f : 3.9f;
                            pts[i] = new PointF(X(12f + (float)(Math.Cos(rad) * rr)), Y(12.4f + (float)(Math.Sin(rad) * rr)));
                        }
                        using var p = new GraphicsPath();
                        p.AddPolygon(pts);
                        if (kind == IconKind.StarFilled)
                        {
                            using var fill = new SolidBrush(Color.FromArgb(228, 187, 106));
                            g.FillPath(fill, p);
                        }
                        g.DrawPath(pen, p);
                    }
                    break;

                case IconKind.Inbox:
                    using (var p = new GraphicsPath())
                    {
                        p.AddPolygon(new[]
                        {
                            new PointF(X(3.5f), Y(13f)),
                            new PointF(X(6.2f), Y(4.5f)),
                            new PointF(X(17.8f), Y(4.5f)),
                            new PointF(X(20.5f), Y(13f)),
                            new PointF(X(20.5f), Y(19.5f)),
                            new PointF(X(3.5f), Y(19.5f))
                        });
                        g.DrawPath(pen, p);
                    }
                    g.DrawLines(pen, new[]
                    {
                        new PointF(X(3.7f), Y(13f)),
                        new PointF(X(8.8f), Y(13f)),
                        new PointF(X(10f), Y(15.6f)),
                        new PointF(X(14f), Y(15.6f)),
                        new PointF(X(15.2f), Y(13f)),
                        new PointF(X(20.3f), Y(13f))
                    });
                    break;

                case IconKind.Eye:
                    using (var p = new GraphicsPath())
                    {
                        p.AddBezier(X(2.5f), Y(12f), X(7.5f), Y(5.2f), X(16.5f), Y(5.2f), X(21.5f), Y(12f));
                        p.AddBezier(X(21.5f), Y(12f), X(16.5f), Y(18.8f), X(7.5f), Y(18.8f), X(2.5f), Y(12f));
                        g.DrawPath(pen, p);
                    }
                    g.DrawEllipse(pen, R(9.2f, 9.2f, 5.6f, 5.6f));
                    break;

                case IconKind.FocusCorners:
                    g.DrawLines(pen, new[] { new PointF(X(4f), Y(9f)), new PointF(X(4f), Y(4f)), new PointF(X(9f), Y(4f)) });
                    g.DrawLines(pen, new[] { new PointF(X(15f), Y(4f)), new PointF(X(20f), Y(4f)), new PointF(X(20f), Y(9f)) });
                    g.DrawLines(pen, new[] { new PointF(X(4f), Y(15f)), new PointF(X(4f), Y(20f)), new PointF(X(9f), Y(20f)) });
                    g.DrawLines(pen, new[] { new PointF(X(15f), Y(20f)), new PointF(X(20f), Y(20f)), new PointF(X(20f), Y(15f)) });
                    break;

                case IconKind.PanelRight:
                    DrawRoundBox(g, pen, R(3.5f, 4.5f, 17f, 15f), 1.8f * s);
                    g.DrawLine(pen, X(14.8f), Y(4.8f), X(14.8f), Y(19.2f));
                    break;

                case IconKind.Quote:
                    DrawRoundBox(g, pen, R(4f, 6.5f, 6f, 5.5f), 1.2f * s);
                    g.DrawLines(pen, new[] { new PointF(X(10f), Y(11.5f)), new PointF(X(9.5f), Y(15.5f)), new PointF(X(6.5f), Y(17.5f)) });
                    DrawRoundBox(g, pen, R(14f, 6.5f, 6f, 5.5f), 1.2f * s);
                    g.DrawLines(pen, new[] { new PointF(X(20f), Y(11.5f)), new PointF(X(19.5f), Y(15.5f)), new PointF(X(16.5f), Y(17.5f)) });
                    break;

                case IconKind.Sort:
                    g.DrawLine(pen, X(4f), Y(6.5f), X(19.5f), Y(6.5f));
                    g.DrawLine(pen, X(4f), Y(12f), X(14.5f), Y(12f));
                    g.DrawLine(pen, X(4f), Y(17.5f), X(9.5f), Y(17.5f));
                    break;

                case IconKind.Clock:
                    g.DrawEllipse(pen, R(3.5f, 3.5f, 17f, 17f));
                    g.DrawLines(pen, new[] { new PointF(X(12f), Y(7.2f)), new PointF(X(12f), Y(12.2f)), new PointF(X(15.6f), Y(14.2f)) });
                    break;

                case IconKind.ChevronDown:
                    g.DrawLines(pen, new[] { new PointF(X(6.5f), Y(9.5f)), new PointF(X(12f), Y(15f)), new PointF(X(17.5f), Y(9.5f)) });
                    break;

                case IconKind.ChevronUp:
                    g.DrawLines(pen, new[] { new PointF(X(6.5f), Y(14.5f)), new PointF(X(12f), Y(9f)), new PointF(X(17.5f), Y(14.5f)) });
                    break;
            }

            g.SmoothingMode = prevSmooth;
            g.PixelOffsetMode = prevPixel;
        }

        private static void DrawRoundBox(Graphics g, Pen pen, RectangleF r, float radius)
        {
            var ri = new Rectangle((int)Math.Round(r.X), (int)Math.Round(r.Y),
                Math.Max(2, (int)Math.Round(r.Width)), Math.Max(2, (int)Math.Round(r.Height)));
            using var path = Theme.RoundRect(ri, Math.Max(1, (int)Math.Round(radius)));
            g.DrawPath(pen, path);
        }
    }

    // ==================== 3. SAMPUL BUKU TIPOGRAFI DETERMINISTIK ====================

    /// <summary>
    /// Membuat sampul buku tipografi lokal secara deterministik dari judul dan penulis
    /// (lengkap dengan palet warna perpustakaan, lipatan punggung buku, dan ornamen busur konsentris).
    /// </summary>
    public static class BookCoverRenderer
    {
        private static readonly (Color Cover, Color Stage, Color Ring)[] Palettes =
        {
            (Color.FromArgb(31, 78, 61),   Color.FromArgb(230, 236, 232), Color.FromArgb(140, 214, 224, 210)), // Hijau hutan
            (Color.FromArgb(73, 102, 121), Color.FromArgb(232, 236, 240), Color.FromArgb(140, 214, 225, 234)), // Biru batu tulis
            (Color.FromArgb(169, 114, 60), Color.FromArgb(245, 237, 226), Color.FromArgb(145, 238, 218, 192)), // Oker hangat
            (Color.FromArgb(152, 76, 53),  Color.FromArgb(244, 233, 229), Color.FromArgb(145, 234, 202, 191)), // Terakota
            (Color.FromArgb(44, 76, 85),   Color.FromArgb(230, 236, 237), Color.FromArgb(140, 204, 221, 224)), // Petrol gelap
            (Color.FromArgb(109, 119, 68), Color.FromArgb(236, 238, 228), Color.FromArgb(145, 222, 226, 196)), // Zaitun klasik
            (Color.FromArgb(106, 87, 120), Color.FromArgb(237, 234, 241), Color.FromArgb(140, 220, 212, 228))  // Plum lembut
        };

        /// <summary>Menentukan pasangan warna sampul dan warna panggung belakang secara deterministik berdasarkan judul &amp; penulis.</summary>
        public static (Color Cover, Color Stage, Color Ring) GetPalette(string? judul, string? penulis)
        {
            string key = ((judul ?? "").Trim() + "|" + (penulis ?? "").Trim()).ToLowerInvariant();
            uint hash = 2166136261;
            foreach (char ch in key)
            {
                hash ^= ch;
                hash *= 16777619;
            }
            return Palettes[(int)(hash % (uint)Palettes.Length)];
        }

        /// <summary>Menggambar sampul buku tipografi lokal pada ukuran apa pun (thumbnail kecil, kartu koleksi, maupun dialog detail).</summary>
        public static void DrawCover(Graphics g, Rectangle bounds, string? judul, string? penulis)
        {
            if (bounds.Width < 12 || bounds.Height < 16) return;
            var prevSmooth = g.SmoothingMode;
            var prevClip = g.Clip;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var (coverColor, _, ringColor) = GetPalette(judul, penulis);
            int rad = Math.Max(3, Math.Min(8, bounds.Width / 12));

            // Bayangan tipis di bawah sampul untuk ukuran kartu & detail
            if (bounds.Width >= 60)
            {
                var shadowRect = new Rectangle(bounds.X + 2, bounds.Y + 3, bounds.Width - 2, bounds.Height - 2);
                using var shadowPath = Theme.RoundRect(shadowRect, rad);
                using var shadowBrush = new SolidBrush(Color.FromArgb(24, 25, 30, 26));
                g.FillPath(shadowBrush, shadowPath);
            }

            var coverRect = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            using var coverPath = Theme.RoundRect(coverRect, rad);
            using (var fill = new SolidBrush(coverColor))
                g.FillPath(fill, coverPath);

            // Kliping agar ornamen busur & teks selalu rapi di dalam batas sampul
            g.SetClip(coverPath, CombineMode.Intersect);

            // Efek lipatan punggung buku (spine) di tepi kiri
            int spineX = bounds.X + Math.Max(3, bounds.Width / 13);
            using (var spinePen = new Pen(Color.FromArgb(45, 0, 0, 0), 1f))
                g.DrawLine(spinePen, spineX, bounds.Y + 1, spineX, bounds.Bottom - 1);
            using (var hiPen = new Pen(Color.FromArgb(28, 255, 255, 255), 1f))
                g.DrawLine(hiPen, spineX + 1, bounds.Y + 1, spineX + 1, bounds.Bottom - 1);

            // Ornamen lingkaran konsentris khas Secarik di bagian bawah sampul
            float cx = bounds.X + bounds.Width * 0.48f;
            float cy = bounds.Y + bounds.Height * 0.78f;
            int rings = bounds.Width < 45 ? 3 : 7;
            float maxR = bounds.Width * 0.46f;
            using (var arcPen = new Pen(ringColor, bounds.Width < 45 ? 0.85f : 1.05f))
            {
                for (int i = 1; i <= rings; i++)
                {
                    float r = maxR * i / rings;
                    if (r >= 2f)
                        g.DrawEllipse(arcPen, cx - r, cy - r, r * 2f, r * 2f);
                }
            }

            // Tipografi judul (atas) & penulis (bawah)
            string cleanTitle = string.IsNullOrWhiteSpace(judul) ? "Tanpa Judul" : judul.Trim();
            string cleanAuthor = string.IsNullOrWhiteSpace(penulis) ? "" : penulis.Split(',', ';')[0].Trim();

            int padL = Math.Max(4, bounds.Width / 8);
            int padR = Math.Max(3, bounds.Width / 11);
            int padT = Math.Max(3, bounds.Height / 12);
            int textW = Math.Max(6, bounds.Width - padL - padR);

            if (bounds.Width >= 48)
            {
                float titlePt = Math.Clamp(bounds.Width * 0.082f, 6.2f, 11.5f);
                using var titleFont = new Font("Georgia", titlePt, FontStyle.Bold);
                var titleRect = new Rectangle(bounds.X + padL, bounds.Y + padT, textW, (int)(bounds.Height * 0.50f));
                TextRenderer.DrawText(g, cleanTitle, titleFont, titleRect, Color.FromArgb(250, 249, 244),
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

                if (!string.IsNullOrEmpty(cleanAuthor) && bounds.Width >= 64)
                {
                    float authorPt = Math.Clamp(bounds.Width * 0.062f, 5.5f, 8.2f);
                    using var authorFont = new Font("Segoe UI", authorPt, FontStyle.Regular);
                    int ah = Math.Max(11, (int)(authorPt * 2.2f));
                    var authorRect = new Rectangle(bounds.X + padL, bounds.Bottom - ah - Math.Max(3, padT / 2), textW, ah);
                    TextRenderer.DrawText(g, cleanAuthor, authorFont, authorRect, Color.FromArgb(232, 236, 230),
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                }
            }
            else
            {
                // Mode thumbnail mini (30x42): tampilkan kata pendek atau garis aksen judul agar tetap terbaca bersih
                using var miniFont = new Font("Georgia", 5.5F, FontStyle.Bold);
                var miniRect = new Rectangle(bounds.X + 4, bounds.Y + 3, Math.Max(6, bounds.Width - 7), bounds.Height / 2);
                TextRenderer.DrawText(g, cleanTitle, miniFont, miniRect, Color.FromArgb(248, 247, 242),
                    TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak |
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }

            g.Clip = prevClip;
            using (var borderPen = new Pen(Color.FromArgb(30, 0, 0, 0), 1f))
                g.DrawPath(borderPen, coverPath);

            g.SmoothingMode = prevSmooth;
        }

        /// <summary>Menggambar ilustrasi dua buku miring dan lingkaran konsentris pada kartu Hero "Sedang dibaca" di Beranda.</summary>
        public static void DrawHeroIllustration(Graphics g, Rectangle cardBounds, string? judul, string? penulis)
        {
            if (cardBounds.Width < 260 || cardBounds.Height < 120) return;
            var prevSmooth = g.SmoothingMode;
            var prevTransform = g.Transform;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float bookCenterX = cardBounds.Right - cardBounds.Height * 0.62f;
            float bookCenterY = cardBounds.Y + cardBounds.Height * 0.54f;

            // Lingkaran konsentris halus di latar kanan kartu hero
            using (var ringPen = new Pen(Color.FromArgb(28, 235, 242, 232), 1.1f))
            {
                for (int i = 1; i <= 7; i++)
                {
                    float r = cardBounds.Height * (0.28f + i * 0.13f);
                    g.DrawEllipse(ringPen, bookCenterX - r, bookCenterY - r, r * 2f, r * 2f);
                }
            }

            float bw = Math.Min(cardBounds.Height * 0.58f, 118f);
            float bh = bw * 1.34f;

            // Buku belakang (terakota miring ke kanan +10 derajat)
            g.TranslateTransform(bookCenterX + bw * 0.22f, bookCenterY - bh * 0.02f);
            g.RotateTransform(11f);
            var backRect = new Rectangle((int)(-bw / 2), (int)(-bh / 2), (int)bw, (int)bh);
            using (var backPath = Theme.RoundRect(backRect, 6))
            using (var backBrush = new SolidBrush(Color.FromArgb(182, 117, 79)))
            {
                g.FillPath(backBrush, backPath);
            }
            g.Transform = prevTransform;

            // Buku utama depan (krem hangat miring ke kiri -8 derajat)
            g.TranslateTransform(bookCenterX - bw * 0.05f, bookCenterY + bh * 0.02f);
            g.RotateTransform(-8f);
            var frontRect = new Rectangle((int)(-bw / 2), (int)(-bh / 2), (int)bw, (int)bh);
            using (var shadowPath = Theme.RoundRect(new Rectangle(frontRect.X + 3, frontRect.Y + 4, frontRect.Width, frontRect.Height), 7))
            using (var shadowBrush = new SolidBrush(Color.FromArgb(45, 0, 0, 0)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }
            using (var frontPath = Theme.RoundRect(frontRect, 7))
            using (var frontBrush = new SolidBrush(Color.FromArgb(242, 231, 201)))
            {
                g.FillPath(frontBrush, frontPath);
                // Lipatan kiri buku
                using var spineBrush = new SolidBrush(Color.FromArgb(226, 211, 174));
                g.FillRectangle(spineBrush, frontRect.X, frontRect.Y + 3, Math.Max(5, (int)(bw * 0.07f)), frontRect.Height - 6);
            }

            // Judul & penulis di atas sampul buku krem
            string t = string.IsNullOrWhiteSpace(judul) ? "Secarik" : judul.Trim();
            string a = string.IsNullOrWhiteSpace(penulis) ? "" : penulis.Split(',', ';')[0].Trim();
            float tSize = Math.Clamp(bw * 0.115f, 8.5f, 13.5f);
            using (var tf = new Font("Georgia", tSize, FontStyle.Bold))
            using (var af = new Font("Segoe UI", Math.Clamp(bw * 0.072f, 6.5f, 8.5f), FontStyle.Regular))
            using (var inkBrush = new SolidBrush(Theme.Primary))
            using (var authorBrush = new SolidBrush(Color.FromArgb(85, 95, 86)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisWord };
                var titleBox = new RectangleF(frontRect.X + 10, frontRect.Y + 14, frontRect.Width - 18, frontRect.Height * 0.52f);
                g.DrawString(t, tf, inkBrush, titleBox, sf);

                using var rulePen = new Pen(Color.FromArgb(140, 169, 81, 53), 1f);
                float ruleY = frontRect.Y + frontRect.Height * 0.67f;
                g.DrawLine(rulePen, frontRect.X + frontRect.Width * 0.28f, ruleY, frontRect.Right - frontRect.Width * 0.24f, ruleY);

                if (!string.IsNullOrEmpty(a))
                {
                    var authorBox = new RectangleF(frontRect.X + 8, frontRect.Y + frontRect.Height * 0.71f, frontRect.Width - 14, frontRect.Height * 0.22f);
                    g.DrawString(a, af, authorBrush, authorBox, sf);
                }
            }

            g.Transform = prevTransform;
            g.SmoothingMode = prevSmooth;
        }
    }
}
