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
            UnsubscribeEvents();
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
            pnlToolbar = new Panel();
            pnlSegment = new RoundedPanel();
            btnSegStat = new TabButton();
            btnSegGraph = new TabButton();
            pnlFilterRight = new Panel();
            cmbPriode = new InputCombo();
            pnlChartWrap = new Panel();
            lblPlaceholderGrafik = new Label();
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlSegment.SuspendLayout();
            pnlFilterRight.SuspendLayout();
            pnlChartWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            SuspendLayout();
            // 
            // lblJudul
            // 
            lblJudul.Dock = DockStyle.Top;
            lblJudul.Font = new Font("Georgia", 22.5F);
            lblJudul.ForeColor = Color.FromArgb(37, 44, 38);
            lblJudul.Location = new Point(0, 0);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(1208, 40);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Statistik & pengetahuan";
            lblJudul.TextAlign = ContentAlignment.MiddleLeft;
            lblJudul.UseMnemonic = false;
            // 
            // lblSub
            // 
            lblSub.Dock = DockStyle.Top;
            lblSub.Font = new Font("Segoe UI", 9.75F);
            lblSub.ForeColor = Color.FromArgb(104, 116, 106);
            lblSub.Location = new Point(0, 40);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(1208, 24);
            lblSub.TabIndex = 1;
            lblSub.Text = "Jelajahi pola bacaan dan hubungan ide dalam koleksimu.";
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSub);
            pnlHeader.Controls.Add(lblJudul);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(36, 18);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(0, 0, 0, 10);
            pnlHeader.Size = new Size(1208, 74);
            pnlHeader.TabIndex = 1;
            // 
            // pnlToolbar
            // 
            pnlToolbar.Controls.Add(pnlSegment);
            pnlToolbar.Controls.Add(pnlFilterRight);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(36, 92);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(0, 2, 0, 12);
            pnlToolbar.Size = new Size(1208, 56);
            pnlToolbar.TabIndex = 2;
            // 
            // pnlSegment
            // 
            pnlSegment.Controls.Add(btnSegGraph);
            pnlSegment.Controls.Add(btnSegStat);
            pnlSegment.Dock = DockStyle.Left;
            pnlSegment.FillColor = Color.FromArgb(255, 254, 250);
            pnlSegment.Location = new Point(0, 2);
            pnlSegment.Name = "pnlSegment";
            pnlSegment.Padding = new Padding(4);
            pnlSegment.Radius = 11;
            pnlSegment.Size = new Size(302, 42);
            pnlSegment.TabIndex = 0;
            // 
            // btnSegStat
            // 
            btnSegStat.Dock = DockStyle.Left;
            btnSegStat.Icon = IconKind.BarChart;
            btnSegStat.Location = new Point(4, 4);
            btnSegStat.Name = "btnSegStat";
            btnSegStat.PillStyle = true;
            btnSegStat.Selected = true;
            btnSegStat.Size = new Size(124, 34);
            btnSegStat.TabIndex = 0;
            btnSegStat.Text = "Statistik";
            // 
            // btnSegGraph
            // 
            btnSegGraph.Dock = DockStyle.Fill;
            btnSegGraph.Icon = IconKind.GraphNodes;
            btnSegGraph.Location = new Point(128, 4);
            btnSegGraph.Name = "btnSegGraph";
            btnSegGraph.PillStyle = true;
            btnSegGraph.Size = new Size(170, 34);
            btnSegGraph.TabIndex = 1;
            btnSegGraph.Text = "Knowledge Graph";
            // 
            // pnlFilterRight
            // 
            pnlFilterRight.Controls.Add(cmbPriode);
            pnlFilterRight.Dock = DockStyle.Right;
            pnlFilterRight.Location = new Point(1018, 2);
            pnlFilterRight.Name = "pnlFilterRight";
            pnlFilterRight.Size = new Size(190, 42);
            pnlFilterRight.TabIndex = 1;
            // 
            // cmbPriode
            // 
            cmbPriode.Dock = DockStyle.Fill;
            cmbPriode.Location = new Point(0, 0);
            cmbPriode.Name = "cmbPriode";
            cmbPriode.Size = new Size(190, 42);
            cmbPriode.TabIndex = 0;
            // 
            // pnlChartWrap
            // 
            pnlChartWrap.Controls.Add(lblPlaceholderGrafik);
            pnlChartWrap.Controls.Add(webView);
            pnlChartWrap.Dock = DockStyle.Fill;
            pnlChartWrap.Location = new Point(36, 148);
            pnlChartWrap.Name = "pnlChartWrap";
            pnlChartWrap.Size = new Size(1208, 516);
            pnlChartWrap.TabIndex = 0;
            // 
            // lblPlaceholderGrafik
            // 
            lblPlaceholderGrafik.BackColor = Color.FromArgb(255, 254, 250);
            lblPlaceholderGrafik.Dock = DockStyle.Fill;
            lblPlaceholderGrafik.Font = new Font("Segoe UI", 10F);
            lblPlaceholderGrafik.ForeColor = Color.FromArgb(104, 116, 106);
            lblPlaceholderGrafik.Location = new Point(0, 0);
            lblPlaceholderGrafik.Name = "lblPlaceholderGrafik";
            lblPlaceholderGrafik.Size = new Size(1208, 516);
            lblPlaceholderGrafik.TabIndex = 0;
            lblPlaceholderGrafik.Text = "Memuat statistik & graf pengetahuan...";
            lblPlaceholderGrafik.TextAlign = ContentAlignment.MiddleCenter;
            lblPlaceholderGrafik.UseMnemonic = false;
            // 
            // webView
            // 
            webView.AllowExternalDrop = false;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = Color.FromArgb(243, 241, 235);
            webView.Dock = DockStyle.Fill;
            webView.Location = new Point(0, 0);
            webView.Name = "webView";
            webView.Size = new Size(1208, 516);
            webView.TabIndex = 1;
            webView.ZoomFactor = 1D;
            // 
            // UC_Grafik
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            Controls.Add(pnlChartWrap);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Name = "UC_Grafik";
            Padding = new Padding(36, 18, 36, 18);
            Size = new Size(1280, 682);
            Load += UC_Grafik_Load;
            pnlHeader.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlSegment.ResumeLayout(false);
            pnlFilterRight.ResumeLayout(false);
            pnlChartWrap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblJudul;
        private Label lblSub;
        private Panel pnlHeader;
        private Panel pnlToolbar;
        private RoundedPanel pnlSegment;
        private TabButton btnSegStat;
        private TabButton btnSegGraph;
        private Panel pnlFilterRight;
        private InputCombo cmbPriode;
        private Panel pnlChartWrap;
        private Label lblPlaceholderGrafik;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
    }
}
