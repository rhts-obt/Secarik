using System;
using System.Runtime;
using System.Windows.Forms;

namespace AppPerpustakaan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Memastikan pnlSidebar terkunci di kiri dan pnlContent memenuhi sisa layar
            pnlSidebar.Dock = DockStyle.Left;
            pnlContent.Dock = DockStyle.Fill;

            // Kartu target & status database di sidebar ikut diperbarui saat data berubah
            AppEvents.DataChanged += RefreshSidebar;
            FormClosed += (s, e) => AppEvents.DataChanged -= RefreshSidebar;
            RefreshSidebar();

            // Tampilan awal langsung ke Dashboard
            ShowUserControl(new UC_Dashbord(), btnDashboard);
        }

        private void ShowUserControl(UserControl uc, NavButton? aktif = null)
        {
            // Bebaskan kontrol lama agar tidak menumpuk di memori
            foreach (Control lama in pnlContent.Controls.Cast<Control>().ToList())
            {
                pnlContent.Controls.Remove(lama);
                lama.Dispose();
            }

            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
            uc.BringToFront();

            foreach (var nav in new[] { btnDashboard, btnMenuUtama, btnsettings, btnAbout })
                nav.Active = nav == aktif;
        }

        private void RefreshSidebar()
        {
            if (Theme.IsDesignMode || IsDisposed) return;
            try
            {
                int tahun = DateTime.Now.Year;
                int target = DatabaseHelper.GetTarget(tahun);
                int selesai = DatabaseHelper.CountFinishedInYear(tahun);
                var ringkasan = DatabaseHelper.GetRingkasan();

                lblTargetTitle.Text = $"TARGET {tahun}";
                if (target > 0)
                {
                    int persen = Math.Min(100, (int)Math.Round(selesai * 100.0 / target));
                    progressTarget.Value = persen;
                    lblTargetPersen.Text = $"{selesai}/{target} buku ({persen}%)";
                }
                else
                {
                    progressTarget.Value = 0;
                    lblTargetPersen.Text = "Target belum diatur";
                }
                lblDbStatus.Text = $"SQLite terhubung · {ringkasan.Total} buku";
            }
            catch
            {
                lblDbStatus.Text = "Database tidak terhubung";
            }
        }

        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            ShowUserControl(new UC_Dashbord(), btnDashboard);
        }

        private void btnMenuUtama_Click(object? sender, EventArgs e)
        {
            ShowUserControl(new UC_MenuUtama(), btnMenuUtama);
        }

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            ShowUserControl(new UC_Setting(), btnsettings);
        }

        private void btnAbout_Click(object? sender, EventArgs e)
        {
            ShowUserControl(new UC_About(), btnAbout);
        }

        private void pnlSidebar_Paint(object? sender, PaintEventArgs e)
        {
            // Garis pemisah tipis di tepi kanan sidebar
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
        }
    }
}
