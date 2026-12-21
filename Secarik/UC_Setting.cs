// ============================================================================
// FILE        : UC_Setting.cs
// PERAN       : Halaman Pengaturan — kelola daftar kategori buku (tambah/hapus)
//               serta informasi path & tombol buka folder database SQLite lokal.
// DESAIN UI   : UC_Setting.Designer.cs
// DAFTAR ISI  :
//   1. Konstruktor         : Tampilkan DbPath, shortcut Enter (tambah) & Delete (hapus)
//   2. MuatUlang()         : Muat daftar objek Category beserta jumlah bukunya ke ListBox
//   3. Kelola Kategori     : btnTambahTag_Click(), btnHapusTag_Click()
//   4. Integrasi Explorer  : btnBukaFolderDb_Click() (buka %LocalAppData%\Secarik)
// TERKAIT     : DatabaseHelper.cs, Models.cs (Category), dipanggil dari Form1.cs
// ============================================================================

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppPerpustakaan
{
    /// <summary>Halaman pengaturan master kategori buku dan lokasi berkas basis data SQLite.</summary>
    public partial class UC_Setting : UserControl
    {
        // ==================== 1. KONSTRUKTOR & SHORTCUT KEYBOARD ====================

        public UC_Setting()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            txtDbPath.Inner.BackColor = Theme.Canvas;
            txtDbPath.Text = DatabaseHelper.DbPath;

            // Pintasan Enter untuk menambah kategori dan Delete untuk menghapus kategori terpilih
            textnamaTag.Inner.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnTambahTag_Click(s, EventArgs.Empty);
                }
            };
            lstDaftarTag.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Delete)
                    btnHapusTag_Click(s, EventArgs.Empty);
            };

            VisibleChanged += (s, e) => { if (Visible) MuatUlang(); };
            MuatUlang();
        }

        // ==================== 2. PEMUATAN DAFTAR KATEGORI ====================

        /// <summary>Memuat ulang daftar objek Category ke ListBox (memakai Category.ToString() untuk tampilan).</summary>
        public void MuatUlang()
        {
            if (Theme.IsDesignMode) return;
            try
            {
                var daftar = DatabaseHelper.GetCategories();
                lstDaftarTag.Items.Clear();
                foreach (var c in daftar)
                    lstDaftarTag.Items.Add(c);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat kategori:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== 3. KELOLA KATEGORI (TAMBAH & HAPUS) ====================

        /// <summary>Menambahkan kategori baru ke tabel Categories (menolak nama kosong atau duplikat case-insensitive).</summary>
        private void btnTambahTag_Click(object? sender, EventArgs e)
        {
            string nama = textnamaTag.Text.Trim();
            if (string.IsNullOrEmpty(nama))
            {
                MessageBox.Show("Nama kategori tidak boleh kosong!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textnamaTag.FocusInput();
                return;
            }

            try
            {
                if (!DatabaseHelper.AddCategory(nama))
                {
                    MessageBox.Show($"Kategori \"{nama}\" sudah ada di dalam daftar.", "Informasi",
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

        /// <summary>
        /// Menghapus kategori terpilih setelah konfirmasi (menampilkan jumlah buku terdampak);
        /// buku tidak ikut terhapus, hanya kolom kategorinya direset menjadi kosong.
        /// </summary>
        private void btnHapusTag_Click(object? sender, EventArgs e)
        {
            if (lstDaftarTag.SelectedItem is not Category kat)
            {
                MessageBox.Show("Pilih kategori yang ingin dihapus terlebih dahulu.", "Informasi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                $"Apakah Anda yakin ingin menghapus kategori \"{kat.NamaKategori}\"?\n({kat.Jumlah} buku pada kategori ini akan menjadi tanpa kategori)",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (konfirmasi == DialogResult.Yes)
            {
                DatabaseHelper.DeleteCategory(kat.Id);
                MuatUlang();
            }
        }

        // ==================== 4. INTEGRASI FILE EXPLORER WINDOWS ====================

        /// <summary>Membuka folder penyimpanan perpustakaan.db di Windows File Explorer (UseShellExecute = true wajib di .NET 8).</summary>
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

        private void lblHeader_Click(object sender, EventArgs e)
        {

        }
    }
}
