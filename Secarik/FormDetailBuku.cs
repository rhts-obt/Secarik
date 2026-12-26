// ============================================================================
// FILE        : FormDetailBuku.cs
// PERAN       : Dialog modal "Detail buku" (10-Detail-Buku.png) serta layanan
//               aksi buku bersama (BukuActionHelper) yang digunakan ulang oleh
//               Beranda, Koleksi, Target, dan Detail Buku.
// DAFTAR ISI  :
//   1. BukuActionHelper : BukaPembacaPdf(), UbahBuku(), KonfirmasiDanHapusBuku()
//   2. FormDetailBuku   : Sampul besar, judul utuh (tanpa terpotong), metadata
//                         lengkap, ubah status cepat, sinopsis, Hapus/Ubah/Baca
// TERKAIT     : Models.cs, DatabaseHelper.cs, FormBuku.cs, FormPembaca.cs,
//               UC_Dashbord.cs, UC_Koleksi.cs, UC_Target.cs
// ============================================================================

using System.Drawing.Drawing2D;

namespace AppPerpustakaan
{
    /// <summary>Layanan aksi buku terpusat agar perilaku Baca, Ubah, Detail, dan Hapus konsisten di seluruh halaman.</summary>
    public static class BukuActionHelper
    {
        /// <summary>
        /// Memeriksa keberadaan berkas PDF, menaikkan status "Belum Dibaca" menjadi "Sedang Dibaca" otomatis,
        /// lalu membuka FormPembaca secara non-modal berdampingan dengan jendela utama.
        /// </summary>
        public static bool BukaPembacaPdf(Control caller, int bookId, int? initialPage = null)
        {
            var buku = DatabaseHelper.GetBook(bookId);
            if (buku == null) return false;

            IWin32Window? owner = caller.FindForm() ?? (Form.ActiveForm as IWin32Window);
            if (string.IsNullOrWhiteSpace(buku.FilePath) || !File.Exists(buku.FilePath))
            {
                var pilihUlang = MessageBox.Show(owner,
                    $"Berkas PDF tidak ditemukan di lokasi:\n{buku.FilePath}\n\nBerkas mungkin telah dipindahkan atau diganti namanya. Apakah Anda ingin memilih ulang lokasi berkas PDF sekarang?",
                    "Berkas PDF Berpindah / Tidak Ditemukan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (pilihUlang == DialogResult.Yes)
                {
                    using var ofd = new OpenFileDialog { Filter = "PDF Files (*.pdf)|*.pdf", Title = $"Pilih Ulang PDF — {buku.Judul}" };
                    if (ofd.ShowDialog(owner) == DialogResult.OK && File.Exists(ofd.FileName))
                    {
                        buku.FilePath = ofd.FileName;
                        DatabaseHelper.UpdateBook(buku);
                    }
                    else return false;
                }
                else return false;
            }

            if (buku.StatusBaca == "Belum Dibaca")
            {
                DatabaseHelper.UpdateBookStatus(buku.Id, "Sedang Dibaca");
                buku = DatabaseHelper.GetBook(bookId) ?? buku;
            }

            // Gantungkan ke jendela utama (Form1) agar pembaca tetap hidup meski dialog detail ditutup
            Form? mainOwner = Application.OpenForms.OfType<Form1>().FirstOrDefault() ?? caller.FindForm();
            var pembaca = new FormPembaca(buku, initialPage);
            if (mainOwner != null && !mainOwner.IsDisposed)
                pembaca.Show(mainOwner);
            else
                pembaca.Show();
            return true;
        }

        /// <summary>Membuka dialog FormBuku dalam mode sunting untuk ID buku tertentu.</summary>
        public static bool UbahBuku(Control caller, int bookId)
        {
            var buku = DatabaseHelper.GetBook(bookId);
            if (buku == null) return false;
            using var form = new FormBuku(buku);
            return form.ShowDialog(caller.FindForm()) == DialogResult.OK;
        }

        /// <summary>
        /// Meminta konfirmasi penghapusan buku sesuai CR-010 (revisi FR-007):
        /// menyebut jumlah catatan terdampak dan memastikan catatan, riwayat sumber, serta PDF fisik TIDAK dihapus.
        /// </summary>
        public static bool KonfirmasiDanHapusBuku(Control caller, int bookId)
        {
            var buku = DatabaseHelper.GetBook(bookId);
            if (buku == null) return false;

            int affectedNotes = DatabaseHelper.CountNotesReferencingBook(bookId);
            string infoCatatan = affectedNotes > 0
                ? $"Terdapat {affectedNotes} catatan yang merujuk buku ini. Seluruh catatan dan riwayat sumbernya TIDAK akan dihapus (akan ditandai 'Di luar koleksi' dan dapat dihubungkan ulang)."
                : "Tidak ada catatan yang merujuk buku ini.";

            var hasil = MessageBox.Show(caller.FindForm(),
                $"Hapus buku \"{buku.Judul}\" dari katalog koleksi?\n\n{infoCatatan}\nBerkas PDF asli di komputer juga tetap aman.",
                "Konfirmasi Hapus Buku dari Koleksi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (hasil != DialogResult.Yes) return false;
            try
            {
                DatabaseHelper.DeleteBook(bookId);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(caller.FindForm(), "Gagal menghapus buku dari basis data:\n" + ex.Message,
                    "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>Membuka dialog Detail Buku untuk melihat metadata lengkap dan aksi cepat.</summary>
        public static void BukaDetailBuku(Control caller, int bookId)
        {
            var buku = DatabaseHelper.GetBook(bookId);
            if (buku == null) return;
            using var dlg = new FormDetailBuku(buku.Id);
            dlg.ShowDialog(caller.FindForm());
        }
    }

    /// <summary>Dialog modal "Detail buku" sesuai referensi 10-Detail-Buku.png.</summary>
    public class FormDetailBuku : Form
    {
        private readonly int _bookId;
        private Ebook? _buku;
        private bool _memuatStatus;

        private readonly Panel pnlHeader = new() { Dock = DockStyle.Top, BackColor = Theme.Surface };
        private readonly Panel pnlScroll = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Surface };
        private readonly Panel pnlFooter = new() { Dock = DockStyle.Bottom, BackColor = Theme.Surface };

        private Panel pnlCoverBox = null!;
        private Label lblJudul = null!;
        private Label lblPenulisTahun = null!;
        private Panel pnlBadgeHost = null!;
        private Label lblMetaTambahan = null!;
        private InputBox txtKategori = null!;
        private InputCombo cmbStatus = null!;
        private Label lblSinopsisIsi = null!;

        private RoundedButton btnHapus = null!;
        private RoundedButton btnCatatanBuku = null!;
        private RoundedButton btnUbah = null!;
        private RoundedButton btnBaca = null!;
        private NavButton btnClose = null!;

        public FormDetailBuku(int bookId)
        {
            _bookId = bookId;

            AutoScaleMode = AutoScaleMode.None;
            Font = Theme.Body;
            BackColor = Theme.Surface;
            Text = "Detail buku";
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(Theme.S(this, 600), Theme.S(this, 540));
            MinimumSize = new Size(Theme.S(this, 500), Theme.S(this, 430));

            BuildUi();
            MuatData();

            pnlScroll.Resize += (s, e) => TataUlangIsi();
            Shown += (s, e) =>
            {
                TataUlangIsi();
                txtKategori.Inner.SelectionLength = 0;
                ActiveControl = btnBaca;
            };
        }

        private void BuildUi()
        {
            // Header
            pnlHeader.Height = Theme.S(this, 62);
            var lblDialogTitle = new Label
            {
                Text = "Detail buku",
                Font = Theme.DialogHeading,
                ForeColor = Theme.Ink,
                BackColor = Theme.Surface,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            btnClose = new NavButton
            {
                Icon = IconKind.Close,
                Size = new Size(Theme.S(this, 34), Theme.S(this, 34)),
                Text = "",
                DialogResult = DialogResult.Cancel
            };
            btnClose.Click += (s, e) => Close();
            pnlHeader.Controls.Add(lblDialogTitle);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Resize += (s, e) =>
            {
                int pad = Theme.S(this, 26);
                lblDialogTitle.SetBounds(pad, Theme.S(this, 12), pnlHeader.Width - pad * 2 - Theme.S(this, 40), Theme.S(this, 40));
                btnClose.Location = new Point(pnlHeader.Width - pad - btnClose.Width, (pnlHeader.Height - btnClose.Height) / 2);
            };
            CancelButton = btnClose;

            // Footer
            pnlFooter.Height = Theme.S(this, 72);
            pnlFooter.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawLine(pen, Theme.S(this, 26), 0, pnlFooter.Width - Theme.S(this, 26), 0);
            };

            btnHapus = new RoundedButton
            {
                Text = "Hapus",
                Icon = IconKind.Trash,
                Variant = ButtonVariant.Danger,
                Size = new Size(Theme.S(this, 102), Theme.S(this, 42))
            };
            btnHapus.Click += OnHapusClick;

            btnCatatanBuku = new RoundedButton
            {
                Text = "Catatan",
                Icon = IconKind.NoteEdit,
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 118), Theme.S(this, 42))
            };
            btnCatatanBuku.Click += OnCatatanBukuClick;

            btnUbah = new RoundedButton
            {
                Text = "Ubah",
                Icon = IconKind.EditPencil,
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 100), Theme.S(this, 42))
            };
            btnUbah.Click += OnUbahClick;

            btnBaca = new RoundedButton
            {
                Text = "Baca",
                Icon = IconKind.OpenBook,
                Variant = ButtonVariant.Primary,
                Size = new Size(Theme.S(this, 116), Theme.S(this, 42))
            };
            btnBaca.Click += OnBacaClick;

            pnlFooter.Controls.AddRange(new Control[] { btnHapus, btnCatatanBuku, btnUbah, btnBaca });
            pnlFooter.Resize += (s, e) =>
            {
                int pad = Theme.S(this, 26);
                int gap = Theme.S(this, 8);
                int top = (pnlFooter.Height - btnBaca.Height) / 2;
                btnHapus.Location = new Point(pad, top);
                btnBaca.Location = new Point(pnlFooter.Width - pad - btnBaca.Width, top);
                btnUbah.Location = new Point(btnBaca.Left - gap - btnUbah.Width, top);
                btnCatatanBuku.Location = new Point(btnUbah.Left - gap - btnCatatanBuku.Width, top);
            };

            // Konten Scrollable
            pnlCoverBox = new Panel { BackColor = Theme.Surface };
            pnlCoverBox.Paint += (s, e) =>
            {
                if (_buku == null) return;
                BookCoverRenderer.DrawCover(e.Graphics, new Rectangle(0, 0, pnlCoverBox.Width, pnlCoverBox.Height),
                    _buku.Judul, _buku.Penulis);
            };

            lblJudul = new Label
            {
                Font = Theme.DialogHeading,
                ForeColor = Theme.Primary,
                BackColor = Theme.Surface,
                AutoSize = false,
                UseMnemonic = false
            };

            lblPenulisTahun = new Label
            {
                Font = Theme.Body,
                ForeColor = Theme.Muted,
                BackColor = Theme.Surface,
                AutoSize = false,
                UseMnemonic = false
            };

            pnlBadgeHost = new Panel { BackColor = Theme.Surface, Height = Theme.S(this, 28) };
            pnlBadgeHost.Paint += (s, e) =>
            {
                if (_buku == null) return;
                Size sz = Theme.MeasureStatusBadge(this, _buku.StatusBaca);
                Theme.DrawStatusBadge(e.Graphics, this, _buku.StatusBaca, new Rectangle(0, 0, sz.Width, sz.Height));
            };

            lblMetaTambahan = new Label
            {
                Font = Theme.Small,
                ForeColor = Theme.Muted,
                BackColor = Theme.Surface,
                AutoSize = false,
                UseMnemonic = false
            };

            lblKategoriCaption = BuatCaption("Kategori");
            txtKategori = new InputBox { ReadOnly = true, FillColor = Theme.Surface, TabStop = false };
            txtKategori.Inner.TabStop = false;
            txtKategori.Inner.GotFocus += (s, e) =>
            {
                txtKategori.Inner.SelectionLength = 0;
                btnBaca.Focus();
            };

            lblStatusCaption = BuatCaption("Status baca");
            cmbStatus = new InputCombo();
            foreach (var st in Theme.StatusBaca) cmbStatus.Items.Add(st);
            cmbStatus.Inner.SelectedIndexChanged += OnStatusChanged;

            lblSinopsisCaption = BuatCaption("Sinopsis");
            lblSinopsisIsi = new Label
            {
                Font = Theme.Body,
                ForeColor = Theme.Muted,
                BackColor = Theme.Surface,
                AutoSize = false,
                UseMnemonic = false
            };

            pnlScroll.Controls.AddRange(new Control[]
            {
                pnlCoverBox, lblJudul, lblPenulisTahun, pnlBadgeHost, lblMetaTambahan,
                lblKategoriCaption, txtKategori, lblStatusCaption, cmbStatus,
                lblSinopsisCaption, lblSinopsisIsi
            });

            Controls.Add(pnlScroll);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
        }

