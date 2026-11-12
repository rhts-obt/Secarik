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
    public partial class UC_Koleksi : UserControl
    {
        private const string SemuaKategori = "Semua Kategori";
        private const string SemuaStatus = "Semua Status";
        private bool _memuat;

        public UC_Koleksi()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            Theme.StyleGrid(dgvBuku);
            Theme.ApplyStatusFormatting(dgvBuku, colStatus);

            // Menu pilihan status bacaan
            foreach (var st in Theme.StatusBaca)
            {
                string status = st;
                ctxStatus.Items.Add(status, null, (s, e) => UbahStatusTerpilih(status));
            }

            txtCari.Inner.TextChanged += (s, e) => MuatBuku();
            cmbKategori.Inner.SelectedIndexChanged += (s, e) => MuatBuku();
            cmbStatus.Inner.SelectedIndexChanged += (s, e) => MuatBuku();
            VisibleChanged += (s, e) => { if (Visible) MuatUlang(); };

            MuatUlang();
        }

        /// <summary>Memuat ulang daftar filter dan isi tabel dari database.</summary>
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

        private int? IdTerpilih()
        {
            if (dgvBuku.SelectedRows.Count == 0) return null;
            var nilai = dgvBuku.SelectedRows[0].Cells[colId.Index].Value;
            return nilai == null ? null : Convert.ToInt32(nilai);
        }

        private Ebook? BukuTerpilih()
        {
            int? id = IdTerpilih();
            return id.HasValue ? DatabaseHelper.GetBook(id.Value) : null;
        }

        private void dgvBuku_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnTambahBuku_Click(object? sender, EventArgs e)
        {
            using var form = new FormBuku();
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                MuatBuku();
                MessageBox.Show("Buku berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnUbah_Click(object? sender, EventArgs e)
        {
            var buku = BukuTerpilih();
            if (buku == null) { PilihDulu(); return; }

            using var form = new FormBuku(buku);
            if (form.ShowDialog(FindForm()) == DialogResult.OK) MuatBuku();
        }

        private void btnBaca_Click(object? sender, EventArgs e) => BacaTerpilih();

        private void dgvBuku_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) BacaTerpilih();
        }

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

            // Status otomatis menjadi "Sedang Dibaca" saat buku mulai dibuka
            if (buku.StatusBaca == "Belum Dibaca")
            {
                DatabaseHelper.UpdateBookStatus(buku.Id, "Sedang Dibaca");
                MuatBuku();
            }

            var pembaca = new FormPembaca(buku);
            pembaca.Show(FindForm());
        }

        private void btnStatus_Click(object? sender, EventArgs e)
        {
            if (IdTerpilih() == null) { PilihDulu(); return; }
            ctxStatus.Show(btnStatus, new Point(0, btnStatus.Height));
        }

        private void UbahStatusTerpilih(string status)
        {
            int? id = IdTerpilih();
            if (!id.HasValue) return;
            DatabaseHelper.UpdateBookStatus(id.Value, status);
            MuatBuku();
        }

        private void btnHapus_Click(object? sender, EventArgs e) => HapusTerpilih();

        private void dgvBuku_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvBuku.SelectedRows.Count > 0)
                HapusTerpilih();
        }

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
