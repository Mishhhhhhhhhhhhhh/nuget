using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using StroiMaterialy.Classes;

namespace StroiMaterialy.Forms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            ApplyStyle();
        }

        // ─── Применение стиля ───────────────────────────────────────────────
        private void ApplyStyle()
        {
            this.Text            = "Вход — СтройМатериалы";
            this.BackColor       = AppStyle.PrimaryBackground;
            this.Font            = new Font(AppStyle.FontFamily, AppStyle.FontSize);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
        }

        // ─── Кнопка "Войти" ─────────────────────────────────────────────────
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login    = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    string query = @"
                        SELECT u.UserId, u.FullName, r.RoleName
                        FROM Users u
                        JOIN Roles r ON u.RoleId = r.RoleId
                        WHERE u.Login = @Login AND u.Password = @Password";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Login",    login);
                    cmd.Parameters.AddWithValue("@Password", password);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Заполняем сессию
                        CurrentUser.UserId   = Convert.ToInt32(reader["UserId"]);
                        CurrentUser.FullName = reader["FullName"].ToString();
                        CurrentUser.Role     = reader["RoleName"].ToString();

                        OpenMainForm();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль.\nПроверьте введённые данные.",
                            "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── Кнопка "Войти как гость" ───────────────────────────────────────
        private void BtnGuest_Click(object sender, EventArgs e)
        {
            CurrentUser.UserId   = 0;
            CurrentUser.FullName = "Гость";
            CurrentUser.Role     = "Гость";
            OpenMainForm();
        }

        // ─── Открытие главной формы по роли ─────────────────────────────────
        private void OpenMainForm()
        {
            Form mainForm;

            if (CurrentUser.IsAdmin || CurrentUser.IsManager)
                mainForm = new FormProductsManager();
            else
                mainForm = new FormProducts();

            mainForm.Show();
            this.Hide();

            // При закрытии главной формы — возвращаемся на вход
            mainForm.FormClosed += (s, args) =>
            {
                CurrentUser.Clear();
                txtLogin.Clear();
                txtPassword.Clear();
                this.Show();
            };
        }
    }
}
