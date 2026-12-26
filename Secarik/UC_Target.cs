// ============================================================================
// FILE        : UC_Target.cs
// PERAN       : Halaman Target Membaca (05-Target.png) — menampilkan progres
//               tahunan berbentuk cincin (RingProgress) + SlimProgress, sisa
//               buku, saran laju baca bulanan, input target 1–1000, serta
//               daftar buku yang selesai dibaca tahun berjalan.
// DESAIN UI   : UC_Target.Designer.cs
// TERKAIT     : DatabaseHelper.cs, Theme.cs, FormDetailBuku.cs
// ============================================================================

namespace AppPerpustakaan
{
    /// <summary>Modul pengaturan dan pemantauan progres target membaca tahunan.</summary>
    public partial class UC_Target : UserControl
    {
        private bool _subscribed;
        private bool _disposing;
        private bool _wasHidden;
        private List<Ebook> _bukuSelesai = new();

        private bool TidakAktif => Theme.IsDesignMode || _disposing || Disposing || IsDisposed;

        public UC_Target()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            SiapkanTabelSelesai();

            txtTargetBuku.Inner.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };
            txtTargetBuku.Inner.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnSimpanTarget_Click(s, EventArgs.Empty);
                }
                else if (e.KeyCode is Keys.Up or Keys.Down)
                {
                    e.SuppressKeyPress = true;
                    int cur = int.TryParse(txtTargetBuku.Text.Trim(), out int v) ? v : 0;
                    int next = e.KeyCode == Keys.Up ? Math.Clamp(cur + 1, 1, 1000) : Math.Clamp(Math.Max(1, cur - 1), 1, 1000);
                    txtTargetBuku.Text = next.ToString();
                    txtTargetBuku.Inner.SelectionStart = txtTargetBuku.Text.Length;
                }
            };

            AppEvents.DataChanged += OnDataChanged;
            _subscribed = true;

            VisibleChanged += (s, e) =>
            {
                if (TidakAktif) return;
                if (!Visible) _wasHidden = true;
                else if (_wasHidden && Parent != null)
                {
                    _wasHidden = false;
                    MuatUlang();
                }
            };
            TataUlangKartuKiri();
            TataUlangKartuKanan();
        }

        private void UnsubscribeEvents()
        {
            _disposing = true;
            if (_subscribed)
            {
                AppEvents.DataChanged -= OnDataChanged;
                _subscribed = false;
            }
        }

        private void OnDataChanged()
        {
            if (TidakAktif || !IsHandleCreated) return;
            if (Visible && Parent != null) MuatUlang();
        }

        private void UC_Target_Load(object? sender, EventArgs e)
        {
            if (!TidakAktif) MuatUlang();
        }

        private void SiapkanTabelSelesai()
        {
            Theme.StyleGrid(dgvSelesai);
            dgvSelesai.ColumnHeadersVisible = false;
            dgvSelesai.RowTemplate.Height = Theme.S(this, 60);
            colTanggal.DefaultCellStyle.ForeColor = Theme.Muted;

            dgvSelesai.CellPainting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= _bukuSelesai.Count || e.Graphics == null) return;
                var b = _bukuSelesai[e.RowIndex];
                var g = e.Graphics;
                e.PaintBackground(e.ClipBounds, true);
                if (e.RowIndex > 0)
                {
                    using var lp = new Pen(Theme.Border);
                    g.DrawLine(lp, e.CellBounds.Left, e.CellBounds.Top, e.CellBounds.Right, e.CellBounds.Top);
                }

                if (e.ColumnIndex == colJudul.Index)
                {
                    int cw = Theme.S(this, 30);
                    int ch = Theme.S(this, 42);
                    var coverRect = new Rectangle(e.CellBounds.X + Theme.S(this, 4),
                        e.CellBounds.Y + (e.CellBounds.Height - ch) / 2, cw, ch);
                    BookCoverRenderer.DrawCover(g, coverRect, b.Judul, b.Penulis);

                    int tx = coverRect.Right + Theme.S(this, 14);
                    int tw = Math.Max(40, e.CellBounds.Right - tx - Theme.S(this, 10));
                    const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                               TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
                                               TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

                    TextRenderer.DrawText(g, b.Judul, Theme.BodyMedium,
                        new Rectangle(tx, e.CellBounds.Y + Theme.S(this, 10), tw, Theme.S(this, 21)), Theme.Ink, tf);
                    TextRenderer.DrawText(g, b.Penulis, Theme.Small,
                        new Rectangle(tx, e.CellBounds.Y + Theme.S(this, 31), tw, Theme.S(this, 19)), Theme.Muted, tf);
                    e.Handled = true;
                }
                else if (e.ColumnIndex == colStatus.Index)
                {
                    Size sz = Theme.MeasureStatusBadge(this, "Selesai");
                    var pr = new Rectangle(e.CellBounds.X + Theme.S(this, 4),
                        e.CellBounds.Y + (e.CellBounds.Height - sz.Height) / 2, sz.Width, sz.Height);
                    Theme.DrawStatusBadge(g, this, "Selesai", pr);
                    e.Handled = true;
                }
                else if (e.ColumnIndex == colBuka.Index)
                {
                    int isz = Theme.S(this, 16);
                    var ir = new Rectangle(e.CellBounds.Right - isz - Theme.S(this, 8),
                        e.CellBounds.Y + (e.CellBounds.Height - isz) / 2, isz, isz);
                    UiIcons.Draw(g, IconKind.ArrowUpRight, ir, Theme.Ink, 1.7f);
                    e.Handled = true;
                }
            };

            dgvSelesai.CellMouseEnter += (s, e) =>
            {
                dgvSelesai.Cursor = e.RowIndex >= 0 ? Cursors.Hand : Cursors.Default;
            };
            dgvSelesai.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < _bukuSelesai.Count)
                    BukuActionHelper.BukaDetailBuku(this, _bukuSelesai[e.RowIndex].Id);
            };
            dgvSelesai.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < _bukuSelesai.Count)
                    BukuActionHelper.BukaPembacaPdf(this, _bukuSelesai[e.RowIndex].Id);
            };
        }

        private void pnlKartu_Resize(object? sender, EventArgs e) => TataUlangKartuKiri();
        private void pnlFormCard_Resize(object? sender, EventArgs e) => TataUlangKartuKanan();

        private void TataUlangKartuKiri()
        {
            int pad = Theme.S(this, 26);
            lblProgres.Location = new Point(pad, Theme.S(this, 20));

            int ringSz = Math.Min(Theme.S(this, 146), Math.Max(90, pnlKartu.Height - Theme.S(this, 86)));
            ringTarget.SetBounds(pad + Theme.S(this, 14), Theme.S(this, 62), ringSz, ringSz);

            int rx = ringTarget.Right + Theme.S(this, 30);
            int rw = Math.Max(100, pnlKartu.Width - rx - pad);
            lblPersen.SetBounds(rx, Theme.S(this, 80), rw, Theme.S(this, 40));
            lblSisa.SetBounds(rx, Theme.S(this, 122), rw, Theme.S(this, 26));
            progressBarTarget.SetBounds(rx, Theme.S(this, 158), Math.Min(rw, Theme.S(this, 360)), Theme.S(this, 18));
        }

        private void TataUlangKartuKanan()
        {
            int pad = Theme.S(this, 26);
            int w = Math.Max(120, pnlFormCard.Width - pad * 2);
            lblFormHeading.Location = new Point(pad, Theme.S(this, 20));
            lblTargetBuku.Location = new Point(pad, Theme.S(this, 56));
            txtTargetBuku.SetBounds(pad, Theme.S(this, 82), w, Theme.S(this, 42));
            lblPace.SetBounds(pad, Theme.S(this, 134), w, Theme.S(this, 24));
            btnSimpanTarget.SetBounds(pad, Theme.S(this, 172), w, Theme.S(this, 42));
        }

        /// <summary>Menghitung ulang progres cincin, bar horizontal, laju baca bulanan, dan daftar buku selesai.</summary>
        public void MuatUlang()
        {
            if (TidakAktif) return;
            try
            {
                int tahun = DateTime.Now.Year;
                int target = DatabaseHelper.GetTarget(tahun);
                _bukuSelesai = DatabaseHelper.GetFinishedBooks(tahun);
                int jumlah = _bukuSelesai.Count;

                lblProgres.Text = $"Target tahunan {tahun}";

                if (!txtTargetBuku.Inner.Focused)
                    txtTargetBuku.Text = target > 0 ? target.ToString() : "";

                if (target > 0)
                {
                    // Batasi indikator visual 0–100% tanpa mengubah angka jumlah aktual
                    int persenVisual = Math.Clamp((int)Math.Round(jumlah * 100.0 / target), 0, 100);
                    Color warnaAktif = jumlah >= target ? Theme.Accent : Theme.Primary;

                    ringTarget.Value = persenVisual;
                    ringTarget.CenterText = $"{persenVisual}%";
                    ringTarget.RingColor = warnaAktif;

                    progressBarTarget.Value = persenVisual;
                    progressBarTarget.FillColor = warnaAktif;

                    lblPersen.Text = $"{jumlah} dari {target} buku";

                    int sisa = target - jumlah;
                    if (sisa == 0)
                    {
                        lblSisa.Text = "Selamat! Target membaca tahun ini sudah tercapai.";
                        lblPace.Text = "Saran bulan ini   ·   Target tahunan telah terpenuhi";
                    }
                    else if (sisa < 0)
                    {
                        lblSisa.Text = $"Target terlampaui (+{-sisa} buku di atas target tahun ini).";
                        lblPace.Text = "Saran bulan ini   ·   Target tahunan telah terlampaui";
                    }
                    else
                    {
                        int bulanSisa = 12 - DateTime.Now.Month + 1;
                        double perBulan = Math.Ceiling(sisa / (double)bulanSisa * 10) / 10;
                        lblSisa.Text = $"{sisa} buku lagi untuk mencapai target.";
                        lblPace.Text = $"Saran bulan ini   ·   Selesaikan {perBulan:0.#} buku ({bulanSisa} bln tersisa)";
                    }
                }
                else
                {
                    ringTarget.Value = 0;
                    ringTarget.CenterText = "0%";
                    ringTarget.RingColor = Theme.Primary;

                    progressBarTarget.Value = 0;
                    progressBarTarget.FillColor = Theme.Primary;

                    lblPersen.Text = $"{jumlah} buku selesai";
                    lblSisa.Text = "Atur target tahunanmu untuk mulai melacak progres.";
                    lblPace.Text = "Masukkan angka target antara 1 dan 1000 buku";
                }

                dgvSelesai.Rows.Clear();
                foreach (var b in _bukuSelesai)
                {
                    int r = dgvSelesai.Rows.Add(
                        b.Id,
                        b.Judul,
                        Theme.FormatTanggal(b.TanggalSelesai ?? b.TanggalDitambahkan),
                        "Selesai",
                        "");
                    dgvSelesai.Rows[r].Cells[colJudul.Index].ToolTipText = $"{b.Judul} — {b.Penulis}";
                }
                dgvSelesai.ClearSelection();
                lblKosong.Visible = _bukuSelesai.Count == 0;
                dgvSelesai.Visible = _bukuSelesai.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat target:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSimpanTarget_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtTargetBuku.Text.Trim(), out int target) || target <= 0 || target > 1000)
            {
                MessageBox.Show("Masukkan target berupa angka bulat antara 1 dan 1000.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTargetBuku.FocusInput();
                return;
            }

            try
            {
                // SetTarget memicu AppEvents.RaiseDataChanged() sehingga Beranda ikut tersinkron otomatis
                DatabaseHelper.SetTarget(DateTime.Now.Year, target);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan target:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MuatUlang();
        }
    }
}
