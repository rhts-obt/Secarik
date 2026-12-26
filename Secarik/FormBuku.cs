// ============================================================================
// FILE        : FormBuku.cs
// PERAN       : Dialog modal "Tambah buku" / "Ubah buku" (09-Form-Buku.png).
//               Mendukung drag-and-drop PDF, pilih file lokal, pengisian judul
//               otomatis ketika kosong, tata letak 2 kolom responsif, body yang
//               dapat digulir, serta jendela yang dapat diubah ukurannya agar
//               tombol Simpan & Batal selalu terjangkau di layar laptop kecil.
// DAFTAR ISI  :
//   1. Field & Konstruktor     : Ukuran adaptif layar, AllowDrop PDF
//   2. Pembangun UI Terprogram : Header, Dropzone, Grid 2 kolom, Sticky Footer
//   3. Inisialisasi Data Awal  : Dropdown Kategori & Status baca, mode Edit
//   4. Penanganan File PDF     : DragEnter/Drop, PilihFile, AturFile (auto-judul)
//   5. Validasi & Simpan DB    : Simpan(), Peringatan()
// TERKAIT     : Models.cs (Ebook), DatabaseHelper.cs, Theme.cs, CustomControls.cs
// ============================================================================

namespace AppPerpustakaan
{
    /// <summary>
    /// Dialog modal "Tambah / Ubah Buku": unggah PDF + metadata katalog lengkap.
    /// </summary>
    public class FormBuku : Form
    {
        private readonly Ebook? _edit;
        private string _filePath = "";

        private readonly Panel pnlAtas = new() { Dock = DockStyle.Top, BackColor = Theme.Surface };
        private readonly Panel pnlScroll = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Surface };
        private readonly Panel pnlBawah = new() { Dock = DockStyle.Bottom, BackColor = Theme.Surface };

        private Label lblTitleHeader = null!;
        private NavButton btnCloseHeader = null!;
        private RoundedPanel dropZone = null!;
        private Label lblDropText = null!;
        private Label lblFileInfo = null!;
        private RoundedButton btnJelajah = null!;
        private RoundedButton btnSimpan = null!;
        private RoundedButton btnBatal = null!;

        private InputBox txtJudul = null!;
        private InputBox txtPenulis = null!;
        private InputBox txtTahun = null!;
        private InputBox txtPenerbit = null!;
        private InputCombo cmbKategori = null!;
        private InputCombo cmbStatus = null!;
        private InputBox txtIsbn = null!;
        private InputBox txtTags = null!;
        private InputBox txtSinopsis = null!;

        private readonly List<(Control[] Items, int Height)> _rows = new();

        public FormBuku(Ebook? edit = null)
        {
            _edit = edit;

            AutoScaleMode = AutoScaleMode.None;
            Font = Theme.Body;
            BackColor = Theme.Surface;
            Text = edit == null ? "Tambah buku" : "Ubah buku";
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;

            // Adaptif terhadap layar laptop kecil agar tombol Simpan & Batal selalu terjangkau
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            int targetW = Math.Min(Theme.S(this, 700), Math.Max(Theme.S(this, 520), workArea.Width - 64));
            int targetH = Math.Min(Theme.S(this, 720), Math.Max(Theme.S(this, 460), workArea.Height - 64));
            ClientSize = new Size(targetW, targetH);
            MinimumSize = new Size(Theme.S(this, 520), Theme.S(this, 440));

            AllowDrop = true;
            DragEnter += OnDragEnterPdf;
            DragDrop += OnDragDropPdf;

            BuildUi();
            IsiDataAwal();

            pnlScroll.Resize += (s, e) => RelayoutRows();
            Shown += (s, e) => RelayoutRows();
        }

        // ==================== 2. PEMBANGUN UI TERPROGRAM ====================

