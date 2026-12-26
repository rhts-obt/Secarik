namespace AppPerpustakaan
{
    partial class UC_MenuUtama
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
            tabPage4 = new TabPage();
            tabPage3 = new TabPage();
            tabPage2 = new TabPage();
            tabPage1 = new TabPage();
            tabControl1 = new TabControl();
            pnlTabs = new Panel();
            flowTabs = new FlowLayoutPanel();
            btnTabKoleksi = new TabButton();
            btnTabCatatan = new TabButton();
            btnTabTarget = new TabButton();
            btnTabGrafik = new TabButton();
            pnlTabLine = new Panel();
            tabControl1.SuspendLayout();
            pnlTabs.SuspendLayout();
            flowTabs.SuspendLayout();
            SuspendLayout();
            // 
            // tabPage4
            // 
            tabPage4.BackColor = Color.FromArgb(243, 241, 235);
            tabPage4.Location = new Point(4, 5);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(868, 570);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Grafik Stastistik";
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(243, 241, 235);
            tabPage3.Location = new Point(4, 5);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(868, 570);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Target Membaca";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(243, 241, 235);
            tabPage2.Location = new Point(4, 5);
            tabPage2.Name = "tabPage2";
            tabPage2.Size = new Size(868, 570);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Catatan Membaca";
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(243, 241, 235);
            tabPage1.Location = new Point(4, 5);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(868, 570);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Koleksi Buku";
            // 
            // tabControl1
            // 
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.Location = new Point(0, 52);
            tabControl1.Name = "tabControl1";
            tabControl1.Padding = new Point(0, 0);
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(960, 628);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // btnTabKoleksi
            // 
            btnTabKoleksi.Location = new Point(28, 8);
            btnTabKoleksi.Margin = new Padding(0, 0, 6, 0);
            btnTabKoleksi.Name = "btnTabKoleksi";
            btnTabKoleksi.Size = new Size(150, 43);
            btnTabKoleksi.TabIndex = 0;
            btnTabKoleksi.Text = "Koleksi Buku";
            // 
            // btnTabCatatan
            // 
            btnTabCatatan.Location = new Point(184, 8);
            btnTabCatatan.Margin = new Padding(0, 0, 6, 0);
            btnTabCatatan.Name = "btnTabCatatan";
            btnTabCatatan.Size = new Size(160, 43);
            btnTabCatatan.TabIndex = 1;
            btnTabCatatan.Text = "Catatan Membaca";
            // 
            // btnTabTarget
            // 
            btnTabTarget.Location = new Point(350, 8);
            btnTabTarget.Margin = new Padding(0, 0, 6, 0);
            btnTabTarget.Name = "btnTabTarget";
            btnTabTarget.Size = new Size(150, 43);
            btnTabTarget.TabIndex = 2;
            btnTabTarget.Text = "Target Membaca";
            // 
            // btnTabGrafik
            // 
            btnTabGrafik.Location = new Point(506, 8);
            btnTabGrafik.Margin = new Padding(0, 0, 6, 0);
            btnTabGrafik.Name = "btnTabGrafik";
            btnTabGrafik.Size = new Size(170, 43);
            btnTabGrafik.TabIndex = 3;
            btnTabGrafik.Text = "Grafik & Knowledge Graph";
            // 
            // flowTabs
            // 
            flowTabs.Controls.Add(btnTabKoleksi);
            flowTabs.Controls.Add(btnTabCatatan);
            flowTabs.Controls.Add(btnTabTarget);
            flowTabs.Controls.Add(btnTabGrafik);
            flowTabs.Dock = DockStyle.Fill;
            flowTabs.Location = new Point(0, 0);
            flowTabs.Name = "flowTabs";
            flowTabs.Padding = new Padding(28, 8, 28, 0);
            flowTabs.Size = new Size(960, 51);
            flowTabs.TabIndex = 0;
            flowTabs.WrapContents = false;
            // 
            // pnlTabLine
            // 
            pnlTabLine.BackColor = Color.FromArgb(227, 229, 220);
            pnlTabLine.Dock = DockStyle.Bottom;
            pnlTabLine.Location = new Point(0, 51);
            pnlTabLine.Name = "pnlTabLine";
            pnlTabLine.Size = new Size(960, 1);
            pnlTabLine.TabIndex = 1;
            // 
            // pnlTabs
            // 
            pnlTabs.BackColor = Color.FromArgb(243, 241, 235);
            pnlTabs.Controls.Add(flowTabs);
            pnlTabs.Controls.Add(pnlTabLine);
            pnlTabs.Dock = DockStyle.Top;
            pnlTabs.Location = new Point(0, 0);
            pnlTabs.Name = "pnlTabs";
            pnlTabs.Size = new Size(960, 52);
            pnlTabs.TabIndex = 1;
            // 
            // UC_MenuUtama
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 241, 235);
            Controls.Add(tabControl1);
            Controls.Add(pnlTabs);
            Name = "UC_MenuUtama";
            Size = new Size(960, 680);
            tabControl1.ResumeLayout(false);
            pnlTabs.ResumeLayout(false);
            flowTabs.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage tabPage4;
        private TabPage tabPage3;
        private TabPage tabPage2;
        private TabPage tabPage1;
        private TabControl tabControl1;
        private Panel pnlTabs;
        private Panel pnlTabLine;
        private FlowLayoutPanel flowTabs;
        private TabButton btnTabKoleksi;
        private TabButton btnTabCatatan;
        private TabButton btnTabTarget;
        private TabButton btnTabGrafik;
    }
}
