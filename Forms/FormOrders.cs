using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using StroiMaterialy.Classes;

namespace StroiMaterialy.Forms
{
    public partial class FormOrders : Form
    {
        public FormOrders()
        {
            InitializeComponent();
            ApplyStyle();
            LoadOrders();
        }

        private void ApplyStyle()
        {
            this.Text        = "Заказы — СтройМатериалы";
            this.BackColor   = AppStyle.PrimaryBackground;
            this.Font        = new Font(AppStyle.FontFamily, AppStyle.FontSize);
            this.WindowState = FormWindowState.Maximized;
            lblUserName.Text = CurrentUser.FullName;

            btnAddOrder.Visible    = CurrentUser.IsAdmin;
            btnEditOrder.Visible   = CurrentUser.IsAdmin;
            btnDeleteOrder.Visible = CurrentUser.IsAdmin;
        }

        public void LoadOrders()
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    string query = @"
                        SELECT o.OrderId,
                               o.OrderDate      AS [Дата заказа],
                               o.DeliveryDate   AS [Дата доставки],
                               pp.Address       AS [Пункт выдачи],
                               u.FullName       AS [Клиент],
                               o.PickupCode     AS [Код получения],
                               o.OrderStatus    AS [Статус]
                        FROM Orders o
                        JOIN PickupPoints pp ON o.PickupPointId = pp.PickupPointId
                        JOIN Users        u  ON o.UserId        = u.UserId
                        ORDER BY o.OrderDate DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView.DataSource = table;
                    ConfigureGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
            dataGridView.ReadOnly              = true;
            dataGridView.AllowUserToAddRows    = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.RowHeadersVisible     = false;
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = AppStyle.SecondaryBackground;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font(AppStyle.FontFamily, AppStyle.FontSize, FontStyle.Bold);

            if (dataGridView.Columns["OrderId"] != null)
                dataGridView.Columns["OrderId"].Visible = false;
        }

        private void BtnAddOrder_Click(object sender, EventArgs e)
        {
            var form = new FormOrderEdit(null);
            form.FormClosed += (s, a) => LoadOrders();
            form.ShowDialog(this);
        }

        private void BtnEditOrder_Click(object sender, EventArgs e)
        {
            int id = GetSelectedOrderId();
            if (id == 0) { ShowNoSelection(); return; }
            var form = new FormOrderEdit(id);
            form.FormClosed += (s, a) => LoadOrders();
            form.ShowDialog(this);
        }

        private void BtnDeleteOrder_Click(object sender, EventArgs e)
        {
            int id = GetSelectedOrderId();
            if (id == 0) { ShowNoSelection(); return; }

            DialogResult confirm = MessageBox.Show(
                "Удалить выбранный заказ? Это действие необратимо.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    // Сначала удаляем позиции заказа
                    new SqlCommand($"DELETE FROM OrderItems WHERE OrderId = {id}", conn).ExecuteNonQuery();
                    new SqlCommand($"DELETE FROM Orders     WHERE OrderId = {id}", conn).ExecuteNonQuery();
                }
                MessageBox.Show("Заказ удалён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!CurrentUser.IsAdmin || e.RowIndex < 0) return;
            int id = GetSelectedOrderId();
            if (id == 0) return;
            var form = new FormOrderEdit(id);
            form.FormClosed += (s, a) => LoadOrders();
            form.ShowDialog(this);
        }

        private void BtnBack_Click(object sender, EventArgs e) => this.Close();

        private int GetSelectedOrderId()
        {
            if (dataGridView.SelectedRows.Count == 0) return 0;
            return Convert.ToInt32(dataGridView.SelectedRows[0].Cells["OrderId"].Value);
        }

        private void ShowNoSelection()
        {
            MessageBox.Show("Выберите заказ в таблице.", "Предупреждение",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
