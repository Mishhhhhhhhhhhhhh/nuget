using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using StroiMaterialy.Classes;

namespace StroiMaterialy.Forms
{
    /// <summary>
    /// Список товаров для Менеджера и Администратора.
    /// Поиск, фильтрация по производителю, сортировка — в реальном времени.
    /// Администратор: кнопки добавить / редактировать / удалить.
    /// </summary>
    public partial class FormProductsManager : Form
    {
        private DataTable _allProducts = new DataTable(); // кэш всех товаров
        private bool      _editFormOpen = false;           // блокировка второго окна редактирования

        public FormProductsManager()
        {
            InitializeComponent();
            ApplyStyle();
            LoadManufacturers();
            LoadProducts();
            ConfigureAccessByRole();
        }

        // ─── Стиль ───────────────────────────────────────────────────────────
        private void ApplyStyle()
        {
            this.Text        = "Список товаров — СтройМатериалы";
            this.BackColor   = AppStyle.PrimaryBackground;
            this.Font        = new Font(AppStyle.FontFamily, AppStyle.FontSize);
            this.WindowState = FormWindowState.Maximized;
            lblUserName.Text = CurrentUser.FullName;
        }

        // ─── Доступ по роли ──────────────────────────────────────────────────
        private void ConfigureAccessByRole()
        {
            btnAddProduct.Visible    = CurrentUser.IsAdmin;
            btnEditProduct.Visible   = CurrentUser.IsAdmin;
            btnDeleteProduct.Visible = CurrentUser.IsAdmin;
            btnOrders.Visible        = CurrentUser.CanViewOrders;
        }

        // ─── Загрузка производителей в фильтр ───────────────────────────────
        private void LoadManufacturers()
        {
            try
            {
                cmbManufacturer.Items.Clear();
                cmbManufacturer.Items.Add("Все производители");

                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    string query = "SELECT ManufacturerName FROM Manufacturers ORDER BY ManufacturerName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                        cmbManufacturer.Items.Add(reader["ManufacturerName"].ToString());
                }

                cmbManufacturer.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки производителей:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── Загрузка товаров ────────────────────────────────────────────────
        public void LoadProducts()
        {
            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    string query = @"
                        SELECT p.ProductId,
                               p.Article                AS [Артикул],
                               p.ProductName            AS [Наименование],
                               c.CategoryName           AS [Категория],
                               p.Price                  AS [Цена],
                               p.Discount               AS [Скидка %],
                               CAST(p.Price * (1.0 - p.Discount / 100.0) AS DECIMAL(10,2))
                                                        AS [Цена со скидкой],
                               m.ManufacturerName       AS [Производитель],
                               s.SupplierName           AS [Поставщик],
                               p.StockQuantity          AS [Кол-во на складе],
                               p.Unit                   AS [Ед. изм.],
                               p.Description            AS [Описание],
                               p.PhotoPath              AS [Фото]
                        FROM Products p
                        JOIN Categories    c ON p.CategoryId     = c.CategoryId
                        JOIN Manufacturers m ON p.ManufacturerId = m.ManufacturerId
                        JOIN Suppliers     s ON p.SupplierId     = s.SupplierId
                        ORDER BY p.ProductName";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    _allProducts = new DataTable();
                    adapter.Fill(_allProducts);
                }

                ApplyFilterAndSearch();
                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── Фильтр + поиск + сортировка (реальное время) ───────────────────
        private void ApplyFilterAndSearch()
        {
            string search       = txtSearch.Text.Trim().ToLower();
            string manufacturer = cmbManufacturer.SelectedItem?.ToString();
            string sortColumn   = GetSortColumn();
            string sortDir      = cmbSortDir.SelectedItem?.ToString() == "По убыванию" ? "DESC" : "ASC";

            DataView view = new DataView(_allProducts);

            // Фильтр по производителю
            string filter = "";
            if (manufacturer != null && manufacturer != "Все производители")
                filter = $"[Производитель] = '{manufacturer.Replace("'", "''")}'";

            // Поиск по всем текстовым полям
            if (!string.IsNullOrEmpty(search))
            {
                string searchFilter = $@"
                    CONVERT([Артикул], 'System.String')     LIKE '%{search}%' OR
                    CONVERT([Наименование], 'System.String') LIKE '%{search}%' OR
                    CONVERT([Категория], 'System.String')   LIKE '%{search}%' OR
                    CONVERT([Производитель], 'System.String') LIKE '%{search}%' OR
                    CONVERT([Поставщик], 'System.String')   LIKE '%{search}%' OR
                    CONVERT([Описание], 'System.String')    LIKE '%{search}%'";

                filter = string.IsNullOrEmpty(filter)
                    ? searchFilter
                    : $"({filter}) AND ({searchFilter})";
            }

            view.RowFilter = filter;

            // Сортировка
            if (!string.IsNullOrEmpty(sortColumn))
                view.Sort = $"[{sortColumn}] {sortDir}";

            dataGridView.DataSource = view;
            ColorizeRows();
        }

        private string GetSortColumn()
        {
            switch (cmbSort.SelectedItem?.ToString())
            {
                case "Цена":              return "Цена";
                case "Скидка":            return "Скидка %";
                case "Кол-во на складе":  return "Кол-во на складе";
                default:                  return "";
            }
        }

        // ─── Обработчики фильтра/поиска/сортировки ─────────────────────────
        private void TxtSearch_TextChanged(object sender, EventArgs e)          => ApplyFilterAndSearch();
        private void CmbManufacturer_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilterAndSearch();
        private void CmbSort_SelectedIndexChanged(object sender, EventArgs e)   => ApplyFilterAndSearch();
        private void CmbSortDir_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilterAndSearch();

        // ─── Настройка грида ─────────────────────────────────────────────────
        private void ConfigureGrid()
        {
            dataGridView.ReadOnly                  = true;
            dataGridView.AllowUserToAddRows        = false;
            dataGridView.AllowUserToDeleteRows     = false;
            dataGridView.AutoSizeColumnsMode       = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode             = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.RowHeadersVisible         = false;
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = AppStyle.SecondaryBackground;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font      =
                new Font(AppStyle.FontFamily, AppStyle.FontSize, FontStyle.Bold);

            if (dataGridView.Columns["ProductId"] != null)
                dataGridView.Columns["ProductId"].Visible = false;
            if (dataGridView.Columns["Фото"] != null)
                dataGridView.Columns["Фото"].Visible = false;
        }

        // ─── Подсветка строк ─────────────────────────────────────────────────
        private void ColorizeRows()
        {
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                if (row.IsNewRow) continue;
                int stock    = Convert.ToInt32(row.Cells["Кол-во на складе"].Value);
                int discount = Convert.ToInt32(row.Cells["Скидка %"].Value);

                if (stock == 0)
                    row.DefaultCellStyle.BackColor = AppStyle.OutOfStockColor;
                else if (discount > 12)
                    row.DefaultCellStyle.BackColor = AppStyle.DiscountHighlight;
                else
                    row.DefaultCellStyle.BackColor = AppStyle.PrimaryBackground;
            }
        }

