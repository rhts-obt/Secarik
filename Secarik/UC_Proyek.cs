// ============================================================================
// FILE        : UC_Proyek.cs
// PERAN       : Halaman Proyek & Kerangka Tulisan V3 (Tahap D1 · CR-021 & D2 · CR-008).
//               - Mengelola beberapa proyek riset/tulisan (aktif & arsip).
//               - Menyimpan urutan catatan independen per proyek (naik/turun/lepas)
//                 tanpa menggandakan atau menghapus catatan asli.
//               - Mengekspor kerangka proyek & seluruh catatan ke berkas Markdown (.md)
//                 UTF-8 lengkap dengan metadata sumber, tautan relatif, dan slug unik.
// ============================================================================

namespace AppPerpustakaan
{
    public sealed class UC_Proyek : UserControl
    {
        private bool _subscribed;
        private bool _disposing;
        private bool _tampilkanArsip;
        private int? _selectedProjectId;
        private List<Project> _projects = new();
        private List<ProjectNote> _items = new();

        private readonly ListBox lstProjects = new() { BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawFixed, IntegralHeight = false };
        private readonly ListBox lstNotes = new() { BorderStyle = BorderStyle.None, DrawMode = DrawMode.OwnerDrawFixed, IntegralHeight = false };
        private readonly InputBox txtNamaProyek = new() { PlaceholderText = "Nama proyek baru..." };
        private readonly Label lblDetailTitle = new() { Font = Theme.SubHeading, ForeColor = Theme.Primary, AutoEllipsis = true, UseMnemonic = false };
        private readonly Label lblDetailMeta = new() { Font = Theme.Small, ForeColor = Theme.Muted, UseMnemonic = false };
        private readonly InputCombo cmbTambahCatatan = new();
        private readonly RoundedButton btnToggleArsipView = new() { Text = "Tampilkan arsip", Variant = ButtonVariant.Ghost };
        private readonly RoundedButton btnArsipProyek = new() { Text = "Arsipkan", Variant = ButtonVariant.Secondary };
        private readonly RoundedButton btnEksporMd = new() { Text = "Ekspor Markdown", Icon = IconKind.Document, Variant = ButtonVariant.Primary };
        private readonly RoundedButton btnHapusProyek = new() { Text = "Hapus proyek", Icon = IconKind.Trash, Variant = ButtonVariant.Danger };

        private bool TidakAktif => Theme.IsDesignMode || _disposing || Disposing || IsDisposed;

        public UC_Proyek()
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.Canvas;
            Dock = DockStyle.Fill;
            Padding = new Padding(Theme.S(this, Theme.PageMarginX), Theme.S(this, 18), Theme.S(this, Theme.PageMarginX), Theme.S(this, 18));

            BuildLayout();
            if (Theme.IsDesignMode) return;

            AppEvents.DataChanged += OnDataChanged;
            _subscribed = true;
            MuatUlang();
        }

        protected override void Dispose(bool disposing)
        {
            _disposing = true;
            if (_subscribed)
            {
                AppEvents.DataChanged -= OnDataChanged;
                _subscribed = false;
            }
            base.Dispose(disposing);
        }

        private void OnDataChanged()
        {
            if (TidakAktif || !IsHandleCreated) return;
            if (Visible && Parent != null) MuatUlang();
        }

