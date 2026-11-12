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
    public partial class UC_Setting : UserControl
    {
        public UC_Setting()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            txtDbPath.Inner.BackColor = Theme.Canvas;
            txtDbPath.Text = DatabaseHelper.DbPath;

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
