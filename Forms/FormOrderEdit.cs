using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using StroiMaterialy.Classes;

namespace StroiMaterialy.Forms
{
    public partial class FormOrderEdit : Form
    {
        private readonly int? _orderId;

        public FormOrderEdit(int? orderId)
        {
            _orderId = orderId;
            InitializeComponent();
            ApplyStyle();
            LoadPickupPoints();
            LoadStatuses();
            if (_orderId.HasValue) LoadOrderData(_orderId.Value);
        }

        private void ApplyStyle()
        {
            this.Text            = _orderId.HasValue ? "Редактирование заказа" : "Добавление заказа";
            this.BackColor       = AppStyle.PrimaryBackground;
            this.Font            = new Font(AppStyle.FontFamily, AppStyle.FontSize);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterParent;
        }

        private void LoadPickupPoints()
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = "SELECT PickupPointId, Address FROM PickupPoints ORDER BY Address";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                cmbPickupPoint.Items.Clear();
                while (reader.Read())
                    cmbPickupPoint.Items.Add(new ComboItem(
                        Convert.ToInt32(reader["PickupPointId"]), reader["Address"].ToString()));
                if (cmbPickupPoint.Items.Count > 0) cmbPickupPoint.SelectedIndex = 0;
            }
        }

        private void LoadStatuses()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Новый", "В обработке", "Доставляется", "Завершен", "Отменен" });
            cmbStatus.SelectedIndex = 0;
        }

        private void LoadOrderData(int id)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = "SELECT * FROM Orders WHERE OrderId = @Id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (!reader.Read()) return;

                dtpOrderDate.Value    = Convert.ToDateTime(reader["OrderDate"]);
                dtpDeliveryDate.Value = reader["DeliveryDate"] == DBNull.Value
                    ? DateTime.Today.AddDays(7)
                    : Convert.ToDateTime(reader["DeliveryDate"]);
                txtPickupCode.Text = reader["PickupCode"]?.ToString();
                cmbStatus.SelectedItem = reader["OrderStatus"].ToString();

                int pickupId = Convert.ToInt32(reader["PickupPointId"]);
                foreach (var item in cmbPickupPoint.Items)
                    if (item is ComboItem ci && ci.Id == pickupId)
                    { cmbPickupPoint.SelectedItem = item; break; }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbPickupPoint.SelectedItem == null)
            {
                MessageBox.Show("Выберите пункт выдачи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int pickupPointId = ((ComboItem)cmbPickupPoint.SelectedItem).Id;

            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    if (_orderId.HasValue)
                    {
                        string sql = @"
                            UPDATE Orders SET
                                OrderDate     = @OrderDate,
                                DeliveryDate  = @DeliveryDate,
                                PickupPointId = @PickupId,
                                PickupCode    = @Code,
                                OrderStatus   = @Status
                            WHERE OrderId = @Id";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@Id",          _orderId.Value);
                        cmd.Parameters.AddWithValue("@OrderDate",   dtpOrderDate.Value.Date);
                        cmd.Parameters.AddWithValue("@DeliveryDate",dtpDeliveryDate.Value.Date);
                        cmd.Parameters.AddWithValue("@PickupId",    pickupPointId);
                        cmd.Parameters.AddWithValue("@Code",        txtPickupCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@Status",      cmbStatus.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        // При добавлении нового заказа UserId = текущий пользователь
                        string sql = @"
                            INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, UserId, PickupCode, OrderStatus)
                            VALUES (@OrderDate, @DeliveryDate, @PickupId, @UserId, @Code, @Status)";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@OrderDate",    dtpOrderDate.Value.Date);
                        cmd.Parameters.AddWithValue("@DeliveryDate", dtpDeliveryDate.Value.Date);
                        cmd.Parameters.AddWithValue("@PickupId",     pickupPointId);
                        cmd.Parameters.AddWithValue("@UserId",       CurrentUser.UserId);
                        cmd.Parameters.AddWithValue("@Code",         txtPickupCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@Status",       cmbStatus.SelectedItem.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Заказ сохранён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e) => this.Close();
    }
}