        private void BuildLayout()
        {
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = Theme.S(this, 72), BackColor = Theme.Canvas };
            var lblHeading = new Label
            {
                Text = "Proyek & kerangka tulisan",
                Font = Theme.Heading,
                ForeColor = Theme.Primary,
                Dock = DockStyle.Top,
                Height = Theme.S(this, 38),
                UseMnemonic = false
            };
            var lblSub = new Label
            {
                Text = "Susun ulang catatan yang sama di beberapa kerangka makalah atau riset tanpa menggandakan isinya.",
                Font = Theme.Body,
                ForeColor = Theme.Muted,
                Dock = DockStyle.Top,
                Height = Theme.S(this, 24),
                UseMnemonic = false
            };
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(lblHeading);

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Theme.Canvas
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Panel Kiri: Daftar Proyek
            var pnlLeft = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Theme.Surface,
                Margin = new Padding(0, 0, Theme.S(this, 10), 0),
                Padding = new Padding(Theme.S(this, 18))
            };

            var pnlLeftTop = new Panel { Dock = DockStyle.Top, Height = Theme.S(this, 34), BackColor = Theme.Surface };
            var lblLeftTitle = new Label
            {
                Text = "Daftar proyek",
                Font = Theme.SubHeading,
                ForeColor = Theme.Ink,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            btnToggleArsipView.Dock = DockStyle.Right;
            btnToggleArsipView.Width = Theme.S(this, 134);
            btnToggleArsipView.Click += (s, e) => { _tampilkanArsip = !_tampilkanArsip; MuatUlang(); };
            pnlLeftTop.Controls.Add(lblLeftTitle);
            pnlLeftTop.Controls.Add(btnToggleArsipView);

            var pnlCreateRow = new Panel { Dock = DockStyle.Top, Height = Theme.S(this, 54), Padding = new Padding(0, Theme.S(this, 6), 0, Theme.S(this, 8)), BackColor = Theme.Surface };
            txtNamaProyek.Dock = DockStyle.Fill;
            var pnlBtnAddWrap = new Panel { Dock = DockStyle.Right, Width = Theme.S(this, 96), Padding = new Padding(Theme.S(this, 8), 0, 0, 0), BackColor = Theme.Surface };
            var btnBuatProyek = new RoundedButton { Text = "Buat", Icon = IconKind.Plus, Dock = DockStyle.Fill };
            btnBuatProyek.Click += (s, e) => BuatProyekBaru();
            txtNamaProyek.Inner.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BuatProyekBaru(); } };
            pnlBtnAddWrap.Controls.Add(btnBuatProyek);
            pnlCreateRow.Controls.Add(txtNamaProyek);
            pnlCreateRow.Controls.Add(pnlBtnAddWrap);

            lstProjects.Dock = DockStyle.Fill;
            lstProjects.BackColor = Theme.Surface;
            lstProjects.ItemHeight = Theme.S(this, 56);
            lstProjects.DrawItem += DrawProjectItem;
            lstProjects.SelectedIndexChanged += (s, e) =>
            {
                if (lstProjects.SelectedItem is Project p)
                {
                    _selectedProjectId = p.Id;
                    MuatIsiProyekTerpilih();
                }
            };

            pnlLeft.Controls.Add(lstProjects);
            pnlLeft.Controls.Add(pnlCreateRow);
            pnlLeft.Controls.Add(pnlLeftTop);

            // Panel Kanan: Urutan Catatan Proyek & Ekspor Markdown
            var pnlRight = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Theme.Surface,
                Margin = new Padding(Theme.S(this, 10), 0, 0, 0),
                Padding = new Padding(Theme.S(this, 22))
            };

            var pnlRightTop = new Panel { Dock = DockStyle.Top, Height = Theme.S(this, 58), BackColor = Theme.Surface };
            var pnlTitleStack = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };
            lblDetailMeta.Dock = DockStyle.Top;
            lblDetailMeta.Height = Theme.S(this, 20);
            lblDetailTitle.Dock = DockStyle.Top;
            lblDetailTitle.Height = Theme.S(this, 30);
            pnlTitleStack.Controls.Add(lblDetailMeta);
            pnlTitleStack.Controls.Add(lblDetailTitle);

            var flowRightBtn = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Theme.Surface
            };
            btnEksporMd.Size = new Size(Theme.S(this, 168), Theme.S(this, 38));
            btnEksporMd.Click += (s, e) => EksporProyekKeMarkdown();
            btnArsipProyek.Size = new Size(Theme.S(this, 112), Theme.S(this, 38));
            btnArsipProyek.Click += (s, e) => ToggleArsipProyekAktif();
            btnHapusProyek.Size = new Size(Theme.S(this, 134), Theme.S(this, 38));
            btnHapusProyek.Click += (s, e) => HapusProyekAktif();
            flowRightBtn.Controls.AddRange(new Control[] { btnEksporMd, btnArsipProyek, btnHapusProyek });

            pnlRightTop.Controls.Add(pnlTitleStack);
            pnlRightTop.Controls.Add(flowRightBtn);

            var pnlAddNoteBar = new Panel { Dock = DockStyle.Top, Height = Theme.S(this, 52), Padding = new Padding(0, Theme.S(this, 4), 0, Theme.S(this, 8)), BackColor = Theme.Surface };
            cmbTambahCatatan.Dock = DockStyle.Fill;
            var pnlAddNoteBtnWrap = new Panel { Dock = DockStyle.Right, Width = Theme.S(this, 164), Padding = new Padding(Theme.S(this, 10), 0, 0, 0), BackColor = Theme.Surface };
            var btnAddNote = new RoundedButton { Text = "Tambah catatan", Icon = IconKind.Plus, Variant = ButtonVariant.Secondary, Dock = DockStyle.Fill };
            btnAddNote.Click += (s, e) => TambahCatatanKeProyek();
            pnlAddNoteBtnWrap.Controls.Add(btnAddNote);
            pnlAddNoteBar.Controls.Add(cmbTambahCatatan);
            pnlAddNoteBar.Controls.Add(pnlAddNoteBtnWrap);

            var pnlOrderFooter = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = Theme.S(this, 44),
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Theme.Surface,
                Padding = new Padding(0, Theme.S(this, 6), 0, 0)
            };
            var btnUp = new RoundedButton { Text = "Naikkan ↑", Variant = ButtonVariant.Secondary, Size = new Size(Theme.S(this, 106), Theme.S(this, 36)) };
            btnUp.Click += (s, e) => GeserUrutan(-1);
            var btnDown = new RoundedButton { Text = "Turunkan ↓", Variant = ButtonVariant.Secondary, Size = new Size(Theme.S(this, 114), Theme.S(this, 36)) };
            btnDown.Click += (s, e) => GeserUrutan(+1);
            var btnOpenNote = new RoundedButton { Text = "Buka di Catatan", Icon = IconKind.NoteEdit, Variant = ButtonVariant.Secondary, Size = new Size(Theme.S(this, 154), Theme.S(this, 36)) };
            btnOpenNote.Click += (s, e) => BukaCatatanTerpilih();
            var btnDetach = new RoundedButton { Text = "Lepas dari proyek", Variant = ButtonVariant.Danger, Size = new Size(Theme.S(this, 152), Theme.S(this, 36)) };
            btnDetach.Click += (s, e) => LepasCatatanDariProyek();
            pnlOrderFooter.Controls.AddRange(new Control[] { btnUp, btnDown, btnOpenNote, btnDetach });

            lstNotes.Dock = DockStyle.Fill;
            lstNotes.BackColor = Theme.Surface;
            lstNotes.ItemHeight = Theme.S(this, 60);
            lstNotes.DrawItem += DrawProjectNoteItem;
            lstNotes.DoubleClick += (s, e) => BukaCatatanTerpilih();

            pnlRight.Controls.Add(lstNotes);
            pnlRight.Controls.Add(pnlOrderFooter);
            pnlRight.Controls.Add(pnlAddNoteBar);
            pnlRight.Controls.Add(pnlRightTop);

            tbl.Controls.Add(pnlLeft, 0, 0);
            tbl.Controls.Add(pnlRight, 1, 0);

            Controls.Add(tbl);
            Controls.Add(pnlHeader);
        }

        private sealed class NoteComboItem
        {
            public Note Note { get; }
            public NoteComboItem(Note n) => Note = n;
            public override string ToString() => $"{Note.JudulTampil}   ({NoteTypes.LabelTampil(Note.Jenis)})";
        }

        public void MuatUlang()
        {
            if (TidakAktif) return;
            btnToggleArsipView.Text = _tampilkanArsip ? "Sembunyikan arsip" : "Tampilkan arsip";

            _projects = DatabaseHelper.GetProjects(includeArchived: _tampilkanArsip);
            if (_selectedProjectId.HasValue && !_projects.Any(p => p.Id == _selectedProjectId.Value))
                _selectedProjectId = _projects.FirstOrDefault()?.Id;
            if (!_selectedProjectId.HasValue)
                _selectedProjectId = _projects.FirstOrDefault()?.Id;

            lstProjects.BeginUpdate();
            lstProjects.Items.Clear();
            int selIdx = -1;
            for (int i = 0; i < _projects.Count; i++)
            {
                lstProjects.Items.Add(_projects[i]);
                if (_selectedProjectId == _projects[i].Id) selIdx = i;
            }
            lstProjects.EndUpdate();
            if (selIdx >= 0) lstProjects.SelectedIndex = selIdx;

            cmbTambahCatatan.Items.Clear();
            foreach (var n in DatabaseHelper.GetNotes())
                cmbTambahCatatan.Items.Add(new NoteComboItem(n));
            if (cmbTambahCatatan.Items.Count > 0) cmbTambahCatatan.SelectedIndex = 0;

            MuatIsiProyekTerpilih();
        }

        private void MuatIsiProyekTerpilih()
        {
            var proj = _projects.FirstOrDefault(p => p.Id == _selectedProjectId);
            bool ada = proj != null;
            btnArsipProyek.Enabled = ada;
            btnEksporMd.Enabled = ada;
            btnHapusProyek.Enabled = ada;

            if (proj == null)
            {
                lblDetailTitle.Text = "Belum ada proyek dipilih";
                lblDetailMeta.Text = "Buat proyek baru di panel kiri untuk mulai menyusun kerangka catatan.";
                lstNotes.Items.Clear();
                return;
            }

            _items = DatabaseHelper.GetProjectNotes(proj.Id);
            lblDetailTitle.Text = proj.NamaProyek + (proj.IsArchived ? "  [Diarsipkan]" : "");
            lblDetailMeta.Text = $"{_items.Count} catatan dalam kerangka   ·   Dibuat {Theme.FormatTanggal(proj.TanggalDibuat)}";
            btnArsipProyek.Text = proj.IsArchived ? "Aktifkan" : "Arsipkan";

            lstNotes.BeginUpdate();
            lstNotes.Items.Clear();
            foreach (var it in _items) lstNotes.Items.Add(it);
            lstNotes.EndUpdate();
            if (lstNotes.Items.Count > 0) lstNotes.SelectedIndex = 0;
        }

        private void DrawProjectItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstProjects.Items.Count) return;
            if (lstProjects.Items[e.Index] is not Project p) return;

            var g = e.Graphics;
            bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var card = new Rectangle(e.Bounds.X + 1, e.Bounds.Y + 2, e.Bounds.Width - 3, e.Bounds.Height - 5);
            using (var path = Theme.RoundRect(card, Theme.S(this, 11)))
            using (var fill = new SolidBrush(sel ? Theme.SelectedSoft : Theme.Surface))
                g.FillPath(fill, path);

            int isz = Theme.S(this, 18);
            UiIcons.Draw(g, IconKind.Folder, new Rectangle(card.X + Theme.S(this, 12), card.Y + (card.Height - isz) / 2, isz, isz),
                p.IsArchived ? Theme.Muted : Theme.Primary, 1.7f);

            int tx = card.X + Theme.S(this, 38);
            int tw = Math.Max(40, card.Right - tx - Theme.S(this, 10));
            const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(g, p.NamaProyek + (p.IsArchived ? " (Arsip)" : ""), Theme.BodyMedium,
                new Rectangle(tx, card.Y + Theme.S(this, 6), tw, Theme.S(this, 21)), Theme.Ink, tf);
            TextRenderer.DrawText(g, $"{p.JumlahCatatan} catatan", Theme.Small,
                new Rectangle(tx, card.Y + Theme.S(this, 26), tw, Theme.S(this, 18)), Theme.Muted, tf);
        }

        private void DrawProjectNoteItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstNotes.Items.Count) return;
            if (lstNotes.Items[e.Index] is not ProjectNote pn) return;

            var g = e.Graphics;
            bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            var card = new Rectangle(e.Bounds.X + 1, e.Bounds.Y + 2, e.Bounds.Width - 3, e.Bounds.Height - 5);
            using (var path = Theme.RoundRect(card, Theme.S(this, 10)))
            using (var fill = new SolidBrush(sel ? Theme.SelectedSoft : Theme.Canvas))
                g.FillPath(fill, path);

            string judul = !string.IsNullOrWhiteSpace(pn.JudulCatatan)
                ? pn.JudulCatatan
                : NoteLinkHelper.DisplayPlainText(pn.IsiCatatan).Split('\n').FirstOrDefault()?.Trim() ?? "Tanpa judul";
            string snippet = NoteLinkHelper.DisplayPlainText(pn.IsiCatatan).Replace("\r\n", " ").Replace('\n', ' ').Trim();

            int tx = card.X + Theme.S(this, 14);
            int tw = Math.Max(40, card.Right - tx - Theme.S(this, 14));
            const TextFormatFlags tf = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(g, $"{e.Index + 1}.  {judul}   ·   {NoteTypes.LabelTampil(pn.Jenis)}", Theme.BodyMedium,
                new Rectangle(tx, card.Y + Theme.S(this, 7), tw, Theme.S(this, 21)), Theme.Ink, tf);
            TextRenderer.DrawText(g, snippet, Theme.Small,
                new Rectangle(tx, card.Y + Theme.S(this, 28), tw, Theme.S(this, 18)), Theme.Muted, tf);
        }

        private void BuatProyekBaru()
        {
            string nama = txtNamaProyek.Text.Trim();
            if (string.IsNullOrEmpty(nama)) return;
            _selectedProjectId = DatabaseHelper.CreateProject(nama);
            txtNamaProyek.Clear();
            MuatUlang();
        }

        private void TambahCatatanKeProyek()
        {
            if (!_selectedProjectId.HasValue || cmbTambahCatatan.SelectedItem is not NoteComboItem nci) return;
            DatabaseHelper.AddNoteToProject(_selectedProjectId.Value, nci.Note.Id);
            MuatIsiProyekTerpilih();
        }

        private void GeserUrutan(int delta)
        {
            int idx = lstNotes.SelectedIndex;
            if (!_selectedProjectId.HasValue || idx < 0 || idx >= _items.Count) return;
            int next = idx + delta;
            if (next < 0 || next >= _items.Count) return;

            var ids = _items.Select(x => x.NoteId).ToList();
            (ids[idx], ids[next]) = (ids[next], ids[idx]);
            DatabaseHelper.ReorderProjectNotes(_selectedProjectId.Value, ids);
            MuatIsiProyekTerpilih();
            lstNotes.SelectedIndex = next;
        }

        private void LepasCatatanDariProyek()
        {
            if (!_selectedProjectId.HasValue || lstNotes.SelectedItem is not ProjectNote pn) return;
            DatabaseHelper.RemoveNoteFromProject(_selectedProjectId.Value, pn.NoteId);
            MuatIsiProyekTerpilih();
        }

        private void BukaCatatanTerpilih()
        {
            if (lstNotes.SelectedItem is ProjectNote pn)
                (FindForm() as Form1)?.BukaCatatan(pilihCatatanId: pn.NoteId);
        }

        private void ToggleArsipProyekAktif()
        {
            var proj = _projects.FirstOrDefault(p => p.Id == _selectedProjectId);
            if (proj == null) return;
            DatabaseHelper.UpdateProject(proj.Id, proj.NamaProyek, proj.Deskripsi, !proj.IsArchived);
            MuatUlang();
        }

        private void HapusProyekAktif()
        {
            var proj = _projects.FirstOrDefault(p => p.Id == _selectedProjectId);
            if (proj == null) return;

            var jawab = MessageBox.Show(FindForm(),
                $"Hapus wadah proyek \"{proj.NamaProyek}\"?\n\nSeluruh catatan di dalamnya tetap tersimpan utuh di daftar Catatan.",
                "Hapus Proyek", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (jawab == DialogResult.Yes)
            {
                DatabaseHelper.DeleteProject(proj.Id);
                _selectedProjectId = null;
                MuatUlang();
            }
        }

        private void EksporProyekKeMarkdown()
        {
            var proj = _projects.FirstOrDefault(p => p.Id == _selectedProjectId);
            if (proj == null) return;

            using var fbd = new FolderBrowserDialog
            {
                Description = $"Pilih folder tujuan ekspor Markdown untuk proyek \"{proj.NamaProyek}\""
            };
            if (fbd.ShowDialog(FindForm()) != DialogResult.OK) return;

            var allNotes = DatabaseHelper.GetNotes().ToDictionary(n => n.Id);
            var ordered = _items.Where(i => allNotes.ContainsKey(i.NoteId)).Select(i => allNotes[i.NoteId]).ToList();
            var files = DatabaseHelper.ExportNotesToMarkdown(fbd.SelectedPath, ordered, proj);
            MessageBox.Show(FindForm(),
                $"Berhasil mengekspor {files.Count} berkas Markdown (.md) ke:\n{fbd.SelectedPath}",
                "Ekspor Markdown Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
