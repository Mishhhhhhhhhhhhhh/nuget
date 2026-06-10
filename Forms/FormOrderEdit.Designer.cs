namespace StroiMaterialy.Forms
{
    partial class FormOrderEdit
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblOrderDate    = new System.Windows.Forms.Label();
            this.dtpOrderDate    = new System.Windows.Forms.DateTimePicker();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.lblPickupPoint  = new System.Windows.Forms.Label();
            this.cmbPickupPoint  = new System.Windows.Forms.ComboBox();
            this.lblStatus       = new System.Windows.Forms.Label();
            this.cmbStatus       = new System.Windows.Forms.ComboBox();
            this.lblPickupCode   = new System.Windows.Forms.Label();
            this.txtPickupCode   = new System.Windows.Forms.TextBox();
            this.btnSave         = new System.Windows.Forms.Button();
            this.btnCancel       = new System.Windows.Forms.Button();

            int lx = 20, fx = 160, fw = 260, row = 20, step = 36;

            void Row(System.Windows.Forms.Label lbl, string cap, System.Windows.Forms.Control ctrl)
            {
                lbl.Text = cap; lbl.Location = new System.Drawing.Point(lx, row + 3); lbl.AutoSize = true;
                ctrl.Location = new System.Drawing.Point(fx, row);
                if (ctrl is System.Windows.Forms.TextBox t) t.Size = new System.Drawing.Size(fw, 24);
                if (ctrl is System.Windows.Forms.ComboBox c) { c.Size = new System.Drawing.Size(fw, 24); c.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; }
                if (ctrl is System.Windows.Forms.DateTimePicker d) d.Size = new System.Drawing.Size(fw, 24);
                this.Controls.Add(lbl); this.Controls.Add(ctrl); row += step;
            }

            Row(lblOrderDate,    "Дата заказа:",      dtpOrderDate);
            Row(lblDeliveryDate, "Дата доставки:",    dtpDeliveryDate);
            Row(lblPickupPoint,  "Пункт выдачи:",     cmbPickupPoint);
            Row(lblStatus,       "Статус заказа:",    cmbStatus);
            Row(lblPickupCode,   "Код получения:",    txtPickupCode);

            this.btnSave.Text      = "💾 Сохранить";
            this.btnSave.Location  = new System.Drawing.Point(fx, row);
            this.btnSave.Size      = new System.Drawing.Size(120, 34);
            this.btnSave.BackColor = Classes.AppStyle.AccentColor;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Click    += new System.EventHandler(this.BtnSave_Click);

            this.btnCancel.Text     = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(fx + 135, row);
            this.btnCancel.Size     = new System.Drawing.Size(90, 34);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Click   += new System.EventHandler(this.BtnCancel_Click);

            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);

            this.ClientSize   = new System.Drawing.Size(460, row + 55);
            this.AcceptButton = this.btnSave;
        }

        private System.Windows.Forms.Label           lblOrderDate;
        private System.Windows.Forms.DateTimePicker  dtpOrderDate;
        private System.Windows.Forms.Label           lblDeliveryDate;
        private System.Windows.Forms.DateTimePicker  dtpDeliveryDate;
        private System.Windows.Forms.Label           lblPickupPoint;
        private System.Windows.Forms.ComboBox        cmbPickupPoint;
        private System.Windows.Forms.Label           lblStatus;
        private System.Windows.Forms.ComboBox        cmbStatus;
        private System.Windows.Forms.Label           lblPickupCode;
        private System.Windows.Forms.TextBox         txtPickupCode;
        private System.Windows.Forms.Button          btnSave;
        private System.Windows.Forms.Button          btnCancel;
    }
}
