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
    public partial class UC_Dashbord : UserControl
    {
        public UC_Dashbord()
        {
            InitializeComponent();
            if (Theme.IsDesignMode) return;

            Theme.StyleGrid(dgvRecent);
            Theme.ApplyStatusFormatting(dgvRecent, colStatus);
            dgvRecent.TabStop = false;

            VisibleChanged += (s, e) => { if (Visible) MuatUlang(); };
            MuatUlang();
        }

        /// <summary>Memuat ulang kartu ringkasan dan daftar buku terbaru dari database.</summary>
        public void MuatUlang()
        {
            if (Theme.IsDesignMode) return;
            try
            {
                var ringkasan = DatabaseHelper.GetRingkasan();
                int tahun = DateTime.Now.Year;
                int target = DatabaseHelper.GetTarget(tahun);
                int selesaiTahunIni = DatabaseHelper.CountFinishedInYear(tahun);

                cardTotal.ValueText = ringkasan.Total.ToString();
                cardTotal.Hint = $"{ringkasan.Belum} belum dibaca · {ringkasan.Referensi} referensi";
                cardSedang.ValueText = ringkasan.Sedang.ToString();
                cardSelesai.ValueText = ringkasan.Selesai.ToString();
                cardSelesai.Hint = target > 0
                    ? $"{selesaiTahunIni}/{target} dari target {tahun}"
                    : "Target belum diatur";
                cardCatatan.ValueText = ringkasan.Catatan.ToString();

                var buku = DatabaseHelper.GetBooks(limit: 8);
                dgvRecent.Rows.Clear();
                foreach (var b in buku)
                    dgvRecent.Rows.Add(b.Judul, b.Penulis,
                        string.IsNullOrWhiteSpace(b.Kategori) ? "-" : b.Kategori, b.StatusBaca);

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

        private void btnTambahBuku_Click(object? sender, EventArgs e)
        {
            using var form = new FormBuku();
            if (form.ShowDialog(FindForm()) == DialogResult.OK)
                MuatUlang();
        }
    }
}