        // ─── Выбор строки — показать фото ────────────────────────────────────
        private void DataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0) return;
            DataGridViewRow row = dataGridView.SelectedRows[0];
            string photoPath = row.Cells["Фото"]?.Value?.ToString();

            string fullPath = string.IsNullOrEmpty(photoPath)
                ? Path.Combine(Application.StartupPath, "Resources", "picture.png")
                : Path.Combine(Application.StartupPath, "Resources", "images", photoPath);

            try
            {
                picProduct.Image = File.Exists(fullPath)
                    ? Image.FromFile(fullPath)
                    : Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "picture.png"));
            }
            catch { picProduct.Image = null; }
        }

        // ─── Двойной клик — редактировать (только admin) ─────────────────────
        private void DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!CurrentUser.IsAdmin || e.RowIndex < 0) return;
            OpenEditForm(GetSelectedProductId());
        }

        // ─── Кнопка "Добавить товар" ─────────────────────────────────────────
        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            if (_editFormOpen)
            {
                MessageBox.Show("Уже открыто окно редактирования. Закройте его перед добавлением.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenEditForm(null);
        }

        // ─── Кнопка "Редактировать" ───────────────────────────────────────────
        private void BtnEditProduct_Click(object sender, EventArgs e)
        {
            int id = GetSelectedProductId();
            if (id == 0) { ShowNoSelectionWarning(); return; }
            OpenEditForm(id);
        }

        // ─── Кнопка "Удалить" ────────────────────────────────────────────────
        private void BtnDeleteProduct_Click(object sender, EventArgs e)
        {
            int id = GetSelectedProductId();
            if (id == 0) { ShowNoSelectionWarning(); return; }

            // Предупреждение перед удалением
            DialogResult confirm = MessageBox.Show(
                "Вы уверены, что хотите удалить выбранный товар?\nЭто действие необратимо.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    // Проверка: товар в заказах
                    string checkSql = "SELECT COUNT(*) FROM OrderItems WHERE ProductId = @Id";
                    SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@Id", id);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show(
                            "Невозможно удалить товар, так как он присутствует в заказах.\n" +
                            "Сначала удалите связанные заказы.",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Удаление фото
                    string photoSql = "SELECT PhotoPath FROM Products WHERE ProductId = @Id";
                    SqlCommand photoCmd = new SqlCommand(photoSql, conn);
                    photoCmd.Parameters.AddWithValue("@Id", id);
                    string photoPath = photoCmd.ExecuteScalar()?.ToString();
                    if (!string.IsNullOrEmpty(photoPath))
                    {
                        string fullPath = Path.Combine(Application.StartupPath, "Resources", "images", photoPath);
                        if (File.Exists(fullPath)) File.Delete(fullPath);
                    }

                    // Удаление записи
                    string deleteSql = "DELETE FROM Products WHERE ProductId = @Id";
                    SqlCommand deleteCmd = new SqlCommand(deleteSql, conn);
                    deleteCmd.Parameters.AddWithValue("@Id", id);
                    deleteCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Товар успешно удалён.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── Кнопка "Заказы" ─────────────────────────────────────────────────
        private void BtnOrders_Click(object sender, EventArgs e)
        {
            var form = new FormOrders();
            form.ShowDialog(this);
        }

        // ─── Кнопка "Выйти" ──────────────────────────────────────────────────
        private void BtnLogout_Click(object sender, EventArgs e) => this.Close();

        // ─── Вспомогательные ─────────────────────────────────────────────────
        private int GetSelectedProductId()
        {
            if (dataGridView.SelectedRows.Count == 0) return 0;
            return Convert.ToInt32(dataGridView.SelectedRows[0].Cells["ProductId"].Value);
        }

        private void ShowNoSelectionWarning()
        {
            MessageBox.Show("Выберите товар в таблице.", "Предупреждение",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void OpenEditForm(int? productId)
        {
            _editFormOpen = true;
            var form = new FormProductEdit(productId);
            form.FormClosed += (s, args) =>
            {
                _editFormOpen = false;
                LoadProducts(); // обновить список после закрытия
            };
            form.ShowDialog(this);
        }
    }
}
