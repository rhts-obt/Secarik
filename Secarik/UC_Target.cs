// ============================================================================
// FILE        : UC_Target.cs
// PERAN       : Tab 3 Menu Utama — Pelacakan Target Membaca Tahunan.
//               Menghitung persentase capaian, saran laju baca bulanan (reading
//               pace), serta menampilkan daftar buku yang selesai tahun ini.
// DESAIN UI   : UC_Target.Designer.cs
// DAFTAR ISI  :
//   1. Konstruktor & Load      : Filter input angka saja (KeyPress), shortcut Enter (KeyDown)
//   2. MuatUlang()             : Hitung progres target, reading pace, & isi tabel buku selesai
//   3. btnSimpanTarget_Click() : Validasi target (1–1000) dan simpan ke tabel Settings
// TERKAIT     : DatabaseHelper.cs, Theme.cs, UC_MenuUtama.cs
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
    /// <summary>Modul pengaturan dan pemantauan progres target membaca tahunan.</summary>
    public partial class UC_Target : UserControl
    {
        // ==================== 1. KONSTRUKTOR & VALIDASI KEYBOARD ====================

        public UC_Target()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            Theme.StyleGrid(dgvSelesai);
            lblTargetBuku.Text = $"Target Jumlah Buku Tahun {DateTime.Now.Year} :";

            // Batasi input kotak target hanya menerima angka dan tombol kontrol (Backspace, dll.)
            txtTargetBuku.Inner.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };
            // Menekan Enter langsung menyimpan target (SuppressKeyPress meredam bunyi beep Windows)
            txtTargetBuku.Inner.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSimpanTarget_Click(s, EventArgs.Empty); }
            };

            VisibleChanged += (s, e) => { if (Visible) MuatUlang(); };
        }

        private void UC_Target_Load(object? sender, EventArgs e)
        {
            MuatUlang();
        }

        // ==================== 2. KALKULASI PROGRES & LAJU BACA ====================

        /// <summary>
        /// Menghitung ulang persentase capaian target dan saran jumlah buku per bulan
        /// berdasarkan daftar buku berstatus "Selesai" di tahun berjalan.
        /// </summary>
        public void MuatUlang()
        {
            if (Theme.IsDesignMode) return;
            try
            {
                int tahun = DateTime.Now.Year;
                int target = DatabaseHelper.GetTarget(tahun);
                var selesai = DatabaseHelper.GetFinishedBooks(tahun);
                int jumlah = selesai.Count;

                // Jangan menimpa angka di kotak teks jika pengguna sedang aktif mengetik di dalamnya
                if (!txtTargetBuku.Inner.Focused)
                    txtTargetBuku.Text = target > 0 ? target.ToString() : "";

                if (target > 0)
                {
                    int persen = Math.Min(100, (int)Math.Round(jumlah * 100.0 / target));
                    progressBarTarget.Value = persen;
                    // Warna progress berubah ke aksen Terracotta saat target tercapai (100%)
                    progressBarTarget.FillColor = persen >= 100 ? Theme.Accent : Theme.Primary;
                    lblPersen.Text = $"{jumlah}/{target} Buku ({persen}%)";

                    int sisa = target - jumlah;
                    if (sisa <= 0)
                    {
                        lblSisa.Text = "Selamat! Target tahun ini sudah tercapai. 🎉";
                    }
                    else
                    {
                        // +1 mengikutsertakan bulan berjalan (minimal 1 di bulan Desember agar bebas division by zero)
                        int bulanSisa = 12 - DateTime.Now.Month + 1;
                        // Dibulatkan ke atas 1 desimal agar laju baca tidak meremehkan kebutuhan target
                        double perBulan = Math.Ceiling(sisa / (double)bulanSisa * 10) / 10;
                        lblSisa.Text = $"Sisa {sisa} buku lagi. Dengan {bulanSisa} bulan tersisa, kamu perlu menyelesaikan ± {perBulan:0.#} buku per bulan.";
                    }
                }
                else
                {
                    progressBarTarget.Value = 0;
                    progressBarTarget.FillColor = Theme.Primary;
                    lblPersen.Text = $"{jumlah}/0 Buku (0%)";
                    lblSisa.Text = "Atur target tahunanmu untuk mulai melacak progres.";
                }

                // Tampilkan daftar buku yang sudah selesai dibaca tahun ini
                dgvSelesai.Rows.Clear();
                foreach (var b in selesai)
                    dgvSelesai.Rows.Add(b.Judul, b.Penulis, Theme.FormatTanggal(b.TanggalSelesai ?? b.TanggalDitambahkan));
                dgvSelesai.ClearSelection();
                lblKosong.Visible = selesai.Count == 0;
                dgvSelesai.Visible = selesai.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat target:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== 3. SIMPAN TARGET TAHUNAN ====================

        /// <summary>Memvalidasi rentang target (1–1000), menyimpannya ke tabel Settings, dan menyegarkan tampilan.</summary>
        private void btnSimpanTarget_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtTargetBuku.Text.Trim(), out int target) || target <= 0 || target > 1000)
            {
                MessageBox.Show("Masukkan target berupa angka bulat antara 1 dan 1000.", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTargetBuku.FocusInput();
                return;
            }

            try
            {
                DatabaseHelper.SetTarget(DateTime.Now.Year, target);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan target:\n" + ex.Message, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MuatUlang();
            MessageBox.Show("Target membaca berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
