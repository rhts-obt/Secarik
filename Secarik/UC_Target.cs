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
    public partial class UC_Target : UserControl
    {
        public UC_Target()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            Theme.StyleGrid(dgvSelesai);
            lblTargetBuku.Text = $"Target Jumlah Buku Tahun {DateTime.Now.Year} :";
            txtTargetBuku.Inner.KeyPress += (s, e) =>
            {
                // Hanya angka
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };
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

        /// <summary>Menghitung ulang progres target dari jumlah buku berstatus Selesai tahun ini.</summary>
        public void MuatUlang()
        {
            if (Theme.IsDesignMode) return;
            try
            {
                int tahun = DateTime.Now.Year;
                int target = DatabaseHelper.GetTarget(tahun);
                var selesai = DatabaseHelper.GetFinishedBooks(tahun);
                int jumlah = selesai.Count;

                if (!txtTargetBuku.Inner.Focused)
                    txtTargetBuku.Text = target > 0 ? target.ToString() : "";

                if (target > 0)
                {
                    int persen = Math.Min(100, (int)Math.Round(jumlah * 100.0 / target));
                    progressBarTarget.Value = persen;
                    progressBarTarget.FillColor = persen >= 100 ? Theme.Accent : Theme.Primary;
                    lblPersen.Text = $"{jumlah}/{target} Buku ({persen}%)";

                    int sisa = target - jumlah;
                    if (sisa <= 0)
                    {
                        lblSisa.Text = "Selamat! Target tahun ini sudah tercapai. 🎉";
                    }
                    else
                    {
                        int bulanSisa = 12 - DateTime.Now.Month + 1;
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
