// ============================================================================
// FILE        : UC_Catatan.cs
// PERAN       : Tab 2 Menu Utama — Catatan Membaca (tata letak Split-View
//               Master–Detail: form tambah/edit di kiri, tabel catatan + panel
//               pratinjau baca di kanan, lengkap dengan filter kategori → buku).
// DESAIN UI   : UC_Catatan.Designer.cs
// DAFTAR ISI  :
//   1. Konstanta, State & Konstruktor : Guard flag _isiKategori & state _editId (dual-mode)
//   2. Pemuatan Data & Filter Berjenjang: MuatUlang(), IsiDaftarKategori(), IsiDaftarBuku()
//   3. Master–Detail Pratinjau        : IdTerpilih(), CatatanTerpilih(), TampilkanDetail()
//   4. Simpan Catatan (Create/Update) : btnSimpanCatatan_Click()
//   5. Mode Ubah Catatan              : MasukModeUbah(), KeluarModeUbah()
//   6. Hapus Catatan                  : btnHapusCatatan_Click(), dgvCatatan_KeyDown(), HapusTerpilih()
// TERKAIT     : DatabaseHelper.cs, Models.cs (Note, BookItem), UC_MenuUtama.cs
// ============================================================================

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppPerpustakaan
{
    /// <summary>Modul pencatatan kutipan dan refleksi membaca yang terikat langsung ke masing-masing buku.</summary>
    public partial class UC_Catatan : UserControl
    {
        // ==================== 1. KONSTANTA, STATE & KONSTRUKTOR ====================

        private const string SemuaKategori = "Semua Kategori";
        private const string TanpaKategori = "Tanpa Kategori";

        private List<Note> _catatan = new();
        private List<BookItem> _semuaBuku = new();
        // Jika null = mode Tambah catatan baru; jika terisi Id = mode Ubah catatan aktif
        private int? _editId;
        // Guard flag agar perubahan isi cmbKategori secara terprogram tidak memicu filter berulang
        private bool _isiKategori;

        public UC_Catatan()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            Theme.StyleGrid(dgvCatatan);
            colIsi.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            // Memilih kategori akan menyaring daftar buku pada dropdown cmbBuku
            cmbKategori.Inner.SelectedIndexChanged += (s, e) =>
            {
                if (!_isiKategori) IsiDaftarBuku((cmbBuku.SelectedItem as BookItem)?.Id);
            };

            VisibleChanged += (s, e) => { if (Visible) MuatUlang(); };
            MuatUlang();
        }

        // ==================== 2. PEMUATAN DATA & FILTER BERJENJANG ====================

        /// <summary>Memuat ulang daftar kategori, daftar buku (dropdown), dan tabel catatan dari SQLite.</summary>
        public void MuatUlang()
        {
            if (Theme.IsDesignMode) return;
            try
            {
                // Pertahankan pilihan buku & kategori sebelumnya saat data disegarkan
                int? idLama = (cmbBuku.SelectedItem as BookItem)?.Id;
                _semuaBuku = DatabaseHelper.GetBookItems();
                IsiDaftarKategori(cmbKategori.Inner.Text);
                IsiDaftarBuku(idLama);

                // Muat ulang daftar catatan (ubah baris baru menjadi spasi agar ringkas 1 baris di tabel)
                int? catatanLama = IdTerpilih();
                _catatan = DatabaseHelper.GetNotes();
                dgvCatatan.Rows.Clear();
                foreach (var n in _catatan)
                {
                    int r = dgvCatatan.Rows.Add(n.Id, n.JudulBuku,
                        string.IsNullOrWhiteSpace(n.Kategori) ? "-" : n.Kategori,
                        n.JudulCatatan,
                        (n.IsiCatatan ?? "").Replace("\r\n", " ").Replace('\n', ' '),
                        Theme.FormatTanggal(n.TanggalDibuat));
                    if (catatanLama.HasValue && n.Id == catatanLama.Value) dgvCatatan.Rows[r].Selected = true;
                }
                if (dgvCatatan.SelectedRows.Count == 0) dgvCatatan.ClearSelection();
                TampilkanDetail();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat catatan:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Mengisi dropdown kategori dari tabel Categories + kategori aktual di buku + opsi "Tanpa Kategori" bila ada,
        /// lalu memilih kembali kategori yang diminta.
        /// </summary>
        private void IsiDaftarKategori(string pilih)
        {
            _isiKategori = true;
            try
            {
                cmbKategori.Items.Clear();
                cmbKategori.Items.Add(SemuaKategori);
                foreach (var c in DatabaseHelper.GetCategories()) cmbKategori.Items.Add(c.NamaKategori);
                foreach (var kat in _semuaBuku.Select(b => b.Kategori).Where(k => !string.IsNullOrWhiteSpace(k)).Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    if (cmbKategori.Inner.FindStringExact(kat) < 0) cmbKategori.Items.Add(kat);
                }
                if (_semuaBuku.Any(b => string.IsNullOrWhiteSpace(b.Kategori))) cmbKategori.Items.Add(TanpaKategori);

                int idx = string.IsNullOrEmpty(pilih) ? -1 : cmbKategori.Inner.FindStringExact(pilih);
                cmbKategori.SelectedIndex = idx >= 0 ? idx : 0;
            }
            finally
            {
                _isiKategori = false;
            }
        }

        /// <summary>Menyaring daftar buku in-memory (LINQ) pada cmbBuku sesuai kategori yang sedang dipilih.</summary>
        private void IsiDaftarBuku(int? pilihId)
        {
            string kategori = cmbKategori.Inner.Text;
            IEnumerable<BookItem> buku = _semuaBuku;
            if (kategori == TanpaKategori)
                buku = buku.Where(b => string.IsNullOrWhiteSpace(b.Kategori));
            else if (cmbKategori.SelectedIndex > 0)
                buku = buku.Where(b => string.Equals(b.Kategori, kategori, StringComparison.OrdinalIgnoreCase));

            cmbBuku.Items.Clear();
            foreach (var b in buku) cmbBuku.Items.Add(b);
            if (pilihId.HasValue)
                cmbBuku.SelectedItem = cmbBuku.Items.Cast<BookItem>().FirstOrDefault(b => b.Id == pilihId.Value);
            if (cmbBuku.SelectedIndex < 0 && cmbBuku.Items.Count > 0) cmbBuku.SelectedIndex = 0;
        }

        // ==================== 3. MASTER–DETAIL (PRATINJAU CATATAN) ====================

        private int? IdTerpilih()
        {
            if (dgvCatatan.SelectedRows.Count == 0) return null;
            var nilai = dgvCatatan.SelectedRows[0].Cells[colId.Index].Value;
            return nilai == null ? null : Convert.ToInt32(nilai);
        }

        private Note? CatatanTerpilih()
        {
            int? id = IdTerpilih();
            return id.HasValue ? _catatan.FirstOrDefault(n => n.Id == id.Value) : null;
        }

        /// <summary>Menampilkan judul, kategori, dan isi lengkap catatan terpilih di panel pratinjau bawah.</summary>
        private void TampilkanDetail()
        {
            var n = CatatanTerpilih();
            if (n == null)
            {
                lblDetailJudul.Text = "Pilih catatan untuk melihat isinya";
                txtDetail.Text = "";
                return;
            }
            lblDetailJudul.Text = (string.IsNullOrWhiteSpace(n.JudulCatatan) ? "(Tanpa judul)" : n.JudulCatatan)
                + (string.IsNullOrWhiteSpace(n.Kategori) ? "" : "  ·  " + n.Kategori);
            txtDetail.Text = n.IsiCatatan ?? "";
        }

        private void dgvCatatan_SelectionChanged(object? sender, EventArgs e) => TampilkanDetail();

        // ==================== 4. SIMPAN CATATAN (CREATE / UPDATE) ====================

        /// <summary>Memvalidasi pilihan buku, judul, serta isi catatan lalu memanggil AddNote atau UpdateNote.</summary>
        private void btnSimpanCatatan_Click(object? sender, EventArgs e)
        {
            string judul = txtJudulCatatan.Text.Trim();
            string isi = txtIsiCatatan.Text.Trim();

            if (cmbBuku.SelectedItem is not BookItem buku)
            {
                string pesan = _semuaBuku.Count == 0
                    ? "Belum ada buku. Tambahkan buku terlebih dahulu di tab Koleksi Buku."
                    : "Pilih buku terlebih dahulu. Jika daftar buku kosong, coba pilih kategori lain.";
                MessageBox.Show(pesan, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(judul) || string.IsNullOrEmpty(isi))
            {
                MessageBox.Show("Judul dan isi catatan tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_editId.HasValue)
                    DatabaseHelper.UpdateNote(new Note { Id = _editId.Value, EbookId = buku.Id, JudulCatatan = judul, IsiCatatan = isi });
                else
                    DatabaseHelper.AddNote(new Note { EbookId = buku.Id, JudulCatatan = judul, IsiCatatan = isi });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan catatan:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            KeluarModeUbah();
            txtJudulCatatan.FocusInput();
            MuatUlang();
        }

        // ==================== 5. MODE UBAH CATATAN ====================

        private void btnUbahCatatan_Click(object? sender, EventArgs e) => MasukModeUbah();

        /// <summary>Klik dua kali baris catatan langsung memasukkannya ke form untuk diedit.</summary>
        private void dgvCatatan_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) MasukModeUbah();
        }

        /// <summary>Mengisi formulir kiri dengan data catatan terpilih dan mengubah tombol menjadi "Perbarui Catatan".</summary>
        private void MasukModeUbah()
        {
            var n = CatatanTerpilih();
            if (n == null)
            {
                MessageBox.Show("Pilih salah satu catatan di tabel terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _editId = n.Id;

            // Pilih kategori sesuai buku catatan ini terlebih dahulu agar bukunya muncul di dropdown cmbBuku
            IsiDaftarKategori(string.IsNullOrWhiteSpace(n.Kategori) ? TanpaKategori : n.Kategori);
            IsiDaftarBuku(n.EbookId);

            txtJudulCatatan.Text = n.JudulCatatan;
            txtIsiCatatan.Text = n.IsiCatatan ?? "";
            btnSimpanCatatan.Text = "Perbarui Catatan";
            pnlBatal.Visible = true;
            txtJudulCatatan.FocusInput();
        }

        private void btnBatalEdit_Click(object? sender, EventArgs e) => KeluarModeUbah();

        /// <summary>Mereset formulir kembali ke mode Tambah catatan baru.</summary>
        private void KeluarModeUbah()
        {
            _editId = null;
            txtJudulCatatan.Clear();
            txtIsiCatatan.Clear();
            btnSimpanCatatan.Text = "Simpan Catatan";
            pnlBatal.Visible = false;
        }

        // ==================== 6. HAPUS CATATAN ====================

        private void btnHapusCatatan_Click(object? sender, EventArgs e) => HapusTerpilih();

        /// <summary>Mendukung pintasan tombol Delete atau Backspace pada keyboard saat baris catatan dipilih.</summary>
        private void dgvCatatan_KeyDown(object? sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back) && dgvCatatan.SelectedRows.Count > 0)
                HapusTerpilih();
        }

        /// <summary>Menghapus catatan terpilih setelah konfirmasi dan mereset mode edit bila catatan yang sedang diedit dihapus.</summary>
        private void HapusTerpilih()
        {
            int? id = IdTerpilih();
            if (!id.HasValue)
            {
                MessageBox.Show("Pilih salah satu catatan di tabel terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus catatan ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                DatabaseHelper.DeleteNote(id.Value);
                // Mencegah dangling edit state jika catatan yang sedang disunting baru saja dihapus
                if (_editId == id) KeluarModeUbah();
                MuatUlang();
            }
        }
    }
}
