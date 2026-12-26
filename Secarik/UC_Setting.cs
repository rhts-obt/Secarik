// ============================================================================
// FILE        : UC_Setting.cs
// PERAN       : Halaman Pengaturan (08-Pengaturan.png) — manajemen kategori
//               buku dengan tombol hapus per baris (tanpa menghapus buku),
//               lokasi berkas SQLite aktual + tombol Buka folder, serta kartu
//               identitas Secarik v1.4 & akses ke panduan fitur (Tentang).
// DESAIN UI   : UC_Setting.Designer.cs
// TERKAIT     : DatabaseHelper.cs, Models.cs (Category), UC_About.cs, Form1.cs
// ============================================================================

using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace AppPerpustakaan
{
    /// <summary>Halaman pengaturan kategori buku, lokasi database SQLite, dan informasi aplikasi.</summary>
    public partial class UC_Setting : UserControl
    {
        private bool _subscribed;
        private bool _disposing;
        private bool _wasHidden;
        private int _hoverDeleteIdx = -1;

        private bool TidakAktif => Theme.IsDesignMode || _disposing || Disposing || IsDisposed;

        public UC_Setting()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            lblDbPathValue.Text = DatabaseHelper.DbPath;
            tipSetting.SetToolTip(lblDbPathValue, DatabaseHelper.DbPath);
            lstDaftarTag.ItemHeight = Theme.S(this, 68);

            textnamaTag.Inner.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnTambahTag_Click(s, EventArgs.Empty);
                }
            };

            SiapkanDaftarKategoriInteraktif();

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
            MuatUlang();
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

        private Rectangle GetDeleteButtonRect(Rectangle rowBounds)
        {
            int w = Theme.S(this, 102);
            int h = Theme.S(this, 36);
            return new Rectangle(rowBounds.Right - w - Theme.S(this, 2),
                rowBounds.Y + (rowBounds.Height - h) / 2, w, h);
        }

        private void SiapkanDaftarKategoriInteraktif()
        {
            lstDaftarTag.DrawItem += (s, e) =>
            {
                if (e.Index < 0 || e.Index >= lstDaftarTag.Items.Count) return;
                if (lstDaftarTag.Items[e.Index] is not Category kat) return;

                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

                using (var bg = new SolidBrush(selected ? Theme.SurfaceMuted : Theme.Surface))
                    g.FillRectangle(bg, e.Bounds);

                if (e.Index > 0)
                {
                    using var lp = new Pen(Theme.Border);
                    g.DrawLine(lp, e.Bounds.X, e.Bounds.Y, e.Bounds.Right, e.Bounds.Y);
                }

                int boxSz = Theme.S(this, 42);
                var boxRect = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + (e.Bounds.Height - boxSz) / 2, boxSz, boxSz);
                using (var bp = Theme.RoundRect(boxRect, Theme.S(this, 10)))
                using (var bb = new SolidBrush(Theme.PrimarySoft))
                {
                    g.FillPath(bb, bp);
                }
                int iconSz = Theme.S(this, 20);
                UiIcons.Draw(g, IconKind.Folder,
                    new Rectangle(boxRect.X + (boxSz - iconSz) / 2, boxRect.Y + (boxSz - iconSz) / 2, iconSz, iconSz),
                    Theme.Primary, 1.7f);

                var delRect = GetDeleteButtonRect(e.Bounds);
                bool hoverDel = e.Index == _hoverDeleteIdx;
                using (var dp = Theme.RoundRect(delRect, Theme.S(this, 9)))
                {
                    using (var db = new SolidBrush(hoverDel ? Theme.DangerSoft : Theme.Surface))
                        g.FillPath(db, dp);
                    using (var pen = new Pen(hoverDel ? Color.FromArgb(224, 184, 178) : Theme.Border))
                        g.DrawPath(pen, dp);
                }

                int trashSz = Theme.S(this, 15);
                int txBtn = delRect.X + Theme.S(this, 16);
                UiIcons.Draw(g, IconKind.Trash,
                    new Rectangle(txBtn, delRect.Y + (delRect.Height - trashSz) / 2, trashSz, trashSz),
                    Theme.Danger, 1.65f);
                TextRenderer.DrawText(g, "Hapus", Theme.BodyMedium,
                    new Rectangle(txBtn + trashSz + Theme.S(this, 6), delRect.Y, delRect.Width - trashSz - Theme.S(this, 24), delRect.Height),
                    Theme.Danger, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

                int textX = boxRect.Right + Theme.S(this, 14);
                int textW = Math.Max(40, delRect.X - textX - Theme.S(this, 12));
                const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                                           TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
                                           TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;

                TextRenderer.DrawText(g, kat.NamaKategori, Theme.BodyMedium,
                    new Rectangle(textX, e.Bounds.Y + Theme.S(this, 13), textW, Theme.S(this, 22)), Theme.Ink, tf);
                TextRenderer.DrawText(g, $"{kat.Jumlah} buku", Theme.Small,
                    new Rectangle(textX, e.Bounds.Y + Theme.S(this, 35), textW, Theme.S(this, 19)), Theme.Muted, tf);
            };

            lstDaftarTag.MouseMove += (s, e) =>
            {
                int idx = lstDaftarTag.IndexFromPoint(e.Location);
                int nextHover = -1;
                if (idx >= 0 && idx < lstDaftarTag.Items.Count)
                {
                    var r = lstDaftarTag.GetItemRectangle(idx);
                    if (GetDeleteButtonRect(r).Contains(e.Location))
                        nextHover = idx;
                }
                if (nextHover != _hoverDeleteIdx)
                {
                    _hoverDeleteIdx = nextHover;
                    lstDaftarTag.Cursor = nextHover >= 0 ? Cursors.Hand : Cursors.Default;
                    lstDaftarTag.Invalidate();
                }
            };

            lstDaftarTag.MouseLeave += (s, e) =>
            {
                if (_hoverDeleteIdx != -1)
                {
                    _hoverDeleteIdx = -1;
                    lstDaftarTag.Cursor = Cursors.Default;
                    lstDaftarTag.Invalidate();
                }
            };

            lstDaftarTag.MouseClick += (s, e) =>
            {
                int idx = lstDaftarTag.IndexFromPoint(e.Location);
                if (idx < 0 || idx >= lstDaftarTag.Items.Count) return;
                var r = lstDaftarTag.GetItemRectangle(idx);
                if (GetDeleteButtonRect(r).Contains(e.Location) && lstDaftarTag.Items[idx] is Category kat)
                    KonfirmasiDanHapusKategori(kat);
            };

            lstDaftarTag.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Delete && lstDaftarTag.SelectedItem is Category kat)
                {
                    e.Handled = true;
                    KonfirmasiDanHapusKategori(kat);
                }
            };
        }

        public void MuatUlang()
        {
            if (TidakAktif) return;
            lblDbPathValue.Text = DatabaseHelper.DbPath;
            try
            {
                var daftar = DatabaseHelper.GetCategories();
                lstDaftarTag.BeginUpdate();
                lstDaftarTag.Items.Clear();
                foreach (var c in daftar) lstDaftarTag.Items.Add(c);
                lstDaftarTag.EndUpdate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat kategori:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTambahTag_Click(object? sender, EventArgs e)
        {
            string nama = textnamaTag.Text.Trim();
            if (string.IsNullOrEmpty(nama))
            {
                MessageBox.Show("Nama kategori tidak boleh kosong.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textnamaTag.FocusInput();
                return;
            }

            try
            {
                if (!DatabaseHelper.AddCategory(nama))
                {
                    MessageBox.Show($"Kategori \"{nama}\" sudah terdaftar.", "Informasi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambahkan kategori:\n" + ex.Message, "Kesalahan",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            textnamaTag.Clear();
            textnamaTag.FocusInput();
            MuatUlang();
        }

        private void KonfirmasiDanHapusKategori(Category kat)
        {
            var konfirmasi = MessageBox.Show(FindForm(),
                $"Apakah Anda yakin ingin menghapus kategori \"{kat.NamaKategori}\"?\n\n{kat.Jumlah} buku pada kategori ini akan tetap disimpan (menjadi tanpa kategori).",
                "Konfirmasi Hapus Kategori",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes)
            {
                DatabaseHelper.DeleteCategory(kat.Id);
                MuatUlang();
            }
        }

        private void btnBukaFolderDb_Click(object? sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(DatabaseHelper.DbFolder);
                Process.Start(new ProcessStartInfo(DatabaseHelper.DbFolder) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tidak dapat membuka folder:\n" + ex.Message, "Kesalahan",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCadangkanDb_Click(object? sender, EventArgs e)
        {
            Directory.CreateDirectory(DatabaseHelper.BackupFolder);
            using var sfd = new SaveFileDialog
            {
                Title = "Simpan Cadangan Basis Data Secarik (Berkas PDF Eksternal Tidak Termasuk)",
                Filter = "SQLite Backup (*.db)|*.db|All Files (*.*)|*.*",
                InitialDirectory = DatabaseHelper.BackupFolder,
                FileName = $"secarik-cadangan-{DateTime.Now:yyyyMMdd-HHmm}.db"
            };

            if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;

            var hasil = DatabaseHelper.BackupDatabase(sfd.FileName);
            MessageBox.Show(FindForm(), hasil.Message,
                hasil.Success ? "Cadangan Berhasil" : "Gagal Mencadangkan",
                MessageBoxButtons.OK,
                hasil.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private void btnPulihkanDb_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Pilih Berkas Cadangan Basis Data Secarik (.db)",
                Filter = "SQLite Database (*.db)|*.db|All Files (*.*)|*.*",
                InitialDirectory = Directory.Exists(DatabaseHelper.BackupFolder) ? DatabaseHelper.BackupFolder : DatabaseHelper.DbFolder
            };

            if (ofd.ShowDialog(FindForm()) != DialogResult.OK) return;

            if (!DatabaseHelper.ValidateDatabaseFile(ofd.FileName, out string err, out int books, out int notes))
            {
                MessageBox.Show(FindForm(),
                    "Berkas cadangan ditolak; data aktif Anda tidak diubah.\n\nAlasan: " + err +
                    "\n\nTindakan pemulihan: pilih berkas cadangan .db Secarik yang utuh dan berasal dari versi yang kompatibel.",
                    "Berkas Cadangan Tidak Valid",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var konfirmasi = MessageBox.Show(FindForm(),
                $"Pulihkan basis data dari berkas cadangan ini?\n\n" +
                $"Isi cadangan terverifikasi: {books} buku dan {notes} catatan (beserta tag, sumber, tautan, draf, & proyek bila tersedia).\n" +
                "• Basis data aktif saat ini akan dicadangkan otomatis terlebih dahulu ke folder Backups.\n" +
                "• Berkas PDF fisik di komputer tidak ikut ditimpa (tetap mengacu pada path berkas).",
                "Konfirmasi Pemulihan Basis Data",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes) return;

            var hasil = DatabaseHelper.RestoreDatabase(ofd.FileName);
            MessageBox.Show(FindForm(), hasil.Message,
                hasil.Success ? "Pemulihan Berhasil" : "Pemulihan Gagal",
                MessageBoxButtons.OK,
                hasil.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (hasil.Success) MuatUlang();
        }

        private void btnPanduan_Click(object? sender, EventArgs e) =>
            (FindForm() as Form1)?.BukaTentang();

        private void pnlInfoDb_Paint(object? sender, PaintEventArgs e)
        {
            int sz = Theme.S(this, 21);
            int pad = Theme.S(this, 24);
            UiIcons.Draw(e.Graphics, IconKind.Database,
                new Rectangle(pnlInfoDb.Width - pad - sz, Theme.S(this, 20), sz, sz),
                Theme.Primary, 1.7f);
        }

        private void pnlAboutBrand_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int iconSz = Theme.S(this, 28);
            int iy = (pnlAboutBrand.Height - iconSz) / 2;
            UiIcons.Draw(g, IconKind.OpenBook, new Rectangle(0, iy, iconSz, iconSz), Theme.Primary, 1.9f);

            using var brandFont = new Font("Georgia", 20F, FontStyle.Regular);
            TextRenderer.DrawText(g, "secarik.", brandFont,
                new Rectangle(iconSz + Theme.S(this, 12), 0, Theme.S(this, 220), pnlAboutBrand.Height),
                Theme.Primary, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            TextRenderer.DrawText(g, "v1.4", Theme.Body,
                new Rectangle(pnlAboutBrand.Width - Theme.S(this, 60), 0, Theme.S(this, 60), pnlAboutBrand.Height),
                Theme.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        private void pnlAboutFooter_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, 0, pnlAboutFooter.Width, 0);
        }

        private void lblHeader_Click(object? sender, EventArgs e)
        {
        }
    }
}