        private Label lblKategoriCaption = null!;
        private Label lblStatusCaption = null!;
        private Label lblSinopsisCaption = null!;

        private Label BuatCaption(string teks) => new()
        {
            Text = teks,
            Font = Theme.SmallBold,
            ForeColor = Theme.Ink,
            BackColor = Theme.Surface,
            AutoSize = false,
            TextAlign = ContentAlignment.BottomLeft
        };

        private void MuatData()
        {
            _buku = DatabaseHelper.GetBook(_bookId);
            if (_buku == null)
            {
                Close();
                return;
            }

            Text = $"Detail buku — {_buku.Judul}";
            lblJudul.Text = _buku.Judul;

            var subParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(_buku.Penulis)) subParts.Add(_buku.Penulis);
            if (_buku.TahunTerbit.HasValue) subParts.Add(_buku.TahunTerbit.Value.ToString());
            if (!string.IsNullOrWhiteSpace(_buku.Penerbit)) subParts.Add(_buku.Penerbit);
            lblPenulisTahun.Text = subParts.Count > 0 ? string.Join("   ·   ", subParts) : "-";

            // Metadata tambahan bila tersedia (ISBN, tag, nama file & status ketersediaan, tanggal)
            var extra = new List<string>();
            if (!string.IsNullOrWhiteSpace(_buku.ISBN)) extra.Add($"ISBN {_buku.ISBN}");
            if (!string.IsNullOrWhiteSpace(_buku.Tags)) extra.Add($"Tag: {_buku.Tags}");
            if (!string.IsNullOrWhiteSpace(_buku.FilePath))
            {
                string fn = Path.GetFileName(_buku.FilePath);
                extra.Add(File.Exists(_buku.FilePath) ? $"PDF: {fn}" : $"PDF tidak ditemukan: {fn}");
            }
            if (!string.IsNullOrWhiteSpace(_buku.TanggalSelesai) && _buku.StatusBaca == "Selesai")
                extra.Add($"Selesai {Theme.FormatTanggal(_buku.TanggalSelesai)}");
            if (_buku.HalamanTerakhir.HasValue)
                extra.Add($"Hlm. terakhir {_buku.HalamanTerakhir.Value}");
            lblMetaTambahan.Text = string.Join("   ·   ", extra);

