namespace StroiMaterialy.Forms
{
    partial class FormProducts
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader    = new System.Windows.Forms.Panel();
            this.lblTitle     = new System.Windows.Forms.Label();
            this.lblUserName  = new System.Windows.Forms.Label();
            this.btnLogout    = new System.Windows.Forms.Button();
            this.splitMain    = new System.Windows.Forms.SplitContainer();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.picProduct   = new System.Windows.Forms.PictureBox();

            // ── pnlHeader ─────────────────────────────────────────────────
            this.pnlHeader.BackColor = Classes.AppStyle.SecondaryBackground;
            this.pnlHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height    = 55;
            this.pnlHeader.Controls.AddRange(new System.Windows.Forms.Control[]
                { this.lblTitle, this.lblUserName, this.btnLogout });

            this.lblTitle.Text      = "Список товаров";
            this.lblTitle.Font      = new System.Drawing.Font("Calibri", 14f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location  = new System.Drawing.Point(12, 14);
            this.lblTitle.AutoSize  = true;

            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.Font      = new System.Drawing.Font("Calibri", 10f);
            this.lblUserName.AutoSize  = true;
            this.lblUserName.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblUserName.Location  = new System.Drawing.Point(700, 18);

            this.btnLogout.Text      = "Выйти";
            this.btnLogout.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnLogout.Location  = new System.Drawing.Point(880, 12);
            this.btnLogout.Size      = new System.Drawing.Size(80, 30);
            this.btnLogout.BackColor = Classes.AppStyle.AccentColor;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Click    += new System.EventHandler(this.BtnLogout_Click);

            // ── splitMain ─────────────────────────────────────────────────
            this.splitMain.Dock        = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.splitMain.SplitterDistance = 800;

            // ── dataGridView ──────────────────────────────────────────────
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.SelectionChanged += new System.EventHandler(this.DataGridView_SelectionChanged);

            // ── picProduct ────────────────────────────────────────────────
            this.picProduct.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduct.Padding  = new System.Windows.Forms.Padding(10);

            this.splitMain.Panel1.Controls.Add(this.dataGridView);
            this.splitMain.Panel2.Controls.Add(this.picProduct);

            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlHeader);
        }

        private System.Windows.Forms.Panel         pnlHeader;
        private System.Windows.Forms.Label         lblTitle;
        private System.Windows.Forms.Label         lblUserName;
        private System.Windows.Forms.Button        btnLogout;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView  dataGridView;
        private System.Windows.Forms.PictureBox    picProduct;
    }
}
