// ============================================================================
// FILE        : CustomControls.cs
// PERAN       : Koleksi 8 komponen antarmuka (UI) kustom berbasis GDI+ murni
//               dengan double-buffering agar bebas kedipan (flicker) & High-DPI.
// DAFTAR ISI  :
//   1. RoundedPanel  : Panel kartu bersudut membulat + border tipis 1px
//   2. RoundedButton : Tombol 4 varian (Primary, Secondary, Danger, Accent)
//   3. NavButton     : Tombol navigasi sidebar dengan indikator halaman aktif
//   4. TabButton     : Tombol tab bergaya garis bawah (strip tab UC_MenuUtama)
//   5. InputBox      : Wrapper TextBox bersudut membulat + placeholder single/multiline
//   6. InputCombo    : Wrapper ComboBox DropDownList bersudut membulat
//   7. StatCard      : Kartu metrik 3 baris (judul, angka besar, keterangan)
//   8. SlimProgress  : Progress bar tipis berbentuk pil (nilai 0–100)
// TERKAIT     : Theme.cs, Form1.Designer.cs, FormBuku.cs, seluruh UC_*.Designer.cs
// ============================================================================

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace AppPerpustakaan
{
    // ==================== 1. ROUNDED PANEL (KARTU DASAR) ====================

    /// <summary>Panel kartu bersudut membulat dengan garis tepi tipis (1px).</summary>
    public class RoundedPanel : Panel
    {
        private Color _fill = Theme.Surface;
        private Color _border = Theme.Border;
        private int _radius = 12;

        public RoundedPanel()
        {
            // Aktifkan double-buffering dan gambar ulang saat resize agar bebas flicker
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            base.BackColor = _fill;
        }

        [DefaultValue(12)]
        public int Radius
        {
            get => _radius;
            set { _radius = value; Invalidate(); }
        }

        public Color FillColor
        {
            get => _fill;
            set { _fill = value; base.BackColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get => _border;
            set { _border = value; Invalidate(); }
        }

        public override Color BackColor
        {
            get => base.BackColor;
            set { _fill = value; base.BackColor = value; Invalidate(); }
        }

        /// <summary>Menggambar latar belakang membulat dan garis tepi memakai GDI+ AntiAlias.</summary>
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Theme.ParentColor(this));
            if (Width < 2 || Height < 2) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = Theme.RoundRect(r, Theme.S(this, _radius));
            using var fill = new SolidBrush(_fill);
            g.FillPath(fill, path);
            if (_border.A > 0)
            {
                using var pen = new Pen(_border);
                g.DrawPath(pen, path);
            }
        }
    }

    // ==================== 2. ROUNDED BUTTON (TOMBOL AKSI) ====================

    /// <summary>Varian tampilan visual tombol pada RoundedButton.</summary>
    public enum ButtonVariant { Primary, Secondary, Danger, Accent }

    /// <summary>Tombol bersudut membulat dengan efek hover, tekan (mouse-down), dan status nonaktif.</summary>
    public class RoundedButton : Button
    {
        private bool _hover;
        private bool _down;
        private ButtonVariant _variant = ButtonVariant.Primary;
        private int _radius = 8;

        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Theme.BodyBold;
            Height = 40;
            UseVisualStyleBackColor = false;
        }

        [DefaultValue(ButtonVariant.Primary)]
        public ButtonVariant Variant
        {
            get => _variant;
            set { _variant = value; Invalidate(); }
        }

        [DefaultValue(8)]
        public int Radius
        {
            get => _radius;
            set { _radius = value; Invalidate(); }
        }

        // Lacak state mouse dan trigger gambar ulang
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

        /// <summary>Merender warna latar, border, dan teks tombol sesuai varian serta state interaksi.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.ParentColor(this));
            if (Width < 2 || Height < 2) return;

            Color bg, fg, bd;
            switch (_variant)
            {
                case ButtonVariant.Secondary:
                    bg = _hover ? Theme.Sidebar : Theme.Surface; fg = Theme.Ink; bd = Theme.BorderStrong; break;
                case ButtonVariant.Danger:
                    bg = _hover ? Theme.DangerSoft : Theme.Surface; fg = Theme.Danger; bd = Color.FromArgb(220, 170, 164); break;
                case ButtonVariant.Accent:
                    bg = _hover ? Color.FromArgb(160, 78, 47) : Theme.Accent; fg = Color.White; bd = Color.Transparent; break;
                default:
                    bg = _hover ? Theme.PrimaryHover : Theme.Primary; fg = Color.White; bd = Color.Transparent; break;
            }
            if (_down) bg = ControlPaint.Dark(bg, 0.05f);
            if (!Enabled) { bg = Theme.Sidebar; fg = Theme.Muted; bd = Theme.Border; }

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = Theme.RoundRect(r, Theme.S(this, _radius));
            using (var b = new SolidBrush(bg)) g.FillPath(b, path);
            if (bd.A > 0)
            {
                using var pen = new Pen(bd);
                g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
    }

    // ==================== 3. NAV BUTTON (NAVIGASI SIDEBAR) ====================

    /// <summary>Tombol navigasi sidebar di Form1 dengan pil hijau Primary sebagai penanda menu aktif.</summary>
    public class NavButton : Button
    {
        private bool _hover;
        private bool _active;

        public NavButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Theme.BodyBold;
            Height = 46;
            UseVisualStyleBackColor = false;
        }

        /// <summary>Menandai apakah menu sidebar ini sedang aktif ditampilkan.</summary>
        public bool Active
        {
            get => _active;
            set { _active = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.ParentColor(this));
            int padX = Theme.S(this, 12), padY = Theme.S(this, 3);
            var r = new Rectangle(padX, padY, Width - padX * 2 - 1, Height - padY * 2 - 1);
            Color fg = Theme.Ink;
            if (_active)
            {
                using var path = Theme.RoundRect(r, Theme.S(this, 8));
                using var b = new SolidBrush(Theme.Primary);
                g.FillPath(b, path);
                fg = Color.White;
            }
            else if (_hover)
            {
                using var path = Theme.RoundRect(r, Theme.S(this, 8));
                using var b = new SolidBrush(Color.FromArgb(232, 227, 218));
                g.FillPath(b, path);
            }
            var textRect = new Rectangle(r.X + Theme.S(this, 16), r.Y, r.Width - Theme.S(this, 16), r.Height);
            TextRenderer.DrawText(g, Text, Font, textRect, fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
    }

    // ==================== 4. TAB BUTTON (STRIP TAB MENU UTAMA) ====================

    /// <summary>Tombol tab bergaya garis bawah (dipakai sebagai pengganti header TabControl di UC_MenuUtama).</summary>
    public class TabButton : Button
    {
        private bool _hover;
        private bool _selected;

        public TabButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Theme.BodyBold;
            UseVisualStyleBackColor = false;
        }

        /// <summary>Jika true, menampilkan teks warna Primary dan garis indikator bawah setebal 3px.</summary>
        public bool Selected
        {
            get => _selected;
            set { _selected = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Theme.ParentColor(this));
            Color fg = _selected ? Theme.Primary : (_hover ? Theme.Ink : Theme.Muted);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            if (_selected)
            {
                int h = Theme.S(this, 3);
                using var b = new SolidBrush(Theme.Primary);
                g.FillRectangle(b, 0, Height - h, Width, h);
            }
        }
    }

    // ==================== 5. INPUT BOX (TEXTBOX WRAPPER + PLACEHOLDER) ====================

    /// <summary>
    /// Kotak input teks bersudut membulat (pola Wrapper di atas TextBox standar).
    /// Menggunakan Label overlay _hint agar placeholder bekerja di mode satu baris maupun Multiline.
    /// </summary>
    public class InputBox : RoundedPanel
    {
        /// <summary>Akses langsung ke TextBox internal untuk mendaftarkan event (TextChanged, KeyDown, KeyPress, dll.).</summary>
        public TextBox Inner { get; }
        private readonly Label _hint;

        public InputBox()
        {
            Radius = 8;
            FillColor = Color.White;
            Inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = Theme.Ink,
                Font = Theme.Body
            };
            _hint = new Label
            {
                AutoSize = false,
                ForeColor = Theme.Muted,
                BackColor = Color.White,
                Font = Theme.Body,
                Visible = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Controls.Add(Inner);
            Controls.Add(_hint);
            _hint.BringToFront();
            Height = 40;

            // Klik area kotak atau teks placeholder langsung memfokuskan TextBox internal
            _hint.Click += (s, e) => Inner.Focus();
            Click += (s, e) => Inner.Focus();
            // Ubah warna border saat fokus untuk umpan balik visual
            Inner.Enter += (s, e) => { BorderColor = Theme.Primary; };
            Inner.Leave += (s, e) => { BorderColor = Theme.Border; };
            Inner.TextChanged += (s, e) => UpdateHint();
        }

        public string PlaceholderText
        {
            get => _hint.Text;
            set { _hint.Text = value; UpdateHint(); }
        }

        [AllowNull]
        public override string Text
        {
            get => Inner.Text;
            set => Inner.Text = value ?? "";
        }

        public bool Multiline
        {
            get => Inner.Multiline;
            set
            {
                Inner.Multiline = value;
                if (value)
                {
                    Inner.AcceptsReturn = true;
                    Inner.ScrollBars = ScrollBars.Vertical;
                    _hint.TextAlign = ContentAlignment.TopLeft;
                }
                else
                {
                    _hint.TextAlign = ContentAlignment.MiddleLeft;
                }
                LayoutInner();
            }
        }

        public bool ReadOnly
        {
            get => Inner.ReadOnly;
            set => Inner.ReadOnly = value;
        }

        public int MaxLength
        {
            get => Inner.MaxLength;
            set => Inner.MaxLength = value;
        }

        public void Clear() => Inner.Clear();
        public void FocusInput() => Inner.Focus();

        /// <summary>Menampilkan teks placeholder hanya saat kotak teks masih kosong.</summary>
        private void UpdateHint()
        {
            _hint.Visible = _hint.Text.Length > 0 && Inner.Text.Length == 0;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            LayoutInner();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            LayoutInner();
        }

        /// <summary>Menyelaraskan posisi dan padding TextBox internal serta label placeholder di dalam RoundedPanel.</summary>
        private void LayoutInner()
        {
            if (Inner is null || _hint is null) return;
            int pad = Theme.S(this, 11);
            if (Inner.Multiline)
            {
                int vpad = Theme.S(this, 9);
                Inner.SetBounds(pad, vpad, Math.Max(10, Width - pad * 2), Math.Max(10, Height - vpad * 2));
                _hint.SetBounds(pad + 2, vpad, Math.Max(10, Width - pad * 2), Theme.S(this, 22));
            }
            else
            {
                Inner.Left = pad;
                Inner.Width = Math.Max(10, Width - pad * 2);
                Inner.Top = Math.Max(0, (Height - Inner.Height) / 2);
                _hint.SetBounds(pad + 2, Inner.Top, Inner.Width, Inner.Height);
            }
        }
    }

    // ==================== 6. INPUT COMBO (COMBOBOX WRAPPER) ====================

    /// <summary>Kotak pilihan (dropdown DropDownList) bersudut membulat agar serasi dengan InputBox.</summary>
    public class InputCombo : RoundedPanel
    {
        /// <summary>Akses ke ComboBox internal untuk event SelectedIndexChanged dan pencarian FindStringExact.</summary>
        public ComboBox Inner { get; }

        public InputCombo()
        {
            Radius = 8;
            FillColor = Color.White;
            Inner = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Theme.Ink,
                Font = Theme.Body
            };
            Controls.Add(Inner);
            Height = 40;
            Inner.Enter += (s, e) => { BorderColor = Theme.Primary; };
            Inner.Leave += (s, e) => { BorderColor = Theme.Border; };
        }

        public ComboBox.ObjectCollection Items => Inner.Items;

        public int SelectedIndex
        {
            get => Inner.SelectedIndex;
            set => Inner.SelectedIndex = value;
        }

        public object? SelectedItem
        {
            get => Inner.SelectedItem;
            set => Inner.SelectedItem = value;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            LayoutInner();
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            LayoutInner();
        }

        private void LayoutInner()
        {
            if (Inner is null) return;
            int pad = Theme.S(this, 8);
            Inner.Left = pad;
            Inner.Width = Math.Max(10, Width - pad * 2);
            Inner.Top = Math.Max(0, (Height - Inner.Height) / 2);
        }
    }

    // ==================== 7. STAT CARD (KARTU METRIK DASHBOARD) ====================

    /// <summary>Kartu ringkasan angka 3 lapis (judul kapital, nilai angka besar, keterangan bawah) di UC_Dashbord.</summary>
    public class StatCard : RoundedPanel
    {
        private string _title = "";
        private string _valueText = "0";
        private string _hint = "";
        private Color _valueColor = Theme.Primary;

        public string Title { get => _title; set { _title = value; Invalidate(); } }
        public string ValueText { get => _valueText; set { _valueText = value; Invalidate(); } }
        public string Hint { get => _hint; set { _hint = value; Invalidate(); } }
        public Color ValueColor { get => _valueColor; set { _valueColor = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            int pad = Theme.S(this, 20);
            int w = Math.Max(10, Width - pad * 2);
            const TextFormatFlags f = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.EndEllipsis |
                                      TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(g, _title, Theme.SmallBold, new Rectangle(pad, Theme.S(this, 16), w, Theme.S(this, 20)), Theme.Muted, f);
            TextRenderer.DrawText(g, _valueText, Theme.Metric, new Rectangle(pad, Theme.S(this, 38), w, Theme.S(this, 40)), _valueColor, f);
            TextRenderer.DrawText(g, _hint, Theme.Small, new Rectangle(pad, Height - Theme.S(this, 30), w, Theme.S(this, 20)), Theme.Muted, f);
        }
    }

    // ==================== 8. SLIM PROGRESS (PROGRESS BAR PIL) ====================

    /// <summary>Progress bar tipis berujung membulat (dipakai di kartu target Sidebar Form1 dan UC_Target).</summary>
    public class SlimProgress : Control
    {
        private int _value;
        private Color _fill = Theme.Primary;
        private Color _track = Theme.Border;

        public SlimProgress()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            Height = 24;
        }

        /// <summary>Nilai progres persentase (otomatis dibatasi pada rentang 0–100).</summary>
        [DefaultValue(0)]
        public int Value
        {
            get => _value;
            set { _value = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        public Color FillColor { get => _fill; set { _fill = value; Invalidate(); } }
        public Color TrackColor { get => _track; set { _track = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.ParentColor(this));
            int h = Math.Min(Height, Theme.S(this, 10));
            int y = (Height - h) / 2;
            var track = new Rectangle(0, y, Width - 1, h);
            using (var tp = Theme.RoundRect(track, h / 2))
            using (var tb = new SolidBrush(_track))
                g.FillPath(tb, tp);
            if (_value > 0)
            {
                int fw = Math.Max(h, (int)((Width - 1) * (_value / 100.0)));
                var fr = new Rectangle(0, y, fw, h);
                using var fp = Theme.RoundRect(fr, h / 2);
                using var fb = new SolidBrush(_fill);
                g.FillPath(fb, fp);
            }
        }
    }
}