        private void BuildUi()
        {
            // Header atas
            pnlAtas.Height = Theme.S(this, 62);
            lblTitleHeader = new Label
            {
                Text = _edit == null ? "Tambah buku" : "Ubah buku",
                Font = Theme.DialogHeading,
                ForeColor = Theme.Ink,
                BackColor = Theme.Surface,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            };
            btnCloseHeader = new NavButton
            {
                Icon = IconKind.Close,
                Size = new Size(Theme.S(this, 34), Theme.S(this, 34)),
                Text = "",
                DialogResult = DialogResult.Cancel
            };
            btnCloseHeader.Click += (s, e) => Close();
            pnlAtas.Controls.Add(lblTitleHeader);
            pnlAtas.Controls.Add(btnCloseHeader);
            pnlAtas.Resize += (s, e) =>
            {
                int pad = Theme.S(this, 28);
                lblTitleHeader.SetBounds(pad, Theme.S(this, 14), pnlAtas.Width - pad * 2 - Theme.S(this, 40), Theme.S(this, 38));
                btnCloseHeader.Location = new Point(pnlAtas.Width - pad - btnCloseHeader.Width, (pnlAtas.Height - btnCloseHeader.Height) / 2);
            };

            // Sticky footer bawah
            pnlBawah.Height = Theme.S(this, 72);
            pnlBawah.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawLine(pen, Theme.S(this, 28), 0, pnlBawah.Width - Theme.S(this, 28), 0);
            };

            btnSimpan = new RoundedButton
            {
                Text = _edit == null ? "Simpan buku" : "Simpan perubahan",
                Icon = IconKind.SaveFloppy,
                Variant = ButtonVariant.Primary,
                Size = new Size(Theme.S(this, _edit == null ? 168 : 196), Theme.S(this, 42))
            };
            btnSimpan.Click += (s, e) => Simpan();

