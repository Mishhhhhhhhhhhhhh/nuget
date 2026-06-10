namespace StroiMaterialy.Forms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picLogo     = new System.Windows.Forms.PictureBox();
            this.lblTitle    = new System.Windows.Forms.Label();
            this.lblLogin    = new System.Windows.Forms.Label();
            this.txtLogin    = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin    = new System.Windows.Forms.Button();
            this.btnGuest    = new System.Windows.Forms.Button();
            this.pnlHeader   = new System.Windows.Forms.Panel();

            // ── pnlHeader (золотая шапка) ────────────────────────────────
            this.pnlHeader.BackColor = Classes.AppStyle.SecondaryBackground;
            this.pnlHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height    = 80;
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.Controls.Add(this.lblTitle);

            // ── picLogo ──────────────────────────────────────────────────
            this.picLogo.Location  = new System.Drawing.Point(10, 10);
            this.picLogo.Size      = new System.Drawing.Size(60, 60);
            this.picLogo.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            // Логотип загружается в Program.cs или здесь:
            // this.picLogo.Image = Image.FromFile("Resources/icon.png");

            // ── lblTitle ─────────────────────────────────────────────────
            this.lblTitle.Text      = "СтройМатериалы";
            this.lblTitle.Font      = new System.Drawing.Font("Calibri", 18f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location  = new System.Drawing.Point(80, 20);
            this.lblTitle.Size      = new System.Drawing.Size(300, 40);
            this.lblTitle.AutoSize  = false;

            // ── lblLogin ─────────────────────────────────────────────────
            this.lblLogin.Text     = "Логин:";
            this.lblLogin.Location = new System.Drawing.Point(60, 110);
            this.lblLogin.AutoSize = true;

            // ── txtLogin ─────────────────────────────────────────────────
            this.txtLogin.Location = new System.Drawing.Point(60, 130);
            this.txtLogin.Size     = new System.Drawing.Size(280, 24);

            // ── lblPassword ───────────────────────────────────────────────
            this.lblPassword.Text     = "Пароль:";
            this.lblPassword.Location = new System.Drawing.Point(60, 170);
            this.lblPassword.AutoSize = true;

            // ── txtPassword ───────────────────────────────────────────────
            this.txtPassword.Location     = new System.Drawing.Point(60, 190);
            this.txtPassword.Size         = new System.Drawing.Size(280, 24);
            this.txtPassword.PasswordChar = '●';

            // ── btnLogin ─────────────────────────────────────────────────
            this.btnLogin.Text      = "Войти";
            this.btnLogin.Location  = new System.Drawing.Point(60, 235);
            this.btnLogin.Size      = new System.Drawing.Size(130, 34);
            this.btnLogin.BackColor = Classes.AppStyle.AccentColor;
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font      = new System.Drawing.Font("Calibri", 10f, System.Drawing.FontStyle.Bold);
            this.btnLogin.Click    += new System.EventHandler(this.BtnLogin_Click);

            // ── btnGuest ─────────────────────────────────────────────────
            this.btnGuest.Text      = "Войти как гость";
            this.btnGuest.Location  = new System.Drawing.Point(210, 235);
            this.btnGuest.Size      = new System.Drawing.Size(130, 34);
            this.btnGuest.BackColor = System.Drawing.Color.LightGray;
            this.btnGuest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuest.Click    += new System.EventHandler(this.BtnGuest_Click);

            // ── Form ─────────────────────────────────────────────────────
            this.ClientSize = new System.Drawing.Size(400, 310);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnGuest);
            this.AcceptButton = this.btnLogin;
        }

        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label      lblTitle;
        private System.Windows.Forms.Label      lblLogin;
        private System.Windows.Forms.TextBox    txtLogin;
        private System.Windows.Forms.Label      lblPassword;
        private System.Windows.Forms.TextBox    txtPassword;
        private System.Windows.Forms.Button     btnLogin;
        private System.Windows.Forms.Button     btnGuest;
        private System.Windows.Forms.Panel      pnlHeader;
    }
}
