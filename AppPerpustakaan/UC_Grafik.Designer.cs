namespace AppPerpustakaan
{
    partial class UC_Grafik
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblJudul = new Label();
            lblSub = new Label();
            pnlHeader = new Panel();
            pnlHeaderLeft = new Panel();
            pnlHeaderRight = new Panel();
            flowFilter = new FlowLayoutPanel();
            lblFilter = new Label();
            cmbPriode = new InputCombo();
            pnlChartWrap = new Panel();
            pnlChartContainer = new RoundedPanel();
            lblPlaceholderGrafik = new Label();
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            pnlHeader.SuspendLayout();
            pnlHeaderLeft.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            flowFilter.SuspendLayout();
            pnlChartWrap.SuspendLayout();
            pnlChartContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.Dock = DockStyle.Top;
            lblJudul.Font = new Font("Georgia", 21F, FontStyle.Bold);
            lblJudul.ForeColor = Color.FromArgb(35, 32, 29);
            lblJudul.Location = new Point(0, 0);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(560, 48);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Grafik Aktivitas Membaca";
            lblJudul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSub
            // 
            lblSub.Dock = DockStyle.Top;
            lblSub.Font = new Font("Segoe UI", 9.75F);
            lblSub.ForeColor = Color.FromArgb(110, 103, 95);
            lblSub.Location = new Point(0, 48);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(560, 26);
            lblSub.TabIndex = 1;
            lblSub.Text = "Statistik koleksi dan peta relasi antara buku, penulis, kategori, dan catatan.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeaderLeft
            // 
            pnlHeaderLeft.Controls.Add(lblSub);
            pnlHeaderLeft.Controls.Add(lblJudul);
            pnlHeaderLeft.Dock = DockStyle.Fill;
            pnlHeaderLeft.Location = new Point(0, 0);
            pnlHeaderLeft.Name = "pnlHeaderLeft";
            pnlHeaderLeft.Size = new Size(560, 80);
            pnlHeaderLeft.TabIndex = 0;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblFilter.ForeColor = Color.FromArgb(35, 32, 29);
            lblFilter.Margin = new Padding(0, 11, 10, 0);
            lblFilter.Name = "lblFilter";
            lblFilter.TabIndex = 0;
            lblFilter.Text = "Periode :";
            // 
            // cmbPriode
            // 
            cmbPriode.Margin = new Padding(0, 4, 0, 0);
            cmbPriode.Name = "cmbPriode";
            cmbPriode.Size = new Size(200, 40);
            cmbPriode.TabIndex = 1;
            // 
            // flowFilter
            // 
            flowFilter.Controls.Add(lblFilter);
            flowFilter.Controls.Add(cmbPriode);
            flowFilter.Dock = DockStyle.Fill;
            flowFilter.Name = "flowFilter";
            flowFilter.Padding = new Padding(0, 6, 0, 0);
            flowFilter.TabIndex = 0;
            flowFilter.WrapContents = false;
            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.Controls.Add(flowFilter);
            pnlHeaderRight.Dock = DockStyle.Right;
            pnlHeaderRight.Location = new Point(560, 0);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Size = new Size(330, 80);
            pnlHeaderRight.TabIndex = 1;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(pnlHeaderLeft);
            pnlHeader.Controls.Add(pnlHeaderRight);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(28, 20);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(890, 80);
            pnlHeader.TabIndex = 1;
            // 
            // pnlChartWrap
            // 
            pnlChartWrap.Controls.Add(pnlChartContainer);
            pnlChartWrap.Dock = DockStyle.Fill;
            pnlChartWrap.Location = new Point(28, 100);
            pnlChartWrap.Name = "pnlChartWrap";
            pnlChartWrap.Padding = new Padding(0, 8, 0, 0);
            pnlChartWrap.Size = new Size(890, 546);
            pnlChartWrap.TabIndex = 0;
            // 
            // pnlChartContainer
            // 
            pnlChartContainer.Controls.Add(lblPlaceholderGrafik);
            pnlChartContainer.Controls.Add(webView);
            pnlChartContainer.Dock = DockStyle.Fill;
            pnlChartContainer.Name = "pnlChartContainer";
            pnlChartContainer.Padding = new Padding(3);
            pnlChartContainer.TabIndex = 0;
            // 
            // lblPlaceholderGrafik
            // 
            lblPlaceholderGrafik.Dock = DockStyle.Fill;
            lblPlaceholderGrafik.Font = new Font("Segoe UI", 10.5F);
            lblPlaceholderGrafik.ForeColor = Color.FromArgb(110, 103, 95);
            lblPlaceholderGrafik.Name = "lblPlaceholderGrafik";
            lblPlaceholderGrafik.TabIndex = 0;
            lblPlaceholderGrafik.Text = "Memuat grafik...";
            lblPlaceholderGrafik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // webView
            // 
            webView.AllowExternalDrop = false;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.White;
            webView.Dock = DockStyle.Fill;
            webView.Name = "webView";
            webView.TabIndex = 1;
            webView.ZoomFactor = 1D;
            // 
            // UC_Grafik
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(251, 249, 245);
            Controls.Add(pnlChartWrap);
            Controls.Add(pnlHeader);
            Name = "UC_Grafik";
            Padding = new Padding(28, 20, 28, 20);
            Size = new Size(946, 666);
            Load += UC_Grafik_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeaderLeft.ResumeLayout(false);
            pnlHeaderRight.ResumeLayout(false);
            flowFilter.ResumeLayout(false);
            flowFilter.PerformLayout();
            pnlChartWrap.ResumeLayout(false);
            pnlChartContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblJudul;
        private Label lblSub;
        private Panel pnlHeader;
        private Panel pnlHeaderLeft;
        private Panel pnlHeaderRight;
        private FlowLayoutPanel flowFilter;
        private Label lblFilter;
        private InputCombo cmbPriode;
        private Panel pnlChartWrap;
        private RoundedPanel pnlChartContainer;
        private Label lblPlaceholderGrafik;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
    }
}
