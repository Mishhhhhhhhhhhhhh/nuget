namespace StroiMaterialy.Forms
{
    partial class FormProductEdit
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblIdCaption    = new System.Windows.Forms.Label();
            this.lblIdValue      = new System.Windows.Forms.Label();
            this.lblArticle      = new System.Windows.Forms.Label();
            this.txtArticle      = new System.Windows.Forms.TextBox();
            this.lblProductName  = new System.Windows.Forms.Label();
            this.txtProductName  = new System.Windows.Forms.TextBox();
            this.lblCategory     = new System.Windows.Forms.Label();
            this.cmbCategory     = new System.Windows.Forms.ComboBox();
            this.lblManufacturer = new System.Windows.Forms.Label();
            this.cmbManufacturer = new System.Windows.Forms.ComboBox();
            this.lblUnit         = new System.Windows.Forms.Label();
            this.txtUnit         = new System.Windows.Forms.TextBox();
            this.lblPrice        = new System.Windows.Forms.Label();
            this.txtPrice        = new System.Windows.Forms.TextBox();
            this.lblDiscount     = new System.Windows.Forms.Label();
            this.txtDiscount     = new System.Windows.Forms.TextBox();
            this.lblStock        = new System.Windows.Forms.Label();
            this.txtStock        = new System.Windows.Forms.TextBox();
            this.lblDescription  = new System.Windows.Forms.Label();
            this.txtDescription  = new System.Windows.Forms.TextBox();
            this.picPreview      = new System.Windows.Forms.PictureBox();
            this.btnChoosePhoto  = new System.Windows.Forms.Button();
            this.btnSave         = new System.Windows.Forms.Button();
            this.btnCancel       = new System.Windows.Forms.Button();

            int lx = 20, fx = 160, fw = 220, row = 20, step = 34;

            void AddRow(System.Windows.Forms.Label lbl, string caption,
                        System.Windows.Forms.Control ctrl)
            {
                lbl.Text     = caption;
                lbl.Location = new System.Drawing.Point(lx, row + 3);
                lbl.AutoSize = true;
                ctrl.Location = new System.Drawing.Point(fx, row);
                if (ctrl is System.Windows.Forms.TextBox tb) tb.Size = new System.Drawing.Size(fw, 24);
                if (ctrl is System.Windows.Forms.ComboBox cb) { cb.Size = new System.Drawing.Size(fw, 24); cb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; }
                this.Controls.Add(lbl);
                this.Controls.Add(ctrl);
                row += step;
            }

            AddRow(lblIdCaption,    "ID (авто):",         lblIdValue);
            AddRow(lblArticle,      "Артикул:",           txtArticle);
            AddRow(lblProductName,  "Наименование:",      txtProductName);
            AddRow(lblCategory,     "Категория:",         cmbCategory);
            AddRow(lblManufacturer, "Производитель:",     cmbManufacturer);
            AddRow(lblUnit,         "Единица изм.:",      txtUnit);
            AddRow(lblPrice,        "Цена (руб.):",       txtPrice);
            AddRow(lblDiscount,     "Скидка (%):",        txtDiscount);
            AddRow(lblStock,        "Кол-во на складе:", txtStock);

            // Description — многострочное
            this.lblDescription.Text     = "Описание:";
            this.lblDescription.Location = new System.Drawing.Point(lx, row + 3);
            this.lblDescription.AutoSize = true;
            this.txtDescription.Location = new System.Drawing.Point(fx, row);
            this.txtDescription.Size     = new System.Drawing.Size(fw, 60);
            this.txtDescription.Multiline = true;
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtDescription);
            row += 70;

            // Фото
            this.picPreview.Location = new System.Drawing.Point(fx, row);
            this.picPreview.Size     = new System.Drawing.Size(150, 100);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.picPreview);

            this.btnChoosePhoto.Text      = "📷 Выбрать фото";
            this.btnChoosePhoto.Location  = new System.Drawing.Point(fx + 160, row + 35);
            this.btnChoosePhoto.Size      = new System.Drawing.Size(130, 30);
            this.btnChoosePhoto.BackColor = System.Drawing.Color.LightGray;
            this.btnChoosePhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChoosePhoto.Click    += new System.EventHandler(this.BtnChoosePhoto_Click);
            this.Controls.Add(this.btnChoosePhoto);
            row += 110;

            // Кнопки
            this.btnSave.Text      = "💾 Сохранить";
            this.btnSave.Location  = new System.Drawing.Point(fx, row);
            this.btnSave.Size      = new System.Drawing.Size(120, 34);
            this.btnSave.BackColor = Classes.AppStyle.AccentColor;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font      = new System.Drawing.Font("Calibri", 10f, System.Drawing.FontStyle.Bold);
            this.btnSave.Click    += new System.EventHandler(this.BtnSave_Click);

            this.btnCancel.Text      = "Отмена";
            this.btnCancel.Location  = new System.Drawing.Point(fx + 135, row);
            this.btnCancel.Size      = new System.Drawing.Size(90, 34);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Click    += new System.EventHandler(this.BtnCancel_Click);

            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ClientSize   = new System.Drawing.Size(420, row + 55);
            this.AcceptButton = this.btnSave;
        }

        private System.Windows.Forms.Label    lblIdCaption;
        private System.Windows.Forms.Label    lblIdValue;
        private System.Windows.Forms.Label    lblArticle;
        private System.Windows.Forms.TextBox  txtArticle;
        private System.Windows.Forms.Label    lblProductName;
        private System.Windows.Forms.TextBox  txtProductName;
        private System.Windows.Forms.Label    lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label    lblManufacturer;
        private System.Windows.Forms.ComboBox cmbManufacturer;
        private System.Windows.Forms.Label    lblUnit;
        private System.Windows.Forms.TextBox  txtUnit;
        private System.Windows.Forms.Label    lblPrice;
        private System.Windows.Forms.TextBox  txtPrice;
        private System.Windows.Forms.Label    lblDiscount;
        private System.Windows.Forms.TextBox  txtDiscount;
        private System.Windows.Forms.Label    lblStock;
        private System.Windows.Forms.TextBox  txtStock;
        private System.Windows.Forms.Label    lblDescription;
        private System.Windows.Forms.TextBox  txtDescription;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Button   btnChoosePhoto;
        private System.Windows.Forms.Button   btnSave;
        private System.Windows.Forms.Button   btnCancel;
    }
}
