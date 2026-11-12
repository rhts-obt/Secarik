using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;

namespace AppPerpustakaan
{
    /// <summary>Panel kartu bersudut membulat dengan garis tepi tipis (1px).</summary>
    public class RoundedPanel : Panel
    {
        private Color _fill = Theme.Surface;
        private Color _border = Theme.Border;
        private int _radius = 12;

        public RoundedPanel()
        {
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

    public enum ButtonVariant { Primary, Secondary, Danger, Accent }

    /// <summary>Tombol bersudut membulat dengan efek hover.</summary>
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

    /// <summary>Tombol navigasi sidebar dengan penanda menu aktif.</summary>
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

    /// <summary>Tombol tab bergaya garis bawah (dipakai untuk strip tab di Menu Utama).</summary>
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

    /// <summary>Kotak input teks bersudut membulat (mendukung placeholder satu/banyak baris).</summary>
    public class InputBox : RoundedPanel
    {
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

            _hint.Click += (s, e) => Inner.Focus();
            Click += (s, e) => Inner.Focus();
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

    /// <summary>Kotak pilihan (dropdown) bersudut membulat.</summary>
    public class InputCombo : RoundedPanel
    {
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

    /// <summary>Kartu ringkasan angka (judul, nilai besar, keterangan).</summary>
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

    /// <summary>Progress bar tipis berujung membulat.</summary>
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
