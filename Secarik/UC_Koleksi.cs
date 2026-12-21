// ============================================================================
// FILE        : UC_Koleksi.cs
// PERAN       : Tab 1 Menu Utama — Manajemen Koleksi Buku (katalog lengkap,
//               pencarian real-time, filter kategori & status, CRUD, ubah status
//               cepat via ContextMenuStrip, dan membuka Pembaca PDF).
// DESAIN UI   : UC_Koleksi.Designer.cs
// DAFTAR ISI  :
//   1. Konstanta, Field & Konstruktor : Setup tabel, menu status, event filter & VisibleChanged
//   2. Pemuatan Filter & Tabel        : MuatUlang(), MuatBuku(), IdTerpilih(), BukuTerpilih()
//   3. Aksi Tambah & Ubah Buku        : btnTambahBuku_Click(), btnUbah_Click()
//   4. Aksi Baca PDF                  : btnBaca_Click(), dgvBuku_CellDoubleClick(), BacaTerpilih()
//   5. Aksi Ubah Status Cepat         : btnStatus_Click(), UbahStatusTerpilih()
//   6. Aksi Hapus Buku                : btnHapus_Click(), dgvBuku_KeyDown(), HapusTerpilih()
// TERKAIT     : DatabaseHelper.cs, FormBuku.cs, FormPembaca.cs, UC_MenuUtama.cs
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
    /// <summary>Modul pengelolaan koleksi e-book PDF beserta pencarian, filter, dan peluncur pembaca PDF.</summary>
    public partial class UC_Koleksi : UserControl
    {
        // ==================== 1. KONSTANTA, FIELD & KONSTRUKTOR ====================

        private const string SemuaKategori = "Semua Kategori";
        private const string SemuaStatus = "Semua Status";
        // Guard flag untuk mencegah event SelectedIndexChanged memicu query duplikat saat dropdown sedang diisi
        private bool _memuat;

        public UC_Koleksi()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            Theme.StyleGrid(dgvBuku);
            Theme.ApplyStatusFormatting(dgvBuku, colStatus);

            // Isi item menu pop-up (ContextMenuStrip) untuk ubah status bacaan cepat
            foreach (var st in Theme.StatusBaca)
            {
                string status = st;
                ctxStatus.Items.Add(status, null, (s, e) => UbahStatusTerpilih(status));
            }

            // Filter otomatis setiap kali teks pencarian atau pilihan dropdown berubah
            txtCari.Inner.TextChanged += (s, e) => MuatBuku();
            cmbKategori.Inner.SelectedIndexChanged += (s, e) => MuatBuku();
            cmbStatus.Inner.SelectedIndexChanged += (s, e) => MuatBuku();
            VisibleChanged += (s, e) => { if (Visible) MuatUlang(); };

            MuatUlang();
        }

        // ==================== 2. PEMUATAN FILTER & DATA TABEL ====================

        /// <summary>Memuat ulang daftar dropdown kategori/status (sambil menjaga pilihan lama) lalu menyegarkan tabel buku.</summary>
        public void MuatUlang()
        {
            if (Theme.IsDesignMode) return;
            _memuat = true;
            try
            {
                string kategoriLama = cmbKategori.Inner.Text;
                string statusLama = cmbStatus.Inner.Text;

                cmbKategori.Items.Clear();
                cmbKategori.Items.Add(SemuaKategori);
                foreach (var c in DatabaseHelper.GetCategories()) cmbKategori.Items.Add(c.NamaKategori);
                int ik = cmbKategori.Inner.FindStringExact(kategoriLama);
                cmbKategori.SelectedIndex = ik >= 0 ? ik : 0;

                cmbStatus.Items.Clear();
                cmbStatus.Items.Add(SemuaStatus);
                foreach (var st in Theme.StatusBaca) cmbStatus.Items.Add(st);
                int isx = cmbStatus.Inner.FindStringExact(statusLama);
                cmbStatus.SelectedIndex = isx >= 0 ? isx : 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat kategori:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _memuat = false;
            }
            MuatBuku();
        }

        /// <summary>Mengambil daftar buku sesuai filter aktif (cari, kategori, status) dan mempertahankan baris terseleksi.</summary>
        private void MuatBuku()
        {
            if (_memuat || Theme.IsDesignMode) return;
            try
            {
                int? idLama = IdTerpilih();
                string? kategori = cmbKategori.SelectedIndex > 0 ? cmbKategori.Inner.Text : null;
                string? status = cmbStatus.SelectedIndex > 0 ? cmbStatus.Inner.Text : null;

                var buku = DatabaseHelper.GetBooks(txtCari.Text, kategori, status);

                dgvBuku.Rows.Clear();
                foreach (var b in buku)
                {
                    int r = dgvBuku.Rows.Add(b.Id, b.Judul, b.Penulis,
                        string.IsNullOrWhiteSpace(b.Kategori) ? "-" : b.Kategori,
                        b.TahunTerbit?.ToString() ?? "-", b.StatusBaca, b.FilePath);
                    if (idLama.HasValue && b.Id == idLama.Value) dgvBuku.Rows[r].Selected = true;
                }
                if (dgvBuku.SelectedRows.Count == 0) dgvBuku.ClearSelection();

                lblJumlah.Text = $"{buku.Count} buku";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat daftar buku:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Mengambil nilai Id dari kolom tersembunyi colId pada baris tabel yang sedang dipilih.</summary>
        private int? IdTerpilih()
        {
            if (dgvBuku.SelectedRows.Count == 0) return null;
            var nilai = dgvBuku.SelectedRows[0].Cells[colId.Index].Value;
            return nilai == null ? null : Convert.ToInt32(nilai);
        }

        /// <summary>Mengambil objek Ebook lengkap dari database berdasarkan baris yang sedang dipilih.</summary>
        private Ebook? BukuTerpilih()
        {
            int? id = IdTerpilih();
            return id.HasValue ? DatabaseHelper.GetBook(id.Value) : null;
        }

        private void dgvBuku_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {

        }

        // ==================== 3. AKSI TAMBAH & UBAH BUKU ====================

        /// <summary>Membuka dialog modal FormBuku mode Tambah, lalu memperbarui tabel bila tersimpan.</summary>
        private void btnTambahBuku_Click(object? sender, EventArgs e)
        {
            using var form = new FormBuku();
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                MuatBuku();
                MessageBox.Show("Buku berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        /// <summary>Membuka dialog modal FormBuku mode Edit untuk baris buku yang sedang dipilih.</summary>
        private void btnUbah_Click(object? sender, EventArgs e)
        {
            var buku = BukuTerpilih();
            if (buku == null) { PilihDulu(); return; }

            using var form = new FormBuku(buku);
            if (form.ShowDialog(FindForm()) == DialogResult.OK) MuatBuku();
        }

        // ==================== 4. AKSI BACA PDF (PEMBACA NON-MODAL) ====================

        private void btnBaca_Click(object? sender, EventArgs e) => BacaTerpilih();

        /// <summary>Klik dua kali baris buku langsung membuka pembaca PDF.</summary>
        private void dgvBuku_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) BacaTerpilih();
        }

        /// <summary>
        /// Memastikan file PDF tersedia di disk, otomatis menaikkan status "Belum Dibaca" menjadi "Sedang Dibaca",
        /// lalu membuka jendela FormPembaca secara non-modal agar bisa dibaca berdampingan dengan catatan.
        /// </summary>
        private void BacaTerpilih()
        {
            var buku = BukuTerpilih();
            if (buku == null) { PilihDulu(); return; }

            if (!File.Exists(buku.FilePath))
            {
                MessageBox.Show($"File PDF tidak ditemukan:\n{buku.FilePath}\n\nFile mungkin sudah dipindahkan atau dihapus. Gunakan tombol Ubah untuk memilih ulang file-nya.",
                    "File Tidak Ditemukan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Transisi status otomatis satu arah: hanya naik dari "Belum Dibaca" ke "Sedang Dibaca"
            if (buku.StatusBaca == "Belum Dibaca")
            {
                DatabaseHelper.UpdateBookStatus(buku.Id, "Sedang Dibaca");
                MuatBuku();
            }

            var pembaca = new FormPembaca(buku);
            pembaca.Show(FindForm());
        }

        // ==================== 5. AKSI UBAH STATUS CEPAT ====================

        /// <summary>Menampilkan menu pop-up pilihan status bacaan tepat di bawah tombol Ubah Status.</summary>
        private void btnStatus_Click(object? sender, EventArgs e)
        {
            if (IdTerpilih() == null) { PilihDulu(); return; }
            ctxStatus.Show(btnStatus, new Point(0, btnStatus.Height));
        }

        /// <summary>Menyimpan status bacaan baru ke database dan memperbarui tabel koleksi.</summary>
        private void UbahStatusTerpilih(string status)
        {
            int? id = IdTerpilih();
            if (!id.HasValue) return;
            DatabaseHelper.UpdateBookStatus(id.Value, status);
            MuatBuku();
        }

        // ==================== 6. AKSI HAPUS BUKU ====================

        private void btnHapus_Click(object? sender, EventArgs e) => HapusTerpilih();

        /// <summary>Mendukung pintasan tombol Delete pada keyboard saat baris tabel dipilih.</summary>
        private void dgvBuku_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvBuku.SelectedRows.Count > 0)
                HapusTerpilih();
        }

        /// <summary>Meminta konfirmasi hapus buku (beserta cascade hapus catatan terkait) sebelum mengeksekusi DeleteBook.</summary>
        private void HapusTerpilih()
        {
            var id = IdTerpilih();
            if (!id.HasValue) { PilihDulu(); return; }

            DialogResult result = MessageBox.Show(
                "Apakah Anda yakin ingin menghapus buku ini dari daftar?\nCatatan yang terkait dengan buku ini juga akan ikut terhapus.",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                DatabaseHelper.DeleteBook(id.Value);
                MuatBuku();
            }
        }

        private static void PilihDulu() =>
            MessageBox.Show("Pilih salah satu buku di tabel terlebih dahulu.", "Informasi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
