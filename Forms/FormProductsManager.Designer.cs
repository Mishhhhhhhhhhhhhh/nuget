namespace StroiMaterialy.Forms
{
    partial class FormProductsManager
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader       = new System.Windows.Forms.Panel();
            this.lblTitle        = new System.Windows.Forms.Label();
            this.lblUserName     = new System.Windows.Forms.Label();
            this.btnLogout       = new System.Windows.Forms.Button();
            this.btnOrders       = new System.Windows.Forms.Button();
            this.pnlToolbar      = new System.Windows.Forms.Panel();
            this.txtSearch       = new System.Windows.Forms.TextBox();
            this.cmbManufacturer = new System.Windows.Forms.ComboBox();
            this.cmbSort         = new System.Windows.Forms.ComboBox();
            this.cmbSortDir      = new System.Windows.Forms.ComboBox();
            this.btnAddProduct   = new System.Windows.Forms.Button();
            this.btnEditProduct  = new System.Windows.Forms.Button();
            this.btnDeleteProduct= new System.Windows.Forms.Button();
            this.splitMain       = new System.Windows.Forms.SplitContainer();
            this.dataGridView    = new System.Windows.Forms.DataGridView();
            this.picProduct      = new System.Windows.Forms.PictureBox();

            // ── pnlHeader ─────────────────────────────────────────────────
            this.pnlHeader.BackColor = Classes.AppStyle.SecondaryBackground;
            this.pnlHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height    = 55;
            this.pnlHeader.Controls.AddRange(new System.Windows.Forms.Control[]
                { this.lblTitle, this.btnOrders, this.lblUserName, this.btnLogout });

            this.lblTitle.Text      = "Список товаров";
            this.lblTitle.Font      = new System.Drawing.Font("Calibri", 14f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location  = new System.Drawing.Point(12, 14);
            this.lblTitle.AutoSize  = true;

            this.btnOrders.Text      = "📋 Заказы";
            this.btnOrders.Location  = new System.Drawing.Point(200, 10);
            this.btnOrders.Size      = new System.Drawing.Size(110, 34);
            this.btnOrders.BackColor = Classes.AppStyle.AccentColor;
            this.btnOrders.ForeColor = System.Drawing.Color.White;
            this.btnOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrders.Click    += new System.EventHandler(this.BtnOrders_Click);

            this.lblUserName.ForeColor = System.Drawing.Color.White;
            this.lblUserName.AutoSize  = true;
            this.lblUserName.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblUserName.Location  = new System.Drawing.Point(700, 18);

            this.btnLogout.Text      = "Выйти";
            this.btnLogout.Anchor    = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnLogout.Location  = new System.Drawing.Point(890, 12);
            this.btnLogout.Size      = new System.Drawing.Size(80, 30);
            this.btnLogout.BackColor = Classes.AppStyle.AccentColor;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Click    += new System.EventHandler(this.BtnLogout_Click);

            // ── pnlToolbar ────────────────────────────────────────────────
            this.pnlToolbar.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Height    = 45;
            this.pnlToolbar.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlToolbar.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.txtSearch, this.cmbManufacturer, this.cmbSort, this.cmbSortDir,
                this.btnAddProduct, this.btnEditProduct, this.btnDeleteProduct
            });

            // txtSearch
            this.txtSearch.Location       = new System.Drawing.Point(8, 10);
            this.txtSearch.Size           = new System.Drawing.Size(220, 24);
            this.txtSearch.PlaceholderText = "Поиск по всем полям...";
            this.txtSearch.TextChanged    += new System.EventHandler(this.TxtSearch_TextChanged);

            // cmbManufacturer
            this.cmbManufacturer.Location              = new System.Drawing.Point(240, 10);
            this.cmbManufacturer.Size                  = new System.Drawing.Size(180, 24);
            this.cmbManufacturer.DropDownStyle          = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbManufacturer.SelectedIndexChanged  += new System.EventHandler(this.CmbManufacturer_SelectedIndexChanged);

            // cmbSort
            this.cmbSort.Location             = new System.Drawing.Point(434, 10);
            this.cmbSort.Size                 = new System.Drawing.Size(160, 24);
            this.cmbSort.DropDownStyle         = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort.Items.AddRange(new object[] { "— Сортировка —", "Цена", "Скидка", "Кол-во на складе" });
            this.cmbSort.SelectedIndex         = 0;
            this.cmbSort.SelectedIndexChanged += new System.EventHandler(this.CmbSort_SelectedIndexChanged);

            // cmbSortDir
            this.cmbSortDir.Location             = new System.Drawing.Point(606, 10);
            this.cmbSortDir.Size                 = new System.Drawing.Size(130, 24);
            this.cmbSortDir.DropDownStyle         = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortDir.Items.AddRange(new object[] { "По возрастанию", "По убыванию" });
            this.cmbSortDir.SelectedIndex         = 0;
            this.cmbSortDir.SelectedIndexChanged += new System.EventHandler(this.CmbSortDir_SelectedIndexChanged);

            // btnAddProduct
            this.btnAddProduct.Text      = "+ Добавить";
            this.btnAddProduct.Location  = new System.Drawing.Point(760, 8);
            this.btnAddProduct.Size      = new System.Drawing.Size(100, 28);
            this.btnAddProduct.BackColor = Classes.AppStyle.AccentColor;
            this.btnAddProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.Click    += new System.EventHandler(this.BtnAddProduct_Click);

            // btnEditProduct
            this.btnEditProduct.Text      = "✏ Изменить";
            this.btnEditProduct.Location  = new System.Drawing.Point(872, 8);
            this.btnEditProduct.Size      = new System.Drawing.Size(100, 28);
            this.btnEditProduct.BackColor = System.Drawing.Color.SteelBlue;
            this.btnEditProduct.ForeColor = System.Drawing.Color.White;
            this.btnEditProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditProduct.Click    += new System.EventHandler(this.BtnEditProduct_Click);

            // btnDeleteProduct
            this.btnDeleteProduct.Text      = "✕ Удалить";
            this.btnDeleteProduct.Location  = new System.Drawing.Point(984, 8);
            this.btnDeleteProduct.Size      = new System.Drawing.Size(100, 28);
            this.btnDeleteProduct.BackColor = System.Drawing.Color.Tomato;
            this.btnDeleteProduct.ForeColor = System.Drawing.Color.White;
            this.btnDeleteProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteProduct.Click    += new System.EventHandler(this.BtnDeleteProduct_Click);

            // ── splitMain ─────────────────────────────────────────────────
            this.splitMain.Dock             = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.SplitterDistance = 820;

            this.dataGridView.Dock                     = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.SelectionChanged         += new System.EventHandler(this.DataGridView_SelectionChanged);
            this.dataGridView.CellDoubleClick          += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_CellDoubleClick);

            this.picProduct.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduct.Padding  = new System.Windows.Forms.Padding(10);

            this.splitMain.Panel1.Controls.Add(this.dataGridView);
            this.splitMain.Panel2.Controls.Add(this.picProduct);

            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlHeader);
        }

        private System.Windows.Forms.Panel          pnlHeader;
        private System.Windows.Forms.Label          lblTitle;
        private System.Windows.Forms.Label          lblUserName;
        private System.Windows.Forms.Button         btnLogout;
        private System.Windows.Forms.Button         btnOrders;
        private System.Windows.Forms.Panel          pnlToolbar;
        private System.Windows.Forms.TextBox        txtSearch;
        private System.Windows.Forms.ComboBox       cmbManufacturer;
        private System.Windows.Forms.ComboBox       cmbSort;
        private System.Windows.Forms.ComboBox       cmbSortDir;
        private System.Windows.Forms.Button         btnAddProduct;
        private System.Windows.Forms.Button         btnEditProduct;
        private System.Windows.Forms.Button         btnDeleteProduct;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView   dataGridView;
        private System.Windows.Forms.PictureBox     picProduct;
    }
}