            int jumlahCatatan = DatabaseHelper.CountNotesReferencingBook(_buku.Id);
            btnCatatanBuku.Text = jumlahCatatan > 0 ? $"Catatan ({jumlahCatatan})" : "+ Catat";

            txtKategori.Text = string.IsNullOrWhiteSpace(_buku.Kategori) ? "Tanpa Kategori" : _buku.Kategori;

            _memuatStatus = true;
            try
            {
                int idx = cmbStatus.Inner.FindStringExact(_buku.StatusBaca);
                cmbStatus.SelectedIndex = idx >= 0 ? idx : 0;
            }
            finally
            {
                _memuatStatus = false;
            }

            lblSinopsisIsi.Text = string.IsNullOrWhiteSpace(_buku.Sinopsis)
                ? "Belum ada sinopsis atau catatan awal untuk buku ini."
                : _buku.Sinopsis;

            pnlCoverBox.Invalidate();
            pnlBadgeHost.Invalidate();
            TataUlangIsi();
        }

        private void TataUlangIsi()
        {
            if (_buku == null) return;
            int pad = Theme.S(this, 26);
            int availW = pnlScroll.ClientSize.Width - pad * 2;
            if (availW < 180) return;

            int ox = pad + pnlScroll.AutoScrollPosition.X;
            int y = Theme.S(this, 6) + pnlScroll.AutoScrollPosition.Y;
            int startY = y;

            int coverW = Theme.S(this, 112);
            int coverH = Theme.S(this, 156);
            pnlCoverBox.SetBounds(ox, y, coverW, coverH);

            int infoX = ox + coverW + Theme.S(this, 22);
            int infoW = Math.Max(120, availW - coverW - Theme.S(this, 22));
            int iy = y + Theme.S(this, 4);

            // Ukur tinggi judul utuh (multi-baris tanpa terpotong)
            Size judulSz = TextRenderer.MeasureText(lblJudul.Text, lblJudul.Font, new Size(infoW, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int judulH = Math.Max(Theme.S(this, 30), judulSz.Height + Theme.S(this, 4));
            lblJudul.SetBounds(infoX, iy, infoW, judulH);
            iy += judulH + Theme.S(this, 4);

            Size subSz = TextRenderer.MeasureText(lblPenulisTahun.Text, lblPenulisTahun.Font, new Size(infoW, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int subH = Math.Max(Theme.S(this, 22), subSz.Height + 2);
            lblPenulisTahun.SetBounds(infoX, iy, infoW, subH);
            iy += subH + Theme.S(this, 10);

            pnlBadgeHost.SetBounds(infoX, iy, infoW, Theme.S(this, 28));
            iy += Theme.S(this, 34);

            if (!string.IsNullOrWhiteSpace(lblMetaTambahan.Text))
            {
                lblMetaTambahan.Visible = true;
                Size metaSz = TextRenderer.MeasureText(lblMetaTambahan.Text, lblMetaTambahan.Font, new Size(infoW, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                int metaH = Math.Max(Theme.S(this, 18), metaSz.Height + 2);
                lblMetaTambahan.SetBounds(infoX, iy, infoW, metaH);
                iy += metaH;
            }
            else
            {
                lblMetaTambahan.Visible = false;
            }

            y = Math.Max(y + coverH, iy) + Theme.S(this, 22);

            // Baris 2 kolom: Kategori & Status baca
            int gap = Theme.S(this, 16);
            int colW = (availW - gap) / 2;
            int capH = Theme.S(this, 22);
            int inpH = Theme.S(this, 42);

            lblKategoriCaption.SetBounds(ox, y, colW, capH);
            lblStatusCaption.SetBounds(ox + colW + gap, y, colW, capH);
            y += capH + Theme.S(this, 6);

            txtKategori.SetBounds(ox, y, colW, inpH);
            cmbStatus.SetBounds(ox + colW + gap, y, colW, inpH);
            y += inpH + Theme.S(this, 20);

            // Sinopsis
            lblSinopsisCaption.SetBounds(ox, y, availW, capH);
            y += capH + Theme.S(this, 8);

            Size sinSz = TextRenderer.MeasureText(lblSinopsisIsi.Text, lblSinopsisIsi.Font, new Size(availW, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            int sinH = Math.Max(Theme.S(this, 48), sinSz.Height + Theme.S(this, 8));
            lblSinopsisIsi.SetBounds(ox, y, availW, sinH);
            y += sinH + Theme.S(this, 16);

            int totalContentH = y - startY;
            pnlScroll.AutoScrollMinSize = new Size(0, totalContentH + Theme.S(this, 12));
        }

        private void OnStatusChanged(object? sender, EventArgs e)
        {
            if (_memuatStatus || _buku == null || cmbStatus.SelectedIndex < 0) return;
            string statusBaru = cmbStatus.Inner.Text;
            if (string.IsNullOrWhiteSpace(statusBaru) || statusBaru == _buku.StatusBaca) return;

            DatabaseHelper.UpdateBookStatus(_buku.Id, statusBaru);
            MuatData();
        }

        private void OnUbahClick(object? sender, EventArgs e)
        {
            if (_buku == null) return;
            if (BukuActionHelper.UbahBuku(this, _buku.Id))
                MuatData();
        }

        private void OnBacaClick(object? sender, EventArgs e)
        {
            if (_buku == null) return;
            if (BukuActionHelper.BukaPembacaPdf(this, _buku.Id))
                MuatData();
        }

        private void OnCatatanBukuClick(object? sender, EventArgs e)
        {
            if (_buku == null) return;
            int idBuku = _buku.Id;
            int jumlah = DatabaseHelper.CountNotesReferencingBook(idBuku);
            var main = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            Close();
            if (jumlah > 0)
                main?.BukaCatatanUntukBuku(idBuku, buatBaru: false);
            else
                main?.BukaCatatanUntukBuku(idBuku, buatBaru: true);
        }

        private void OnHapusClick(object? sender, EventArgs e)
        {
            if (_buku == null) return;
            if (BukuActionHelper.KonfirmasiDanHapusBuku(this, _buku.Id))
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
