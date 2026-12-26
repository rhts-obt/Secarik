// ============================================================================
// FILE        : CustomControls.cs
// PERAN       : Koleksi komponen antarmuka (UI) kustom berbasis GDI+ murni
//               dengan double-buffering agar bebas kedipan (flicker) & High-DPI.
// DAFTAR ISI  :
//   1. RoundedPanel  : Panel kartu bersudut membulat + border tipis 1px
//   2. RoundedButton : Tombol aksi berikon GDI+ (Primary, Secondary, Danger, Accent, Cream, Ghost)
//   3. NavButton     : Tombol navigasi header tunggal & tombol ikon bundar/kotak
//   4. TabButton     : Tombol tab bergaya garis bawah / segmen
//   5. InputBox      : Wrapper TextBox membulat + placeholder + ikon kanan + stepper angka
//   6. InputCombo    : Wrapper ComboBox DropDownList modern bebas border klasik Win32
//   7. StatCard      : Kartu metrik dengan lencana ikon berwarna di kiri + angka Georgia
//   8. SlimProgress  : Progress bar tipis berbentuk pil (0–100)
//   9. RingProgress  : Indikator progres melingkar (cincin/donut 0–100%)
// TERKAIT     : Theme.cs, UiIcons.cs, Form1.cs, FormBuku.cs, seluruh UC_*.cs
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
        private int _radius = Theme.PanelRadius;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            base.BackColor = _fill;
        }

        [DefaultValue(Theme.PanelRadius)]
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

    // ==================== 2. ROUNDED BUTTON (TOMBOL AKSI BERIKON) ====================

    /// <summary>Varian tampilan visual tombol pada RoundedButton.</summary>
    public enum ButtonVariant { Primary, Secondary, Danger, Accent, Cream, Ghost }

    /// <summary>Tombol bersudut membulat dengan dukungan ikon garis GDI+ dan efek hover/tekan.</summary>
    public class RoundedButton : Button
    {
        private bool _hover;
        private bool _down;
        private ButtonVariant _variant = ButtonVariant.Primary;
        private int _radius = Theme.ButtonRadius;
        private IconKind _icon = IconKind.None;
        private bool _iconRight;

        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Theme.BodyMedium;
            Height = Theme.InputHeight;
            UseVisualStyleBackColor = false;
        }

        [DefaultValue(ButtonVariant.Primary)]
        public ButtonVariant Variant
        {
            get => _variant;
            set { _variant = value; Invalidate(); }
        }

        [DefaultValue(Theme.ButtonRadius)]
        public int Radius
        {
            get => _radius;
            set { _radius = value; Invalidate(); }
        }

        [DefaultValue(IconKind.None)]
        public IconKind Icon
        {
            get => _icon;
            set { _icon = value; Invalidate(); }
        }

        [DefaultValue(false)]
        public bool IconRight
        {
            get => _iconRight;
            set { _iconRight = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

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
                    bg = _hover ? Theme.Canvas : Theme.Surface;
                    fg = Theme.Ink;
                    bd = Theme.Border;
                    break;
                case ButtonVariant.Danger:
                    bg = _hover ? Theme.DangerSoft : Theme.Surface;
                    fg = Theme.Danger;
                    bd = Color.FromArgb(228, 206, 201);
                    break;
                case ButtonVariant.Accent:
                    bg = _hover ? Color.FromArgb(150, 70, 45) : Theme.Accent;
                    fg = Color.White;
                    bd = Color.Transparent;
                    break;
                case ButtonVariant.Cream:
                    bg = _hover ? Theme.HeroCreamHover : Theme.HeroCream;
                    fg = Theme.Primary;
                    bd = Color.Transparent;
                    break;
                case ButtonVariant.Ghost:
                    bg = _hover ? Theme.PrimarySoft : Color.Transparent;
                    fg = Theme.Primary;
                    bd = Color.Transparent;
                    break;
                default:
                    bg = _hover ? Theme.PrimaryHover : Theme.Primary;
                    fg = Color.White;
                    bd = Color.Transparent;
                    break;
            }
            if (_down && bg.A > 0) bg = ControlPaint.Dark(bg, 0.04f);
            if (!Enabled) { bg = Theme.Sidebar; fg = Theme.Muted; bd = Theme.Border; }

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using var path = Theme.RoundRect(r, Theme.S(this, _radius));
            if (bg.A > 0)
            {
                using var b = new SolidBrush(bg);
                g.FillPath(b, path);
            }
            if (bd.A > 0)
            {
                using var pen = new Pen(bd);
                g.DrawPath(pen, path);
            }

            // Bersihkan awalan simbol teks lama bila ikon vektor sudah disetel
            string label = Text ?? "";
            int iconSz = Theme.S(this, 17);
            int gap = string.IsNullOrWhiteSpace(label) ? 0 : Theme.S(this, 8);

            if (_icon == IconKind.None)
            {
                TextRenderer.DrawText(g, label, Font, ClientRectangle, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                return;
            }

            if (string.IsNullOrWhiteSpace(label))
            {
                var ir = new Rectangle((Width - iconSz) / 2, (Height - iconSz) / 2, iconSz, iconSz);
                UiIcons.Draw(g, _icon, ir, fg, 1.8f);
                return;
            }

            Size textSz = TextRenderer.MeasureText(label, Font, new Size(Math.Max(10, Width - iconSz - gap - 8), Height),
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int totalW = Math.Min(Width - Theme.S(this, 12), iconSz + gap + textSz.Width);
            int startX = Math.Max(Theme.S(this, 6), (Width - totalW) / 2);
            int iconY = (Height - iconSz) / 2;

            if (_iconRight)
            {
                int textW = Math.Max(4, totalW - iconSz - gap);
                var tr = new Rectangle(startX, 0, textW, Height);
                TextRenderer.DrawText(g, label, Font, tr, fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                UiIcons.Draw(g, _icon, new Rectangle(startX + textW + gap, iconY, iconSz, iconSz), fg, 1.8f);
            }
            else
            {
                UiIcons.Draw(g, _icon, new Rectangle(startX, iconY, iconSz, iconSz), fg, 1.8f);
                var tr = new Rectangle(startX + iconSz + gap, 0, Math.Max(4, totalW - iconSz - gap), Height);
                TextRenderer.DrawText(g, label, Font, tr, fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
        }
    }

    // ==================== 3. NAV BUTTON (ITEM NAVIGASI HEADER) ====================

    /// <summary>Tombol navigasi header tunggal dengan ikon GDI+, sorotan pil hijau lembut, atau mode tombol ikon bundar.</summary>
    public class NavButton : Button
    {
        private bool _hover;
        private bool _active;
        private IconKind _icon = IconKind.None;
        private bool _outlined;
        private int _pillRadius = 11;

        public NavButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Theme.Body;
            Height = 40;
            UseVisualStyleBackColor = false;
        }

        [DefaultValue(false)]
        public bool Active
        {
            get => _active;
            set { _active = value; Invalidate(); }
        }

        [DefaultValue(IconKind.None)]
        public IconKind Icon
        {
            get => _icon;
            set { _icon = value; Invalidate(); }
        }

        /// <summary>Jika true, menampilkan garis tepi bulat tipis (seperti tombol Cari &amp; Pengaturan di kanan header).</summary>
        [DefaultValue(false)]
        public bool Outlined
        {
            get => _outlined;
            set { _outlined = value; Invalidate(); }
        }

        [DefaultValue(11)]
        public int PillRadius
        {
            get => _pillRadius;
            set { _pillRadius = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.ParentColor(this));
            if (Width < 4 || Height < 4) return;

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            int rad = _outlined && string.IsNullOrWhiteSpace(Text)
                ? Height / 2
                : Theme.S(this, _pillRadius);

            Color fg = _active ? Theme.Primary : (_hover ? Theme.Ink : Theme.Muted);
            Font f = _active ? Theme.BodyMedium : Theme.Body;

            if (_active)
            {
                using var path = Theme.RoundRect(r, rad);
                using var b = new SolidBrush(Theme.PrimarySoft);
                g.FillPath(b, path);
                if (_outlined)
                {
                    using var p = new Pen(Color.FromArgb(196, 216, 200));
                    g.DrawPath(p, path);
                }
            }
            else if (_hover)
            {
                using var path = Theme.RoundRect(r, rad);
                using var b = new SolidBrush(Theme.Canvas);
                g.FillPath(b, path);
                if (_outlined)
                {
                    using var p = new Pen(Theme.BorderStrong);
                    g.DrawPath(p, path);
                }
            }
            else if (_outlined)
            {
                using var path = Theme.RoundRect(r, rad);
                using var b = new SolidBrush(Theme.Surface);
                g.FillPath(b, path);
                using var p = new Pen(Theme.Border);
                g.DrawPath(p, path);
            }

            int iconSz = Theme.S(this, 18);
            if (string.IsNullOrWhiteSpace(Text))
            {
                if (_icon != IconKind.None)
                    UiIcons.Draw(g, _icon, new Rectangle((Width - iconSz) / 2, (Height - iconSz) / 2, iconSz, iconSz), fg, 1.75f);
                return;
            }

            if (_icon == IconKind.None)
            {
                TextRenderer.DrawText(g, Text, f, ClientRectangle, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                return;
            }

            int gap = Theme.S(this, 8);
            Size textSz = TextRenderer.MeasureText(Text, f, new Size(int.MaxValue, Height),
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int totalW = iconSz + gap + textSz.Width;
            int startX = Math.Max(Theme.S(this, 10), (Width - totalW) / 2);
            UiIcons.Draw(g, _icon, new Rectangle(startX, (Height - iconSz) / 2, iconSz, iconSz), fg, 1.75f);
            var textRect = new Rectangle(startX + iconSz + gap, 0, Math.Max(8, Width - startX - iconSz - gap - 6), Height);
            TextRenderer.DrawText(g, Text, f, textRect, fg,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
    }

    // ==================== 4. TAB BUTTON (TOMBOL SEGMEN / TAB) ====================

    /// <summary>Tombol tab / segmen dengan dukungan pil aktif lembut maupun indikator bawah.</summary>
    public class TabButton : Button
    {
        private bool _hover;
        private bool _selected;
        private IconKind _icon = IconKind.None;
        private bool _pillStyle;

        public TabButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = Theme.BodyMedium;
            UseVisualStyleBackColor = false;
        }

        [DefaultValue(false)]
        public bool Selected
        {
            get => _selected;
            set { _selected = value; Invalidate(); }
        }

        [DefaultValue(IconKind.None)]
        public IconKind Icon
        {
            get => _icon;
            set { _icon = value; Invalidate(); }
        }

        [DefaultValue(false)]
        public bool PillStyle
        {
            get => _pillStyle;
            set { _pillStyle = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.ParentColor(this));
            Color fg = _selected ? Theme.Primary : (_hover ? Theme.Ink : Theme.Muted);

            if (_pillStyle)
            {
                if (_selected || _hover)
                {
                    var r = new Rectangle(0, 0, Width - 1, Height - 1);
                    using var path = Theme.RoundRect(r, Theme.S(this, 8));
                    using var b = new SolidBrush(_selected ? Theme.PrimarySoft : Theme.Canvas);
                    g.FillPath(b, path);
                }
            }

            int iconSz = Theme.S(this, 17);
            if (_icon != IconKind.None && !string.IsNullOrWhiteSpace(Text))
            {
                int gap = Theme.S(this, 7);
                Size tsz = TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, Height),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                int total = iconSz + gap + tsz.Width;
                int sx = Math.Max(6, (Width - total) / 2);
                UiIcons.Draw(g, _icon, new Rectangle(sx, (Height - iconSz) / 2, iconSz, iconSz), fg, 1.75f);
                TextRenderer.DrawText(g, Text, Font, new Rectangle(sx + iconSz + gap, 0, Width - sx - iconSz - gap, Height), fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
            else if (_icon != IconKind.None)
            {
                UiIcons.Draw(g, _icon, new Rectangle((Width - iconSz) / 2, (Height - iconSz) / 2, iconSz, iconSz), fg, 1.75f);
            }
            else
            {
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }

            if (_selected && !_pillStyle)
            {
                int h = Theme.S(this, 3);
                using var b = new SolidBrush(Theme.Primary);
                g.FillRectangle(b, 0, Height - h, Width, h);
            }
        }
    }

    // ==================== 5. INPUT BOX (TEXTBOX WRAPPER + IKON + STEPPER) ====================

    /// <summary>Kotak input teks membulat dengan placeholder, ikon kanan opsional, dan tombol stepper angka opsional.</summary>
    public class InputBox : RoundedPanel
    {
        public TextBox Inner { get; }
        private readonly Label _hint;
        private IconKind _trailingIcon = IconKind.None;
        private bool _showStepper;
        private int _stepMin = 1;
        private int _stepMax = 1000;

        public InputBox()
        {
            Radius = Theme.InputRadius;
            Inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Theme.Surface,
                ForeColor = Theme.Ink,
                Font = Theme.Body
            };
            _hint = new Label
            {
                AutoSize = false,
                ForeColor = Theme.Muted,
                BackColor = Theme.Surface,
                Font = Theme.Body,
                Visible = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            FillColor = Theme.Surface;
            Controls.Add(Inner);
            Controls.Add(_hint);
            _hint.BringToFront();
            Height = Theme.InputHeight;

            _hint.Click += (s, e) => Inner.Focus();
            Inner.Enter += (s, e) => { BorderColor = Theme.Primary; };
            Inner.Leave += (s, e) => { BorderColor = Theme.Border; };
            Inner.TextChanged += (s, e) => UpdateHint();
        }

        public new Color FillColor
        {
            get => base.FillColor;
            set
            {
                base.FillColor = value;
                if (Inner != null) Inner.BackColor = value;
                if (_hint != null) _hint.BackColor = value;
            }
        }

        [DefaultValue(IconKind.None)]
        public IconKind TrailingIcon
        {
            get => _trailingIcon;
            set { _trailingIcon = value; LayoutInner(); Invalidate(); }
        }

        /// <summary>Menampilkan panah atas/bawah kecil di sisi kanan untuk menaikkan/menurunkan angka (mis. input Target).</summary>
        [DefaultValue(false)]
        public bool ShowNumericStepper
        {
            get => _showStepper;
            set { _showStepper = value; LayoutInner(); Invalidate(); }
        }

        [DefaultValue(1)]
        public int StepMin { get => _stepMin; set => _stepMin = value; }

        [DefaultValue(1000)]
        public int StepMax { get => _stepMax; set => _stepMax = value; }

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

        private void UpdateHint()
        {
            _hint.Visible = _hint.Text.Length > 0 && Inner.Text.Length == 0;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_showStepper && !Inner.ReadOnly && e.X >= Width - Theme.S(this, 32))
            {
                int cur = int.TryParse(Inner.Text.Trim(), out int v) ? v : 0;
                int next = e.Y < Height / 2
                    ? Math.Clamp(cur + 1, _stepMin, _stepMax)
                    : Math.Clamp(Math.Max(_stepMin, cur - 1), _stepMin, _stepMax);
                Inner.Text = next.ToString();
                Inner.SelectionStart = Inner.Text.Length;
                Inner.Focus();
                return;
            }
            Inner.Focus();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Cursor = (_showStepper && !Inner.ReadOnly && e.X >= Width - Theme.S(this, 32))
                ? Cursors.Hand
                : Cursors.IBeam;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_showStepper)
            {
                int cx = Width - Theme.S(this, 17);
                int cy = Height / 2;
                int w = Theme.S(this, 4);
                int h = Theme.S(this, 3);
                using var pen = new Pen(Theme.Muted, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                g.DrawLines(pen, new[] { new Point(cx - w, cy - 3), new Point(cx, cy - 3 - h), new Point(cx + w, cy - 3) });
                g.DrawLines(pen, new[] { new Point(cx - w, cy + 3), new Point(cx, cy + 3 + h), new Point(cx + w, cy + 3) });
            }
            else if (_trailingIcon != IconKind.None)
            {
                int sz = Theme.S(this, 17);
                var ir = new Rectangle(Width - sz - Theme.S(this, 13), (Height - sz) / 2, sz, sz);
                UiIcons.Draw(g, _trailingIcon, ir, Theme.Muted, 1.65f);
            }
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
            if (Inner is null || _hint is null) return;
            int padL = Theme.S(this, 13);
            int extraRight = (_showStepper || _trailingIcon != IconKind.None) ? Theme.S(this, 26) : 0;
            int padR = Theme.S(this, 13) + extraRight;

            if (Inner.Multiline)
            {
                int vpad = Theme.S(this, 10);
                Inner.SetBounds(padL, vpad, Math.Max(10, Width - padL - padR), Math.Max(10, Height - vpad * 2));
                _hint.SetBounds(padL + 1, vpad, Math.Max(10, Width - padL - padR), Theme.S(this, 22));
            }
            else
            {
                Inner.Left = padL;
                Inner.Width = Math.Max(10, Width - padL - padR);
                Inner.Top = Math.Max(0, (Height - Inner.Height) / 2);
                _hint.SetBounds(padL + 1, Inner.Top, Inner.Width, Inner.Height);
            }
        }
    }

    // ==================== 6. INPUT COMBO (COMBOBOX MODERN) ====================

    /// <summary>Kotak pilihan (dropdown) bersudut membulat dengan tampilan bersih bebas bingkai klasik Win32.</summary>
    public class InputCombo : RoundedPanel
    {
        public ComboBox Inner { get; }

        private sealed class FlatComboBox : ComboBox
        {
            private const int WM_PAINT = 0x000F;

            public FlatComboBox()
            {
                SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                DropDownStyle = ComboBoxStyle.DropDownList;
                FlatStyle = FlatStyle.Flat;
                DrawMode = DrawMode.OwnerDrawFixed;
                BackColor = Theme.Surface;
                ForeColor = Theme.Ink;
                Font = Theme.Body;
                ItemHeight = 26;
            }

            protected override void OnDrawItem(DrawItemEventArgs e)
            {
                if (e.Index < 0 || e.Index >= Items.Count) return;
                bool inDropDown = (e.State & DrawItemState.ComboBoxEdit) == 0;
                bool sel = inDropDown && (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                Color bg = sel ? Theme.PrimarySoft : BackColor;
                Color fg = sel ? Theme.Primary : Theme.Ink;

                using (var b = new SolidBrush(bg))
                    e.Graphics.FillRectangle(b, e.Bounds);

                string txt = GetItemText(Items[e.Index]) ?? "";
                var rect = new Rectangle(e.Bounds.X + (inDropDown ? 8 : 2), e.Bounds.Y,
                    Math.Max(10, e.Bounds.Width - (inDropDown ? 16 : 4)), e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, txt, sel ? Theme.BodyMedium : Font, rect, fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg == WM_PAINT)
                {
                    using var g = CreateGraphics();
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    Color bg = Parent?.BackColor ?? Theme.Surface;
                    g.Clear(bg);

                    string txt = SelectedIndex >= 0 && SelectedIndex < Items.Count
                        ? (GetItemText(Items[SelectedIndex]) ?? "")
                        : Text;
                    int arrowArea = Theme.S(this, 24);
                    var textRect = new Rectangle(2, 0, Math.Max(8, Width - arrowArea - 2), Height);
                    TextRenderer.DrawText(g, txt, Font, textRect, Enabled ? ForeColor : Theme.Muted,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

                    // Chevron bawah halus
                    int cx = Width - Theme.S(this, 11);
                    int cy = Height / 2;
                    int aw = Theme.S(this, 4);
                    using var pen = new Pen(Theme.Muted, 1.6f)
                    {
                        StartCap = LineCap.Round,
                        EndCap = LineCap.Round,
                        LineJoin = LineJoin.Round
                    };
                    g.DrawLines(pen, new[]
                    {
                        new Point(cx - aw, cy - aw / 2),
                        new Point(cx, cy + aw / 2 + 1),
                        new Point(cx + aw, cy - aw / 2)
                    });
                }
            }
        }

        public InputCombo()
        {
            Radius = Theme.InputRadius;
            FillColor = Theme.Surface;
            Inner = new FlatComboBox();
            Controls.Add(Inner);
            Height = Theme.InputHeight;
            Cursor = Cursors.Hand;
            Inner.Cursor = Cursors.Hand;
            Click += (s, e) => { Inner.Focus(); Inner.DroppedDown = true; };
            Inner.Enter += (s, e) => { BorderColor = Theme.Primary; };
            Inner.Leave += (s, e) => { BorderColor = Theme.Border; };
        }

        public ComboBox.ObjectCollection Items => Inner.Items;

        public int SelectedIndex
        {
            get => Inner.SelectedIndex;
            set { Inner.SelectedIndex = value; Inner.Invalidate(); }
        }

        public object? SelectedItem
        {
            get => Inner.SelectedItem;
            set { Inner.SelectedItem = value; Inner.Invalidate(); }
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
            int pad = Theme.S(this, 11);
            Inner.ItemHeight = Math.Max(22, Theme.S(this, 24));
            Inner.Left = pad;
            Inner.Width = Math.Max(10, Width - pad * 2);
            Inner.Top = Math.Max(2, (Height - Inner.Height) / 2);
        }
    }

    // ==================== 7. STAT CARD (KARTU METRIK BERIKON) ====================

    /// <summary>Kartu ringkasan angka dengan lencana ikon berwarna di kiri, label sekunder, dan angka Georgia besar.</summary>
    public class StatCard : RoundedPanel
    {
        private string _title = "";
        private string _valueText = "0";
        private string _hint = "";
        private Color _valueColor = Theme.Ink;
        private IconKind _icon = IconKind.Bookshelf;
        private Color _iconBg = Theme.PrimarySoft;
        private Color _iconFg = Theme.Primary;

        public StatCard()
        {
            Radius = Theme.PanelRadius;
            FillColor = Theme.Surface;
            BorderColor = Theme.Border;
        }

        public string Title { get => _title; set { _title = value; Invalidate(); } }
        public string ValueText { get => _valueText; set { _valueText = value; Invalidate(); } }
        public string Hint { get => _hint; set { _hint = value; Invalidate(); } }
        public Color ValueColor { get => _valueColor; set { _valueColor = value; Invalidate(); } }
        public IconKind Icon { get => _icon; set { _icon = value; Invalidate(); } }
        public Color IconBackColor { get => _iconBg; set { _iconBg = value; Invalidate(); } }
        public Color IconForeColor { get => _iconFg; set { _iconFg = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padX = Theme.S(this, 18);
            int badgeSz = Theme.S(this, 44);
            int badgeY = (Height - badgeSz) / 2;

            var badgeRect = new Rectangle(padX, badgeY, badgeSz, badgeSz);
            using (var badgePath = Theme.RoundRect(badgeRect, Theme.S(this, 11)))
            using (var badgeBrush = new SolidBrush(_iconBg))
            {
                g.FillPath(badgeBrush, badgePath);
            }

            int iconSz = Theme.S(this, 21);
            var iconRect = new Rectangle(badgeRect.X + (badgeSz - iconSz) / 2, badgeRect.Y + (badgeSz - iconSz) / 2, iconSz, iconSz);
            UiIcons.Draw(g, _icon, iconRect, _iconFg, 1.75f);

            int textX = badgeRect.Right + Theme.S(this, 14);
            int textW = Math.Max(10, Width - textX - padX);
            const TextFormatFlags f = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                                      TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

            bool showHint = !string.IsNullOrWhiteSpace(_hint) && Height >= Theme.S(this, 108);
            int topY = showHint ? Theme.S(this, 14) : (Height - Theme.S(this, 52)) / 2;

            TextRenderer.DrawText(g, _title, Theme.Small,
                new Rectangle(textX, topY, textW, Theme.S(this, 19)), Theme.Muted, f);
            TextRenderer.DrawText(g, _valueText, Theme.Metric,
                new Rectangle(textX, topY + Theme.S(this, 19), textW, Theme.S(this, 34)), _valueColor, f);

            if (showHint)
            {
                TextRenderer.DrawText(g, _hint, Theme.Small,
                    new Rectangle(textX, Height - Theme.S(this, 24), textW, Theme.S(this, 18)), Theme.Muted, f);
            }
        }
    }

    // ==================== 8. SLIM PROGRESS (PROGRESS BAR PIL) ====================

    /// <summary>Progress bar tipis berujung membulat.</summary>
    public class SlimProgress : Control
    {
        private int _value;
        private Color _fill = Theme.Primary;
        private Color _track = Color.FromArgb(230, 232, 224);

        public SlimProgress()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            Height = 20;
        }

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
            int h = Math.Min(Height, Theme.S(this, 9));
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

    // ==================== 9. RING PROGRESS (PROGRES CINCIN / DONUT) ====================

    /// <summary>Indikator progres melingkar (cincin) dengan persentase Georgia di tengah (dipakai di Beranda &amp; Target).</summary>
    public class RingProgress : Control
    {
        private int _value;
        private string? _centerText;
        private Color _ringColor = Theme.Primary;
        private Color _trackColor = Color.FromArgb(230, 234, 227);
        private int _thickness = 10;

        public RingProgress()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            TabStop = false;
            Size = new Size(120, 120);
        }

        [DefaultValue(0)]
        public int Value
        {
            get => _value;
            set { _value = Math.Clamp(value, 0, 100); Invalidate(); }
        }

        [DefaultValue(null)]
        public string? CenterText
        {
            get => _centerText;
            set { _centerText = value; Invalidate(); }
        }

        public Color RingColor { get => _ringColor; set { _ringColor = value; Invalidate(); } }
        public Color TrackColor { get => _trackColor; set { _trackColor = value; Invalidate(); } }

        [DefaultValue(10)]
        public int Thickness
        {
            get => _thickness;
            set { _thickness = Math.Max(3, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.ParentColor(this));

            int diameter = Math.Min(Width, Height);
            if (diameter < 24) return;

            float stroke = Theme.Sf(this, _thickness);
            float pad = stroke / 2f + 3f;
            float arcSize = diameter - pad * 2f;
            if (arcSize < 8f) return;

            float ox = (Width - diameter) / 2f + pad;
            float oy = (Height - diameter) / 2f + pad;
            var rect = new RectangleF(ox, oy, arcSize, arcSize);

            using (var trackPen = new Pen(_trackColor, stroke))
                g.DrawEllipse(trackPen, rect);

            if (_value > 0)
            {
                float sweep = Math.Min(360f, _value * 3.6f);
                using var ringPen = new Pen(_ringColor, stroke)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round
                };
                g.DrawArc(ringPen, rect, -90f, sweep);
            }

            string label = _centerText ?? $"{_value}%";
            Font font = diameter >= Theme.S(this, 130) ? Theme.Metric : Theme.MetricSmall;
            TextRenderer.DrawText(g, label, font, ClientRectangle, Theme.Ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }
    }
}
