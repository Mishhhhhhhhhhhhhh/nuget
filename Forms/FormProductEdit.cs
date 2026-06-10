using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using StroiMaterialy.Classes;

namespace StroiMaterialy.Forms
{
    /// <summary>
    /// Форма добавления и редактирования товара.
    /// productId == null — режим добавления, иначе — редактирование.
    /// </summary>
    public partial class FormProductEdit : Form
    {
        private readonly int? _productId;
        private string _currentPhotoPath = null; // путь к текущему фото в БД

        public FormProductEdit(int? productId)
        {
            _productId = productId;
            InitializeComponent();
            ApplyStyle();
            LoadDropdowns();

            if (_productId.HasValue)
                LoadProductData(_productId.Value);
            else
                GenerateNextArticle();
        }

        private void ApplyStyle()
        {
            this.Text            = _productId.HasValue ? "Редактирование товара" : "Добавление товара";
            this.BackColor       = AppStyle.PrimaryBackground;
            this.Font            = new Font(AppStyle.FontFamily, AppStyle.FontSize);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterParent;

            // ID отображается только при редактировании
            lblIdValue.Visible = _productId.HasValue;
            lblIdCaption.Visible = _productId.HasValue;
        }

        // ─── Загрузка выпадающих списков ────────────────────────────────────
        private void LoadDropdowns()
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                FillCombo(conn, cmbCategory,     "SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName",
                    "CategoryId", "CategoryName");
                FillCombo(conn, cmbManufacturer, "SELECT ManufacturerId, ManufacturerName FROM Manufacturers ORDER BY ManufacturerName",
                    "ManufacturerId", "ManufacturerName");
            }
        }

        private void FillCombo(SqlConnection conn, ComboBox cmb, string sql, string valueField, string displayField)
        {
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            cmb.Items.Clear();
            while (reader.Read())
                cmb.Items.Add(new ComboItem(Convert.ToInt32(reader[valueField]), reader[displayField].ToString()));
            reader.Close();
            if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
        }

        // ─── Загрузка данных для редактирования ─────────────────────────────
        private void LoadProductData(int id)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string query = "SELECT * FROM Products WHERE ProductId = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read()) return;

                lblIdValue.Text     = id.ToString();
                txtArticle.Text     = reader["Article"].ToString();
                txtProductName.Text = reader["ProductName"].ToString();
                txtUnit.Text        = reader["Unit"].ToString();
                txtPrice.Text       = reader["Price"].ToString();
                txtDiscount.Text    = reader["Discount"].ToString();
                txtStock.Text       = reader["StockQuantity"].ToString();
                txtDescription.Text = reader["Description"].ToString();
                _currentPhotoPath   = reader["PhotoPath"]?.ToString();

                SelectComboById(cmbCategory,     Convert.ToInt32(reader["CategoryId"]));
                SelectComboById(cmbManufacturer, Convert.ToInt32(reader["ManufacturerId"]));
                reader.Close();

                // Показать текущее фото
                ShowPhoto(_currentPhotoPath);
            }
        }

        // ─── Авто-артикул при добавлении ────────────────────────────────────
        private void GenerateNextArticle()
        {
            // При добавлении артикул вводится вручную; ID вычисляется автоматически
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = "SELECT ISNULL(MAX(ProductId), 0) + 1 FROM Products";
                SqlCommand cmd = new SqlCommand(sql, conn);
                lblIdValue.Text = cmd.ExecuteScalar().ToString();
            }
        }

        // ─── Кнопка "Выбрать фото" ───────────────────────────────────────────
        private void BtnChoosePhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
                dlg.Title  = "Выберите фото товара";
                if (dlg.ShowDialog() != DialogResult.OK) return;

                // Ресайз 300x200 и сохранение
                string destDir  = Path.Combine(Application.StartupPath, "Resources", "images");
                Directory.CreateDirectory(destDir);
                string fileName = Path.GetFileName(dlg.FileName);
                string destPath = Path.Combine(destDir, fileName);

                using (Image orig = Image.FromFile(dlg.FileName))
                using (Bitmap resized = new Bitmap(orig, new Size(300, 200)))
                    resized.Save(destPath);

                // Удалить старое фото (если редактирование)
                if (!string.IsNullOrEmpty(_currentPhotoPath))
                {
                    string oldPath = Path.Combine(destDir, _currentPhotoPath);
                    if (File.Exists(oldPath) && oldPath != destPath)
                        File.Delete(oldPath);
                }

                _currentPhotoPath = fileName;
                ShowPhoto(fileName);
            }
        }

        private void ShowPhoto(string photoName)
        {
            string dir = Path.Combine(Application.StartupPath, "Resources", "images");
            string path = string.IsNullOrEmpty(photoName)
                ? Path.Combine(Application.StartupPath, "Resources", "picture.png")
                : Path.Combine(dir, photoName);

            try { picPreview.Image = File.Exists(path) ? Image.FromFile(path) : null; }
            catch { picPreview.Image = null; }
        }

        // ─── Кнопка "Сохранить" ──────────────────────────────────────────────
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = DbConnection.GetConnection())
                {
                    int    categoryId     = ((ComboItem)cmbCategory.SelectedItem).Id;
                    int    manufacturerId = ((ComboItem)cmbManufacturer.SelectedItem).Id;
                    decimal price         = decimal.Parse(txtPrice.Text);
                    int    discount       = int.Parse(txtDiscount.Text);
                    int    stock          = int.Parse(txtStock.Text);

                    if (_productId.HasValue)
                    {
                        // ОБНОВЛЕНИЕ
                        string sql = @"
                            UPDATE Products SET
                                Article        = @Article,
                                ProductName    = @Name,
                                Unit           = @Unit,
                                Price          = @Price,
                                CategoryId     = @CatId,
                                ManufacturerId = @MfgId,
                                Discount       = @Discount,
                                StockQuantity  = @Stock,
                                Description    = @Desc,
                                PhotoPath      = @Photo
                            WHERE ProductId = @Id";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@Id",       _productId.Value);
                        cmd.Parameters.AddWithValue("@Article",  txtArticle.Text.Trim());
                        cmd.Parameters.AddWithValue("@Name",     txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Unit",     txtUnit.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price",    price);
                        cmd.Parameters.AddWithValue("@CatId",    categoryId);
                        cmd.Parameters.AddWithValue("@MfgId",    manufacturerId);
                        cmd.Parameters.AddWithValue("@Discount", discount);
                        cmd.Parameters.AddWithValue("@Stock",    stock);
                        cmd.Parameters.AddWithValue("@Desc",     (object)txtDescription.Text.Trim() ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Photo",    (object)_currentPhotoPath ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        // ДОБАВЛЕНИЕ
                        string sql = @"
                            INSERT INTO Products
                                (Article, ProductName, Unit, Price, CategoryId, ManufacturerId,
                                 Discount, StockQuantity, Description, PhotoPath, SupplierId)
                            VALUES
                                (@Article, @Name, @Unit, @Price, @CatId, @MfgId,
                                 @Discount, @Stock, @Desc, @Photo,
                                 (SELECT TOP 1 SupplierId FROM Suppliers))";
                        // Примечание: поставщик — добавь отдельный ComboBox если нужно
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@Article",  txtArticle.Text.Trim());
                        cmd.Parameters.AddWithValue("@Name",     txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Unit",     txtUnit.Text.Trim());
                        cmd.Parameters.AddWithValue("@Price",    price);
                        cmd.Parameters.AddWithValue("@CatId",    categoryId);
                        cmd.Parameters.AddWithValue("@MfgId",    manufacturerId);
                        cmd.Parameters.AddWithValue("@Discount", discount);
                        cmd.Parameters.AddWithValue("@Stock",    stock);
                        cmd.Parameters.AddWithValue("@Desc",     (object)txtDescription.Text.Trim() ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Photo",    (object)_currentPhotoPath ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Данные успешно сохранены.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─── Валидация ───────────────────────────────────────────────────────
        private bool ValidateInput()
        {
            string errors = "";

            if (string.IsNullOrWhiteSpace(txtArticle.Text))     errors += "• Введите артикул.\n";
            if (string.IsNullOrWhiteSpace(txtProductName.Text)) errors += "• Введите наименование.\n";
            if (string.IsNullOrWhiteSpace(txtUnit.Text))        errors += "• Введите единицу измерения.\n";
            if (string.IsNullOrWhiteSpace(txtPrice.Text))       errors += "• Введите цену.\n";

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
                errors += "• Цена должна быть числом ≥ 0.\n";
            if (!int.TryParse(txtDiscount.Text, out int discount) || discount < 0 || discount > 100)
                errors += "• Скидка: число от 0 до 100.\n";
            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
                errors += "• Количество на складе: число ≥ 0.\n";

            if (!string.IsNullOrEmpty(errors))
            {
                MessageBox.Show("Исправьте ошибки:\n\n" + errors,
                    "Ошибки ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnCancel_Click(object sender, EventArgs e) => this.Close();

        // ─── Вспомогательный класс для ComboBox ─────────────────────────────
        private void SelectComboById(ComboBox cmb, int id)
        {
            foreach (var item in cmb.Items)
                if (item is ComboItem ci && ci.Id == id)
                { cmb.SelectedItem = item; return; }
        }
    }

    /// <summary>Элемент выпадающего списка с ID и отображаемым текстом.</summary>
    public class ComboItem
    {
        public int    Id   { get; }
        public string Name { get; }
        public ComboItem(int id, string name) { Id = id; Name = name; }
        public override string ToString() => Name;
    }
}
