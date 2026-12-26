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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tipHeader = new ToolTip(components);
            pnlHeader = new Panel();
            pnlBrand = new Panel();
            flowNav = new FlowLayoutPanel();
            btnDashboard = new NavButton();
            btnCatatan = new NavButton();
            btnKoleksi = new NavButton();
            btnTarget = new NavButton();
            btnStatistik = new NavButton();
            pnlHeaderRight = new Panel();
            btnCariHeader = new NavButton();
            btnMenuDrawer = new NavButton();
            btnsettings = new NavButton();
            pnlFooter = new Panel();
            lblDbStatus = new Label();
            flowFooterRight = new FlowLayoutPanel();
            btnAboutLink = new Label();
            lblVersion = new Label();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            flowNav.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            pnlFooter.SuspendLayout();
            flowFooterRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(255, 254, 250);
            pnlHeader.Controls.Add(flowNav);
            pnlHeader.Controls.Add(pnlHeaderRight);
            pnlHeader.Controls.Add(pnlBrand);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(32, 0, 32, 1);
            pnlHeader.Size = new Size(1280, 72);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            pnlHeader.Resize += pnlHeader_Resize;
            // 
            // pnlBrand
            // 
            pnlBrand.BackColor = Color.FromArgb(255, 254, 250);
            pnlBrand.Cursor = Cursors.Hand;
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Location = new Point(32, 0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(170, 71);
            pnlBrand.TabIndex = 0;
            pnlBrand.Click += pnlBrand_Click;
            pnlBrand.Paint += pnlBrand_Paint;
            // 
            // flowNav — urutan wajib UI-01: Beranda -> Catatan -> Koleksi -> Target -> Statistik
            // 
            flowNav.AutoSize = true;
            flowNav.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowNav.BackColor = Color.FromArgb(255, 254, 250);
            flowNav.Controls.Add(btnDashboard);
            flowNav.Controls.Add(btnCatatan);
            flowNav.Controls.Add(btnKoleksi);
            flowNav.Controls.Add(btnTarget);
            flowNav.Controls.Add(btnStatistik);
            flowNav.Location = new Point(320, 15);
            flowNav.Margin = new Padding(0);
            flowNav.Name = "flowNav";
            flowNav.Size = new Size(600, 42);
            flowNav.TabIndex = 1;
            flowNav.WrapContents = false;
            // 
            // btnDashboard
            // 
            btnDashboard.AccessibleName = "Beranda";
            btnDashboard.Active = true;
            btnDashboard.Icon = IconKind.Home;
            btnDashboard.Location = new Point(0, 0);
            btnDashboard.Margin = new Padding(0, 0, 6, 0);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(116, 42);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Beranda";
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnCatatan
            // 
            btnCatatan.AccessibleName = "Catatan";
            btnCatatan.Icon = IconKind.NoteEdit;
            btnCatatan.Location = new Point(122, 0);
            btnCatatan.Margin = new Padding(0, 0, 6, 0);
            btnCatatan.Name = "btnCatatan";
            btnCatatan.Size = new Size(114, 42);
            btnCatatan.TabIndex = 1;
            btnCatatan.Text = "Catatan";
            btnCatatan.Click += btnCatatan_Click;
            // 
            // btnKoleksi
            // 
            btnKoleksi.AccessibleName = "Koleksi";
            btnKoleksi.Icon = IconKind.Bookshelf;
            btnKoleksi.Location = new Point(242, 0);
            btnKoleksi.Margin = new Padding(0, 0, 6, 0);
            btnKoleksi.Name = "btnKoleksi";
            btnKoleksi.Size = new Size(110, 42);
            btnKoleksi.TabIndex = 2;
            btnKoleksi.Text = "Koleksi";
            btnKoleksi.Click += btnKoleksi_Click;
            // 
            // btnTarget
            // 
            btnTarget.AccessibleName = "Target";
            btnTarget.Icon = IconKind.Target;
            btnTarget.Location = new Point(358, 0);
            btnTarget.Margin = new Padding(0, 0, 6, 0);
            btnTarget.Name = "btnTarget";
            btnTarget.Size = new Size(106, 42);
            btnTarget.TabIndex = 3;
            btnTarget.Text = "Target";
            btnTarget.Click += btnTarget_Click;
            // 
            // btnStatistik
            // 
            btnStatistik.AccessibleName = "Statistik";
            btnStatistik.Icon = IconKind.BarChart;
            btnStatistik.Location = new Point(470, 0);
            btnStatistik.Margin = new Padding(0);
            btnStatistik.Name = "btnStatistik";
            btnStatistik.Size = new Size(120, 42);
            btnStatistik.TabIndex = 4;
            btnStatistik.Text = "Statistik";
            btnStatistik.Click += btnStatistik_Click;
            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.BackColor = Color.FromArgb(255, 254, 250);
            pnlHeaderRight.Controls.Add(btnsettings);
            pnlHeaderRight.Controls.Add(btnMenuDrawer);
            pnlHeaderRight.Controls.Add(btnCariHeader);
            pnlHeaderRight.Dock = DockStyle.Right;
            pnlHeaderRight.Location = new Point(1108, 0);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Size = new Size(140, 71);
            pnlHeaderRight.TabIndex = 2;
            pnlHeaderRight.Resize += pnlHeaderRight_Resize;
            // 
            // btnCariHeader
            // 
            btnCariHeader.AccessibleName = "Cari";
            btnCariHeader.Icon = IconKind.Search;
            btnCariHeader.Location = new Point(0, 16);
            btnCariHeader.Name = "btnCariHeader";
            btnCariHeader.Outlined = true;
            btnCariHeader.Size = new Size(38, 38);
            btnCariHeader.TabIndex = 0;
            btnCariHeader.Text = "";
            btnCariHeader.Click += btnCariHeader_Click;
            // 
            // btnMenuDrawer
            // 
            btnMenuDrawer.AccessibleName = "Menu dan pintasan";
            btnMenuDrawer.Icon = IconKind.Menu;
            btnMenuDrawer.Location = new Point(46, 16);
            btnMenuDrawer.Name = "btnMenuDrawer";
            btnMenuDrawer.Outlined = true;
            btnMenuDrawer.Size = new Size(38, 38);
            btnMenuDrawer.TabIndex = 1;
            btnMenuDrawer.Text = "";
            btnMenuDrawer.Click += btnMenuDrawer_Click;
            // 
            // btnsettings
            // 
            btnsettings.AccessibleName = "Pengaturan";
            btnsettings.Icon = IconKind.Settings;
            btnsettings.Location = new Point(92, 16);
            btnsettings.Name = "btnsettings";
            btnsettings.Outlined = true;
            btnsettings.Size = new Size(38, 38);
            btnsettings.TabIndex = 2;
            btnsettings.Text = "";
            btnsettings.Click += btnSettings_Click;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(243, 241, 235);
            pnlFooter.Controls.Add(lblDbStatus);
            pnlFooter.Controls.Add(flowFooterRight);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 766);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(36, 1, 36, 0);
            pnlFooter.Size = new Size(1280, 34);
            pnlFooter.TabIndex = 2;
            pnlFooter.Paint += pnlFooter_Paint;
            // 
            // lblDbStatus
            // 
            lblDbStatus.Dock = DockStyle.Fill;
            lblDbStatus.Font = new Font("Segoe UI", 8.75F);
            lblDbStatus.ForeColor = Color.FromArgb(104, 116, 106);
            lblDbStatus.Location = new Point(36, 1);
            lblDbStatus.Name = "lblDbStatus";
            lblDbStatus.Padding = new Padding(16, 0, 0, 0);
            lblDbStatus.Size = new Size(960, 33);
            lblDbStatus.TabIndex = 0;
            lblDbStatus.Text = "Mode lokal  ·  SQLite terhubung";
            lblDbStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flowFooterRight
            // 
            flowFooterRight.AutoSize = true;
            flowFooterRight.Dock = DockStyle.Right;
            flowFooterRight.FlowDirection = FlowDirection.RightToLeft;
            flowFooterRight.Controls.Add(lblVersion);
            flowFooterRight.Controls.Add(btnAboutLink);
            flowFooterRight.Location = new Point(1080, 1);
            flowFooterRight.Name = "flowFooterRight";
            flowFooterRight.Size = new Size(164, 33);
            flowFooterRight.TabIndex = 1;
            flowFooterRight.WrapContents = false;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Dock = DockStyle.Fill;
            lblVersion.Font = new Font("Segoe UI", 8.75F);
            lblVersion.ForeColor = Color.FromArgb(104, 116, 106);
            lblVersion.Margin = new Padding(10, 0, 0, 0);
            lblVersion.Name = "lblVersion";
            lblVersion.Text = "Secarik   /   v1.4";
            lblVersion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnAboutLink
            // 
            btnAboutLink.AutoSize = true;
            btnAboutLink.Cursor = Cursors.Hand;
            btnAboutLink.Dock = DockStyle.Fill;
            btnAboutLink.Font = new Font("Segoe UI", 8.75F, FontStyle.Underline);
            btnAboutLink.ForeColor = Color.FromArgb(104, 116, 106);
            btnAboutLink.Margin = new Padding(0, 0, 4, 0);
            btnAboutLink.Name = "btnAboutLink";
            btnAboutLink.Text = "Tentang";
            btnAboutLink.TextAlign = ContentAlignment.MiddleRight;
            btnAboutLink.Click += btnAbout_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(243, 241, 235);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 78);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1280, 688);
            pnlContent.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            ClientSize = new Size(1280, 800);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            KeyPreview = true;
            MinimumSize = new Size(1040, 680);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Secarik";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            flowNav.ResumeLayout(false);
            pnlHeaderRight.ResumeLayout(false);
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            flowFooterRight.ResumeLayout(false);
            flowFooterRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ToolTip tipHeader;
        private Panel pnlHeader;
        private Panel pnlBrand;
        private FlowLayoutPanel flowNav;
        private NavButton btnDashboard;
        private NavButton btnKoleksi;
        private NavButton btnCatatan;
        private NavButton btnTarget;
        private NavButton btnStatistik;
        private Panel pnlHeaderRight;
        private NavButton btnCariHeader;
        private NavButton btnMenuDrawer;
        private NavButton btnsettings;
        private Panel pnlFooter;
        private Label lblDbStatus;
        private FlowLayoutPanel flowFooterRight;
        private Label btnAboutLink;
        private Label lblVersion;
        private Panel pnlContent;
    }
}
