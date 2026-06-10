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
    /// Список товаров для Гостя и Авторизированного клиента.
    /// Только просмотр — без поиска, фильтрации, сортировки.
    /// </summary>
    public partial class FormProducts : Form
    {
        public FormProducts()
        {
            InitializeComponent();
            ApplyStyle();
            LoadProducts();
        }

        private void ApplyStyle()
        {
            this.Text      = "Список товаров — СтройМатериалы";
            this.BackColor = AppStyle.PrimaryBackground;
            this.Font      = new Font(AppStyle.FontFamily, AppStyle.FontSize);
            this.WindowState = FormWindowState.Maximized;

            // Показываем имя пользователя в правом верхнем углу
            lblUserName.Text = CurrentUser.FullName;
        }

        // ─── Загрузка товаров из БД ──────────────────────────────────────────
        private void LoadProducts()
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
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView.DataSource = table;
                    ConfigureGrid();
                    ColorizeRows();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── Настройка внешнего вида таблицы ────────────────────────────────
        private void ConfigureGrid()
        {
            dataGridView.ReadOnly                  = true;
            dataGridView.AllowUserToAddRows        = false;
            dataGridView.AllowUserToDeleteRows     = false;
            dataGridView.AutoSizeColumnsMode       = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode             = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.RowHeadersVisible         = false;
            dataGridView.EnableHeadersVisualStyles = false;

            // Стиль шапки
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = AppStyle.SecondaryBackground;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font      =
                new Font(AppStyle.FontFamily, AppStyle.FontSize, FontStyle.Bold);

            // Скрыть служебные колонки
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

        // ─── Клик по строке — показать фото ─────────────────────────────────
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
            catch
            {
                picProduct.Image = null;
            }
        }

        // ─── Кнопка "Выйти" ─────────────────────────────────────────────────
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            this.Close(); // FormClosed в FormLogin откроет логин снова
        }
    }
}