            btnBatal = new RoundedButton
            {
                Text = "Batal",
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 106), Theme.S(this, 42)),
                DialogResult = DialogResult.Cancel
            };
            pnlBawah.Controls.Add(btnSimpan);
            pnlBawah.Controls.Add(btnBatal);
            pnlBawah.Resize += (s, e) =>
            {
                int gap = Theme.S(this, 12), pad = Theme.S(this, 28);
                int top = (pnlBawah.Height - btnSimpan.Height) / 2;
                btnSimpan.Location = new Point(pnlBawah.Width - pad - btnSimpan.Width, top);
                btnBatal.Location = new Point(btnSimpan.Left - gap - btnBatal.Width, top);
            };
            CancelButton = btnBatal;

            // Isi formulir (sesuai 09-Form-Buku.png)
            BuildDropZone();
            AddRow(86, dropZone);

            txtJudul = new InputBox { PlaceholderText = "Judul lengkap buku" };
            txtPenulis = new InputBox { PlaceholderText = "Pisahkan beberapa penulis dengan koma" };
            AddRow(68, Field("Judul buku", txtJudul), Field("Penulis", txtPenulis));

            txtTahun = new InputBox { PlaceholderText = "Contoh: 2016", MaxLength = 4 };
            txtPenerbit = new InputBox { PlaceholderText = "Nama penerbit" };
            AddRow(68, Field("Tahun terbit", txtTahun), Field("Penerbit", txtPenerbit));

            cmbKategori = new InputCombo();
            cmbStatus = new InputCombo();
            AddRow(68, Field("Kategori", cmbKategori), Field("Status baca", cmbStatus));

            txtIsbn = new InputBox { PlaceholderText = "978xxxxxxxxxx" };
            txtTags = new InputBox { PlaceholderText = "fokus, produktivitas" };
            AddRow(68, Field("ISBN", txtIsbn), Field("Tag / topik", txtTags));

            txtSinopsis = new InputBox
            {
                Multiline = true,
                PlaceholderText = "Tuliskan ringkasan singkat, tujuan membaca, atau catatan awal..."
            };
            AddRow(118, Field("Sinopsis", txtSinopsis));

            Controls.Add(pnlScroll);
            Controls.Add(pnlBawah);
            Controls.Add(pnlAtas);
        }

        private void BuildDropZone()
        {
            Color dzBg = Color.FromArgb(241, 246, 241);
            Color dzBorder = Color.FromArgb(196, 214, 200);

            dropZone = new RoundedPanel
            {
                FillColor = dzBg,
                BorderColor = dzBorder,
                Radius = 14,
                AllowDrop = true,
                Cursor = Cursors.Hand
            };

            lblDropText = new Label
            {
                Text = "Tarik PDF ke sini atau pilih dari komputer",
                Font = Theme.BodyMedium,
                ForeColor = Theme.Ink,
                BackColor = dzBg,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                AllowDrop = true
            };

            lblFileInfo = new Label
            {
                Text = "Berkas PDF lokal (wajib)",
                ForeColor = Theme.Muted,
                BackColor = dzBg,
                Font = Theme.Small,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                AllowDrop = true,
                UseMnemonic = false
            };

            btnJelajah = new RoundedButton
            {
                Text = "Pilih PDF",
                Icon = IconKind.Folder,
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 132), Theme.S(this, 38))
            };
            btnJelajah.Click += (s, e) => PilihFile();

            dropZone.Controls.AddRange(new Control[] { btnJelajah, lblDropText, lblFileInfo });
            dropZone.Paint += (s, e) =>
            {
                int isz = Theme.S(this, 26);
                var ir = new Rectangle(Theme.S(this, 20), (dropZone.Height - isz) / 2, isz, isz);
                UiIcons.Draw(e.Graphics, IconKind.PdfUpload, ir, Theme.Primary, 1.8f);
            };
            dropZone.Resize += (s, e) =>
            {
                int padR = Theme.S(this, 18);
                btnJelajah.Location = new Point(dropZone.Width - padR - btnJelajah.Width, (dropZone.Height - btnJelajah.Height) / 2);
                int tx = Theme.S(this, 58);
                int tw = Math.Max(60, btnJelajah.Left - tx - Theme.S(this, 12));
                lblDropText.SetBounds(tx, Theme.S(this, 19), tw, Theme.S(this, 23));
                lblFileInfo.SetBounds(tx, Theme.S(this, 43), tw, Theme.S(this, 21));
            };

            foreach (Control c in new Control[] { dropZone, lblDropText, lblFileInfo })
            {
                c.DragEnter += OnDragEnterPdf;
                c.DragDrop += OnDragDropPdf;
                c.Click += (s, e) => PilihFile();
            }
        }

        private Control Field(string label, Control input)
        {
            var panel = new Panel { BackColor = Theme.Surface };
            var lbl = new Label
            {
                Text = label,
                Dock = DockStyle.Top,
                Height = Theme.S(this, 23),
                Font = Theme.SmallBold,
                ForeColor = Theme.Ink,
                BackColor = Theme.Surface,
                TextAlign = ContentAlignment.TopLeft
            };
            input.Dock = DockStyle.Fill;
            panel.Controls.Add(input);
            panel.Controls.Add(lbl);
            return panel;
        }

        private void AddRow(int height, params Control[] items)
        {
            foreach (var c in items) pnlScroll.Controls.Add(c);
            _rows.Add((items, Theme.S(this, height)));
        }

        private void RelayoutRows()
        {
            int padX = Theme.S(this, 28);
            int gapX = Theme.S(this, 16);
            int gapY = Theme.S(this, 12);
            int width = pnlScroll.ClientSize.Width - padX * 2;
            if (width < 120) return;

            int y = Theme.S(this, 6) + pnlScroll.AutoScrollPosition.Y;
            int x0 = padX + pnlScroll.AutoScrollPosition.X;
            int total = Theme.S(this, 6);

            foreach (var (items, height) in _rows)
            {
                int n = items.Length;
                int itemW = (width - gapX * (n - 1)) / n;
                for (int i = 0; i < n; i++)
                    items[i].SetBounds(x0 + i * (itemW + gapX), y, itemW, height);
                y += height + gapY;
                total += height + gapY;
            }
            pnlScroll.AutoScrollMinSize = new Size(0, total + Theme.S(this, 8));
        }

        // ==================== 3. INISIALISASI DATA AWAL ====================

        private void IsiDataAwal()
        {
            cmbKategori.Items.Add("Tanpa Kategori");
            try
            {
                foreach (var c in DatabaseHelper.GetCategories())
                    cmbKategori.Items.Add(c.NamaKategori);
            }
            catch { }
            cmbKategori.SelectedIndex = 0;

            foreach (var st in Theme.StatusBaca)
                cmbStatus.Items.Add(st);
            cmbStatus.SelectedIndex = 0;

            if (_edit == null) return;

            _filePath = _edit.FilePath;
            TampilkanInfoFile();
            txtJudul.Text = _edit.Judul;
            txtPenulis.Text = _edit.Penulis;
            txtTahun.Text = _edit.TahunTerbit?.ToString() ?? "";
            txtPenerbit.Text = _edit.Penerbit;
            txtIsbn.Text = _edit.ISBN;
            txtTags.Text = _edit.Tags;
            txtSinopsis.Text = _edit.Sinopsis;

            if (!string.IsNullOrWhiteSpace(_edit.Kategori))
            {
                int idx = cmbKategori.Inner.FindStringExact(_edit.Kategori);
                if (idx < 0) idx = cmbKategori.Inner.Items.Add(_edit.Kategori);
                cmbKategori.SelectedIndex = idx;
            }

            int idxSt = cmbStatus.Inner.FindStringExact(_edit.StatusBaca);
            cmbStatus.SelectedIndex = idxSt >= 0 ? idxSt : 0;
        }

        // ==================== 4. PENANGANAN FILE PDF ====================

        private void OnDragEnterPdf(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true &&
                e.Data.GetData(DataFormats.FileDrop) is string[] files &&
                files.Length > 0 && files[0].EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void OnDragDropPdf(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
                AturFile(files[0]);
        }

        private void PilihFile()
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                Title = "Pilih Buku PDF"
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                AturFile(dlg.FileName);
        }

        private void AturFile(string path)
        {
            if (!path.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
            {
                MessageBox.Show(this, "Hanya berkas berformat PDF yang dapat ditambahkan.", "Format Tidak Didukung",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _filePath = path;
            TampilkanInfoFile();

            if (string.IsNullOrWhiteSpace(txtJudul.Text))
                txtJudul.Text = Path.GetFileNameWithoutExtension(path).Replace('_', ' ').Trim();
        }

        private void TampilkanInfoFile()
        {
            if (string.IsNullOrEmpty(_filePath)) return;
            string info = Path.GetFileName(_filePath);
            if (File.Exists(_filePath))
            {
                info += $"   ·   {new FileInfo(_filePath).Length / 1048576.0:0.0} MB";
                lblFileInfo.ForeColor = Theme.Primary;
            }
            else
            {
                info += "   ·   (berkas tidak ditemukan di lokasi ini)";
                lblFileInfo.ForeColor = Theme.Danger;
            }
            lblFileInfo.Text = info;
        }

        // ==================== 5. VALIDASI & SIMPAN ====================

        private void Simpan()
        {
            string judul = txtJudul.Text.Trim();
            string penulis = txtPenulis.Text.Trim();

            if (string.IsNullOrEmpty(_filePath))
            {
                Peringatan("Pilih berkas PDF buku terlebih dahulu.");
                return;
            }
            if (string.IsNullOrEmpty(judul))
            {
                Peringatan("Judul buku tidak boleh kosong.");
                txtJudul.FocusInput();
                return;
            }
            if (string.IsNullOrEmpty(penulis))
            {
                Peringatan("Penulis buku tidak boleh kosong.");
                txtPenulis.FocusInput();
                return;
            }

            int? tahun = null;
            if (!string.IsNullOrWhiteSpace(txtTahun.Text))
            {
                if (!int.TryParse(txtTahun.Text.Trim(), out int t) || t < 1000 || t > DateTime.Now.Year + 1)
                {
                    Peringatan("Tahun terbit tidak valid (contoh: 2016).");
                    txtTahun.FocusInput();
                    return;
                }
                tahun = t;
            }

            var b = _edit ?? new Ebook();
            b.Judul = judul;
            b.Penulis = penulis;
            b.TahunTerbit = tahun;
            b.Penerbit = txtPenerbit.Text.Trim();
            b.ISBN = txtIsbn.Text.Trim();
            b.Kategori = cmbKategori.SelectedIndex > 0 ? cmbKategori.Inner.Text : "";
            b.StatusBaca = cmbStatus.SelectedIndex >= 0 ? cmbStatus.Inner.Text : "Belum Dibaca";
            b.Tags = txtTags.Text.Trim();
            b.Sinopsis = txtSinopsis.Text.Trim();
            b.FilePath = _filePath;

            try
            {
                if (_edit == null) DatabaseHelper.AddBook(b);
                else DatabaseHelper.UpdateBook(b);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Gagal menyimpan buku:\n" + ex.Message, "Kesalahan Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void Peringatan(string pesan) =>
            MessageBox.Show(this, pesan, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
