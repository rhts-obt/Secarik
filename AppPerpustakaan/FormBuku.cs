namespace AppPerpustakaan
{
    /// <summary>
    /// Dialog "Tambah / Ubah Buku": unggah PDF + metadata katalog (judul, penulis, kategori, status, tag, sinopsis).
    /// </summary>
    public class FormBuku : Form
    {
        private readonly Ebook? _edit;
        private string _filePath = "";

        private readonly Panel pnlScroll = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Canvas };
        private readonly Panel pnlBawah = new() { Dock = DockStyle.Bottom, BackColor = Theme.Sidebar };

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
        private InputBox txtIsbn = null!;
        private InputBox txtTags = null!;
        private InputBox txtSinopsis = null!;
        private InputCombo cmbKategori = null!;
        private readonly List<RadioButton> rbStatus = new();

        private readonly List<(Control[] Items, int Height)> _rows = new();

        public FormBuku(Ebook? edit = null)
        {
            _edit = edit;

            AutoScaleMode = AutoScaleMode.None;
            Font = Theme.Body;
            BackColor = Theme.Canvas;
            Text = edit == null ? "Tambah Buku Baru" : "Ubah Data Buku";
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(Theme.S(this, 720), Theme.S(this, 780));
            MinimumSize = new Size(Theme.S(this, 620), Theme.S(this, 560));
            AllowDrop = true;
            DragEnter += OnDragEnterPdf;
            DragDrop += OnDragDropPdf;

            BuildUi();
            IsiDataAwal();

            pnlScroll.Resize += (s, e) => RelayoutRows();
            Shown += (s, e) => RelayoutRows();
        }

        // ============================ UI ============================

        private void BuildUi()
        {
            // --- Bilah tombol bawah ---
            pnlBawah.Height = Theme.S(this, 68);
            pnlBawah.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawLine(pen, 0, 0, pnlBawah.Width, 0);
            };

            btnSimpan = new RoundedButton
            {
                Text = _edit == null ? "Simpan ke Perpustakaan" : "Simpan Perubahan",
                Variant = ButtonVariant.Primary,
                Size = new Size(Theme.S(this, 220), Theme.S(this, 42))
            };
            btnSimpan.Click += (s, e) => Simpan();

            btnBatal = new RoundedButton
            {
                Text = "Batal",
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 110), Theme.S(this, 42)),
                DialogResult = DialogResult.Cancel
            };
            pnlBawah.Controls.Add(btnSimpan);
            pnlBawah.Controls.Add(btnBatal);
            pnlBawah.Resize += (s, e) =>
            {
                int gap = Theme.S(this, 10), pad = Theme.S(this, 24);
                int top = (pnlBawah.Height - btnSimpan.Height) / 2;
                btnSimpan.Location = new Point(pnlBawah.Width - pad - btnSimpan.Width, top);
                btnBatal.Location = new Point(btnSimpan.Left - gap - btnBatal.Width, top);
            };
            CancelButton = btnBatal;

            Controls.Add(pnlScroll);
            Controls.Add(pnlBawah);

            // --- Bagian 1: Berkas ---
            AddRow(38, SectionHeader("1", "Berkas & Dokumen Buku"));
            BuildDropZone();
            AddRow(124, dropZone);
            lblFileInfo = new Label
            {
                Text = "Belum ada file dipilih (wajib)",
                ForeColor = Theme.Muted,
                Font = Theme.Small,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
            AddRow(28, lblFileInfo);

            // --- Bagian 2: Informasi dasar ---
            AddRow(38, SectionHeader("2", "Informasi Dasar Buku"));
            txtJudul = new InputBox { PlaceholderText = "Contoh: Clean Code: A Handbook of Agile Software Craftsmanship" };
            AddRow(72, Field("Judul Lengkap Buku", txtJudul, true));
            txtPenulis = new InputBox { PlaceholderText = "Pisahkan beberapa penulis dengan koma" };
            AddRow(72, Field("Penulis / Pengarang", txtPenulis, true));
            txtTahun = new InputBox { PlaceholderText = "Contoh: 2008", MaxLength = 4 };
            txtPenerbit = new InputBox { PlaceholderText = "Contoh: Prentice Hall" };
            AddRow(72, Field("Tahun Terbit", txtTahun), Field("Penerbit", txtPenerbit));
            txtIsbn = new InputBox { PlaceholderText = "978-xxxxxxxxxx" };
            cmbKategori = new InputCombo();
            AddRow(72, Field("Nomor ISBN", txtIsbn), Field("Kategori", cmbKategori));

            // --- Bagian 3: Klasifikasi & status ---
            AddRow(38, SectionHeader("3", "Klasifikasi & Status Bacaan"));
            var flowStatus = new FlowLayoutPanel { BackColor = Theme.Canvas, WrapContents = true };
            foreach (var st in Theme.StatusBaca)
            {
                var rb = new RadioButton
                {
                    Text = st,
                    AutoSize = true,
                    Font = Theme.Body,
                    ForeColor = Theme.Ink,
                    BackColor = Theme.Canvas,
                    Margin = new Padding(0, Theme.S(this, 6), Theme.S(this, 22), 0),
                    Cursor = Cursors.Hand
                };
                rbStatus.Add(rb);
                flowStatus.Controls.Add(rb);
            }
            AddRow(70, Field("Status Bacaan Saat Ini", flowStatus));
            txtTags = new InputBox { PlaceholderText = "#arsitektur, #riset, #referensi (pisahkan dengan koma)" };
            AddRow(72, Field("Label / Tag Topik", txtTags));

            // --- Bagian 4: Sinopsis ---
            AddRow(38, SectionHeader("4", "Sinopsis & Catatan Awal"));
            txtSinopsis = new InputBox
            {
                Multiline = true,
                PlaceholderText = "Tuliskan ringkasan singkat, tujuan membaca, atau catatan awal tentang buku ini..."
            };
            AddRow(150, Field("Ringkasan / Sinopsis", txtSinopsis));
        }

        private void BuildDropZone()
        {
            dropZone = new RoundedPanel
            {
                FillColor = Theme.Sidebar,
                BorderColor = Theme.BorderStrong,
                Radius = 12,
                AllowDrop = true,
                Cursor = Cursors.Hand
            };
            lblDropText = new Label
            {
                Text = "Tarik & lepas file PDF buku di sini",
                Font = Theme.SubHeading,
                ForeColor = Theme.Ink,
                BackColor = Theme.Sidebar,
                TextAlign = ContentAlignment.BottomCenter,
                AllowDrop = true,
                Dock = DockStyle.Top,
                Height = Theme.S(this, 60)
            };
            btnJelajah = new RoundedButton
            {
                Text = "Jelajahi File Lokal",
                Variant = ButtonVariant.Secondary,
                Size = new Size(Theme.S(this, 190), Theme.S(this, 38))
            };
            btnJelajah.Click += (s, e) => PilihFile();
            dropZone.Controls.Add(btnJelajah);
            dropZone.Controls.Add(lblDropText);
            dropZone.Resize += (s, e) =>
            {
                btnJelajah.Left = (dropZone.Width - btnJelajah.Width) / 2;
                btnJelajah.Top = dropZone.Height - btnJelajah.Height - Theme.S(this, 14);
            };

            foreach (Control c in new Control[] { dropZone, lblDropText })
            {
                c.DragEnter += OnDragEnterPdf;
                c.DragDrop += OnDragDropPdf;
            }
            dropZone.Click += (s, e) => PilihFile();
            lblDropText.Click += (s, e) => PilihFile();
        }

        private Control SectionHeader(string nomor, string judul)
        {
            return new Label
            {
                Text = $"{nomor}   {judul}",
                Font = Theme.SubHeading,
                ForeColor = Theme.Primary,
                BackColor = Theme.Canvas,
                TextAlign = ContentAlignment.BottomLeft
            };
        }

        private Control Field(string label, Control input, bool wajib = false)
        {
            var panel = new Panel { BackColor = Theme.Canvas };
            var lbl = new Label
            {
                Text = wajib ? label + "  *" : label,
                Dock = DockStyle.Top,
                Height = Theme.S(this, 24),
                Font = Theme.BodyBold,
                ForeColor = Theme.Ink,
                BackColor = Theme.Canvas,
                TextAlign = ContentAlignment.BottomLeft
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
            int pad = Theme.S(this, 24);
            int gap = Theme.S(this, 16);
            int width = pnlScroll.ClientSize.Width - pad * 2;
            if (width < 100) return;

            int y = pad + pnlScroll.AutoScrollPosition.Y;
            int x0 = pad + pnlScroll.AutoScrollPosition.X;
            int total = pad;
            foreach (var (items, height) in _rows)
            {
                int n = items.Length;
                int itemW = (width - gap * (n - 1)) / n;
                for (int i = 0; i < n; i++)
                    items[i].SetBounds(x0 + i * (itemW + gap), y, itemW, height);
                y += height + Theme.S(this, 6);
                total += height + Theme.S(this, 6);
            }
            pnlScroll.AutoScrollMinSize = new Size(0, total + pad);
        }

        // ============================ Data ============================

        private void IsiDataAwal()
        {
            // Kategori dari tabel Categories
            cmbKategori.Items.Add("— Tanpa Kategori —");
            try
            {
                foreach (var c in DatabaseHelper.GetCategories())
                    cmbKategori.Items.Add(c.NamaKategori);
            }
            catch { /* abaikan, dropdown tetap berisi opsi kosong */ }
            cmbKategori.SelectedIndex = 0;

            rbStatus[0].Checked = true;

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
            foreach (var rb in rbStatus) rb.Checked = rb.Text == _edit.StatusBaca;
            if (!rbStatus.Any(r => r.Checked)) rbStatus[0].Checked = true;
        }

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
                MessageBox.Show(this, "Hanya file PDF yang dapat ditambahkan.", "Format Tidak Didukung",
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
                info += $"   ·   {new FileInfo(_filePath).Length / 1048576.0:0.0} MB";
            else
                info += "   ·   (file tidak ditemukan di lokasi ini)";
            lblFileInfo.Text = "✔  " + info;
            lblFileInfo.ForeColor = Theme.Primary;
        }

        private void Simpan()
        {
            string judul = txtJudul.Text.Trim();
            string penulis = txtPenulis.Text.Trim();

            if (string.IsNullOrEmpty(_filePath))
            {
                Peringatan("Pilih file PDF buku terlebih dahulu.");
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
                    Peringatan("Tahun terbit tidak valid (contoh: 2008).");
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
            b.StatusBaca = rbStatus.FirstOrDefault(r => r.Checked)?.Text ?? "Belum Dibaca";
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
