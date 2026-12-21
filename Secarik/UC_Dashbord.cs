// ============================================================================
// FILE        : UC_Dashbord.cs
// PERAN       : Halaman Beranda (Dashboard) — menampilkan 4 kartu metrik ringkasan
//               perpustakaan, tabel 8 buku terbaru, dan tombol pintas Tambah Buku.
// DESAIN UI   : UC_Dashbord.Designer.cs
// DAFTAR ISI  :
//   1. Konstruktor        : Styling tabel dgvRecent & auto-refresh saat VisibleChanged
//   2. MuatUlang()        : Ambil ringkasan + progres target + 8 buku terbaru dari DB
//   3. btnTambahBuku_Click: Membuka dialog modal FormBuku untuk menambah buku baru
// TERKAIT     : DatabaseHelper.cs, Theme.cs, FormBuku.cs, dipanggil dari Form1.cs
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
    /// <summary>Halaman Beranda yang menampilkan ringkasan statistik koleksi dan daftar buku terbaru.</summary>
    public partial class UC_Dashbord : UserControl
    {
        // ==================== 1. KONSTRUKTOR & INISIALISASI ====================

        public UC_Dashbord()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            Theme.StyleGrid(dgvRecent);
            Theme.ApplyStatusFormatting(dgvRecent, colStatus);
            dgvRecent.TabStop = false;

            // Muat ulang otomatis setiap kali halaman kembali tampil
            VisibleChanged += (s, e) => { if (Visible) MuatUlang(); };
            MuatUlang();
        }

        // ==================== 2. PEMUATAN DATA RINGKASAN & BUKU TERBARU ====================

        /// <summary>Memuat ulang 4 kartu ringkasan angka dan daftar maksimal 8 buku terbaru dari database.</summary>
        public void MuatUlang()
        {
            if (Theme.IsDesignMode) return;
            try
            {
                var ringkasan = DatabaseHelper.GetRingkasan();
                int tahun = DateTime.Now.Year;
                int target = DatabaseHelper.GetTarget(tahun);
                int selesaiTahunIni = DatabaseHelper.CountFinishedInYear(tahun);

                // Perbarui 4 kartu metrik (Total, Sedang Dibaca, Selesai + progres target, Catatan)
                cardTotal.ValueText = ringkasan.Total.ToString();
                cardTotal.Hint = $"{ringkasan.Belum} belum dibaca · {ringkasan.Referensi} referensi";
                cardSedang.ValueText = ringkasan.Sedang.ToString();
                cardSelesai.ValueText = ringkasan.Selesai.ToString();
                cardSelesai.Hint = target > 0
                    ? $"{selesaiTahunIni}/{target} dari target {tahun}"
                    : "Target belum diatur";
                cardCatatan.ValueText = ringkasan.Catatan.ToString();

                // Isi tabel 8 buku terbaru dalam mode unbound
                var buku = DatabaseHelper.GetBooks(limit: 8);
                dgvRecent.Rows.Clear();
                foreach (var b in buku)
                    dgvRecent.Rows.Add(b.Judul, b.Penulis,
                        string.IsNullOrWhiteSpace(b.Kategori) ? "-" : b.Kategori, b.StatusBaca);

                // Tampilkan pesan empty-state jika perpustakaan masih kosong
                bool kosong = buku.Count == 0;
                lblKosong.Visible = kosong;
                dgvRecent.Visible = !kosong;
                dgvRecent.ClearSelection();
            }
            catch (Exception ex)
            {
                lblKosong.Text = "Data tidak dapat dimuat:\n" + ex.Message;
                lblKosong.Visible = true;
                dgvRecent.Visible = false;
            }
        }

        // ==================== 3. EVENT HANDLER AKSI ====================

        /// <summary>Membuka dialog modal FormBuku; bila tersimpan, segarkan tampilan Dashboard.</summary>
        private void btnTambahBuku_Click(object? sender, EventArgs e)
        {
            using var form = new FormBuku();
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                MuatUlang();
        }
    }
}
