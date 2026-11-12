namespace AppPerpustakaan
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region windows forms Designer generated code

        /// <summary>
        ///     Required method for Designer support - do not modify
        ///     the contents of this method with the code editor.
        /// </summary>

        private void InitializeComponent()
        {
            btnDashboard = new NavButton();
            btnMenuUtama = new NavButton();
            btnsettings = new NavButton();
            btnAbout = new NavButton();
            pnlSidebar = new Panel();
            pnlTargetWrap = new Panel();
            pnlTargetCard = new RoundedPanel();
            lblTargetPersen = new Label();
            progressTarget = new SlimProgress();
            lblTargetTitle = new Label();
            lblDbStatus = new Label();
            pnlBrand = new Panel();
            lblBrandSub = new Label();
            lblBrand = new Label();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            pnlTargetWrap.SuspendLayout();
            pnlTargetCard.SuspendLayout();
            pnlBrand.SuspendLayout();
            SuspendLayout();
            // 
            // btnDashboard
            // 
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.Location = new Point(0, 82);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(229, 46);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnMenuUtama
            // 
            btnMenuUtama.Dock = DockStyle.Top;
            btnMenuUtama.Location = new Point(0, 128);
            btnMenuUtama.Name = "btnMenuUtama";
            btnMenuUtama.Size = new Size(229, 46);
            btnMenuUtama.TabIndex = 1;
            btnMenuUtama.Text = "Menu Utama";
            btnMenuUtama.Click += btnMenuUtama_Click;
            // 
            // btnsettings
            // 
            btnsettings.Dock = DockStyle.Top;
            btnsettings.Location = new Point(0, 174);
            btnsettings.Name = "btnsettings";
            btnsettings.Size = new Size(229, 46);
            btnsettings.TabIndex = 2;
            btnsettings.Text = "Pengaturan";
            btnsettings.Click += btnSettings_Click;
            // 
            // btnAbout
            // 
            btnAbout.Dock = DockStyle.Top;
            btnAbout.Location = new Point(0, 220);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(229, 46);
            btnAbout.TabIndex = 3;
            btnAbout.Text = "Tentang";
            btnAbout.Click += btnAbout_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(242, 239, 233);
            pnlSidebar.Controls.Add(pnlTargetWrap);
            pnlSidebar.Controls.Add(lblDbStatus);
            pnlSidebar.Controls.Add(btnAbout);
            pnlSidebar.Controls.Add(btnsettings);
            pnlSidebar.Controls.Add(btnMenuUtama);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(pnlBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(0, 0, 1, 0);
            pnlSidebar.Size = new Size(230, 760);
            pnlSidebar.TabIndex = 3;
            pnlSidebar.Paint += pnlSidebar_Paint;
            // 
            // pnlTargetWrap
            // 
            pnlTargetWrap.Controls.Add(pnlTargetCard);
            pnlTargetWrap.Dock = DockStyle.Bottom;
            pnlTargetWrap.Location = new Point(0, 600);
            pnlTargetWrap.Name = "pnlTargetWrap";
            pnlTargetWrap.Padding = new Padding(12, 8, 12, 8);
            pnlTargetWrap.Size = new Size(229, 130);
            pnlTargetWrap.TabIndex = 5;
            // 
            // pnlTargetCard
            // 
            pnlTargetCard.BackColor = Color.White;
            pnlTargetCard.Controls.Add(lblTargetPersen);
            pnlTargetCard.Controls.Add(progressTarget);
            pnlTargetCard.Controls.Add(lblTargetTitle);
            pnlTargetCard.Dock = DockStyle.Fill;
            pnlTargetCard.Location = new Point(12, 8);
            pnlTargetCard.Name = "pnlTargetCard";
            pnlTargetCard.Padding = new Padding(14, 12, 14, 10);
            pnlTargetCard.Size = new Size(205, 114);
            pnlTargetCard.TabIndex = 0;
            // 
            // lblTargetPersen
            // 
            lblTargetPersen.Dock = DockStyle.Top;
            lblTargetPersen.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblTargetPersen.ForeColor = Color.FromArgb(30, 77, 59);
            lblTargetPersen.Location = new Point(14, 62);
            lblTargetPersen.Name = "lblTargetPersen";
            lblTargetPersen.Size = new Size(177, 26);
            lblTargetPersen.TabIndex = 2;
            lblTargetPersen.Text = "0/0 buku (0%)";
            lblTargetPersen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // progressTarget
            // 
            progressTarget.Dock = DockStyle.Top;
            progressTarget.Location = new Point(14, 38);
            progressTarget.Name = "progressTarget";
            progressTarget.Size = new Size(177, 24);
            progressTarget.TabIndex = 1;
            // 
            // lblTargetTitle
            // 
            lblTargetTitle.Dock = DockStyle.Top;
            lblTargetTitle.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblTargetTitle.ForeColor = Color.FromArgb(110, 103, 95);
            lblTargetTitle.Location = new Point(14, 12);
            lblTargetTitle.Name = "lblTargetTitle";
            lblTargetTitle.Size = new Size(177, 26);
            lblTargetTitle.TabIndex = 0;
            lblTargetTitle.Text = "TARGET MEMBACA";
            lblTargetTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDbStatus
            // 
            lblDbStatus.Dock = DockStyle.Bottom;
            lblDbStatus.Font = new Font("Segoe UI", 8.25F);
            lblDbStatus.ForeColor = Color.FromArgb(110, 103, 95);
            lblDbStatus.Location = new Point(0, 730);
            lblDbStatus.Name = "lblDbStatus";
            lblDbStatus.Padding = new Padding(16, 0, 0, 0);
            lblDbStatus.Size = new Size(229, 30);
            lblDbStatus.TabIndex = 4;
            lblDbStatus.Text = "SQLite terhubung";
            lblDbStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBrand
            // 
            pnlBrand.Controls.Add(lblBrandSub);
            pnlBrand.Controls.Add(lblBrand);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Padding = new Padding(20, 18, 12, 6);
            pnlBrand.Size = new Size(229, 82);
            pnlBrand.TabIndex = 6;
            // 
            // lblBrandSub
            // 
            lblBrandSub.Dock = DockStyle.Fill;
            lblBrandSub.Font = new Font("Segoe UI", 8.75F);
            lblBrandSub.ForeColor = Color.FromArgb(110, 103, 95);
            lblBrandSub.Location = new Point(20, 52);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(197, 24);
            lblBrandSub.TabIndex = 1;
            lblBrandSub.Text = "Kumpulan Ilmu";
            // 
            // lblBrand
            // 
            lblBrand.Dock = DockStyle.Top;
            lblBrand.Font = new Font("Georgia", 18F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(30, 77, 59);
            lblBrand.Location = new Point(20, 18);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(197, 34);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "Secarik";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(251, 249, 245);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(230, 0);
            pnlContent.Margin = new Padding(4, 5, 4, 5);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1050, 760);
            pnlContent.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(251, 249, 245);
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 9.75F);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1040, 680);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Secarik - Kumpulan Ilmu";
            pnlSidebar.ResumeLayout(false);
            pnlTargetWrap.ResumeLayout(false);
            pnlTargetCard.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private NavButton btnDashboard;
        private NavButton btnMenuUtama;
        private NavButton btnsettings;
        private NavButton btnAbout;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlBrand;
        private Label lblBrand;
        private Label lblBrandSub;
        private Panel pnlTargetWrap;
        private RoundedPanel pnlTargetCard;
        private Label lblTargetTitle;
        private SlimProgress progressTarget;
        private Label lblTargetPersen;
        private Label lblDbStatus;
    }
}
