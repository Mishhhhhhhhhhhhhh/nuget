namespace StroiMaterialy.Forms
{
    partial class FormOrders
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader      = new System.Windows.Forms.Panel();
            this.lblTitle       = new System.Windows.Forms.Label();
            this.lblUserName    = new System.Windows.Forms.Label();
            this.btnBack        = new System.Windows.Forms.Button();
            this.pnlToolbar     = new System.Windows.Forms.Panel();
            this.btnAddOrder    = new System.Windows.Forms.Button();
            this.btnEditOrder   = new System.Windows.Forms.Button();
            this.btnDeleteOrder = new System.Windows.Forms.Button();
            this.dataGridView   = new System.Windows.Forms.DataGridView();

            // Header
            this.pnlHeader.BackColor = Classes.AppStyle.SecondaryBackground;
            this.pnlHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height    = 55;
            this.pnlHeader.Controls.AddRange(new System.Windows.Forms.Control[]
                { this.lblTitle, this.lblUserName, this.btnBack });

            this.lblTitle.Text      = "Заказы";
            this.lblTitle.Font      = new System.Drawing.Font("Calibri", 14f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location  = new System.Drawing.Point(12, 14);
            this.lblTitle.AutoSize  = true;

            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.AutoSize  = true;
            this.lblUserName.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblUserName.Location  = new System.Drawing.Point(700, 18);

            this.btnBack.Text      = "← Назад";
            this.btnBack.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnBack.Location  = new System.Drawing.Point(890, 12);
            this.btnBack.Size      = new System.Drawing.Size(90, 30);
            this.btnBack.BackColor = Classes.AppStyle.AccentColor;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Click    += new System.EventHandler(this.BtnBack_Click);

            // Toolbar
            this.pnlToolbar.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Height    = 44;
            this.pnlToolbar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlToolbar.Controls.AddRange(new System.Windows.Forms.Control[]
                { this.btnAddOrder, this.btnEditOrder, this.btnDeleteOrder });

            this.btnAddOrder.Text = "+ Добавить заказ";
            this.btnAddOrder.Location  = new System.Drawing.Point(8, 8);
            this.btnAddOrder.Size      = new System.Drawing.Size(140, 28);
            this.btnAddOrder.BackColor = Classes.AppStyle.AccentColor;
            this.btnAddOrder.ForeColor = System.Drawing.Color.White;
            this.btnAddOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddOrder.Click    += new System.EventHandler(this.BtnAddOrder_Click);

            this.btnEditOrder.Text     = "✏ Изменить";
            this.btnEditOrder.Location  = new System.Drawing.Point(160, 8);
            this.btnEditOrder.Size      = new System.Drawing.Size(110, 28);
            this.btnEditOrder.BackColor = System.Drawing.Color.SteelBlue;
            this.btnEditOrder.ForeColor = System.Drawing.Color.White;
            this.btnEditOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditOrder.Click    += new System.EventHandler(this.BtnEditOrder_Click);

            this.btnDeleteOrder.Text     = "✕ Удалить";
            this.btnDeleteOrder.Location  = new System.Drawing.Point(282, 8);
            this.btnDeleteOrder.Size      = new System.Drawing.Size(110, 28);
            this.btnDeleteOrder.BackColor = System.Drawing.Color.Tomato;
            this.btnDeleteOrder.ForeColor = System.Drawing.Color.White;
            this.btnDeleteOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteOrder.Click    += new System.EventHandler(this.BtnDeleteOrder_Click);

            // Grid
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_CellDoubleClick);

            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlHeader);
        }

        private System.Windows.Forms.Panel        pnlHeader;
        private System.Windows.Forms.Label        lblTitle;
        private System.Windows.Forms.Label        lblUserName;
        private System.Windows.Forms.Button       btnBack;
        private System.Windows.Forms.Panel        pnlToolbar;
        private System.Windows.Forms.Button       btnAddOrder;
        private System.Windows.Forms.Button       btnEditOrder;
        private System.Windows.Forms.Button       btnDeleteOrder;
        private System.Windows.Forms.DataGridView dataGridView;
    }
}
