using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace Shoes
{
    public partial class ProductEditForm : Form
    {
        private const long MaxPhotoBytes = 500 * 1024;
        private const int PhotoWidth = 300;
        private const int PhotoHeight = 200;

        private readonly SqlConnection sqlConnection;
        private readonly string editProductId;
        private string currentPhotoName;
        private ProductState originalState;

        public ProductEditForm(SqlConnection conn, string id)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            sqlConnection = conn;
            editProductId = id;
            LoadComboBoxes();

            if (string.IsNullOrEmpty(editProductId))
            {
                Text = "Книжный магазин — Добавление позиции";
                labelId.Visible = false;
                buttonDelete.Visible = false;
                SetDefaultImage();
            }
            else
            {
                Text = "Книжный магазин — Редактирование позиции";
                labelId.Visible = true;
                labelId.Text = editProductId;
                buttonDelete.Visible = true;
                LoadProductData();
            }
        }

        private sealed class ProductState
        {
            public int Id;
            public string Sku;
            public string Name;
            public int CategoryId;
            public int ManufacturerId;
            public int SupplierId;
            public string Unit;
            public decimal Price;
            public int Discount;
            public int Stock;
            public string Description;
            public string Photo;
            public byte[] PhotoBytes;
        }

        private void LoadComboBoxes()
        {
            FillCombo(comboBoxCategory, "SELECT * FROM Category");
            FillCombo(comboBoxManufacturer, "SELECT * FROM Manufacturer");
            FillCombo(comboBoxSupplier, "SELECT * FROM Supplier");
        }

        private void FillCombo(ComboBox cb, string query)
        {
            var data = new DataTable();
            using (var adapter = new SqlDataAdapter(query, sqlConnection))
            {
                adapter.Fill(data);
            }
            cb.DataSource = data;
            cb.DisplayMember = "Name";
            cb.ValueMember = "id";
        }

        private void SetDefaultImage()
        {
            string defPath = Path.Combine(Application.StartupPath, "resources", "assets", "picture.png");
            if (File.Exists(defPath))
            {
                pictureBoxPhoto.Image = Image.FromFile(defPath);
            }
        }

        private void LoadProductData()
        {
            using (var cmd = new SqlCommand("SELECT * FROM Product WHERE id = @id", sqlConnection))
            {
                cmd.Parameters.AddWithValue("@id", editProductId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        textBoxName.Text = reader["Name"].ToString();
                        textBoxDescription.Text = reader["Description"].ToString();
                        textBoxPrice.Text = reader["Price"].ToString();
                        textBoxUnits.Text = reader["Unit"].ToString();
                        textBoxSku.Text = reader["SKU"].ToString();
                        comboBoxCategory.SelectedValue = reader["CategoryId"];
                        comboBoxManufacturer.SelectedValue = reader["ManufacturerId"];
                        comboBoxSupplier.SelectedValue = reader["SupplierId"];
                        numericUpDownDiscount.Value = Convert.ToInt32(reader["Discount"]);
                        numericUpDownStock.Value = Convert.ToInt32(reader["Stock"]);
                        currentPhotoName = reader["Photo"].ToString();
                    }
                }
            }

            originalState = CaptureProductState(Convert.ToInt32(editProductId));

            string imgPath = Path.Combine(Application.StartupPath, "resources", "img", currentPhotoName ?? "");
            if (!string.IsNullOrWhiteSpace(currentPhotoName) && File.Exists(imgPath))
                pictureBoxPhoto.Image = Image.FromFile(imgPath);
            else
                SetDefaultImage();
        }

        private ProductState CaptureProductState(int id)
        {
            ProductState state = null;
            using (var cmd = new SqlCommand("SELECT * FROM Product WHERE id = @id", sqlConnection))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        state = new ProductState
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Sku = reader["SKU"].ToString(),
                            Name = reader["Name"].ToString(),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            ManufacturerId = Convert.ToInt32(reader["ManufacturerId"]),
                            SupplierId = Convert.ToInt32(reader["SupplierId"]),
                            Unit = reader["Unit"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            Discount = Convert.ToInt32(reader["Discount"]),
                            Stock = Convert.ToInt32(reader["Stock"]),
                            Description = reader["Description"].ToString(),
                            Photo = reader["Photo"] == DBNull.Value ? null : reader["Photo"].ToString()
                        };
                    }
                }
            }

            if (state != null)
                state.PhotoBytes = PhotoStore.Read(state.Photo);

            return state;
        }

        private void ApplyProductState(ProductState state)
        {
            using (var cmd = new SqlCommand(
                "UPDATE Product SET SKU=@sku, [Name]=@name, CategoryId=@cat, ManufacturerId=@man, SupplierId=@sup, " +
                "Unit=@unit, Price=@price, Discount=@disc, Stock=@stock, [Description]=@desc, Photo=@photo WHERE id=@id", sqlConnection))
            {
                AddProductStateParameters(cmd, state);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertProductState(ProductState state)
        {
            using (var on = new SqlCommand("SET IDENTITY_INSERT Product ON", sqlConnection))
                on.ExecuteNonQuery();
            try
            {
                using (var cmd = new SqlCommand(
                    "INSERT INTO Product (id, SKU, [Name], CategoryId, ManufacturerId, SupplierId, Unit, Price, Discount, Stock, [Description], Photo) " +
                    "VALUES (@id, @sku, @name, @cat, @man, @sup, @unit, @price, @disc, @stock, @desc, @photo)", sqlConnection))
                {
                    AddProductStateParameters(cmd, state);
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                using (var off = new SqlCommand("SET IDENTITY_INSERT Product OFF", sqlConnection))
                    off.ExecuteNonQuery();
            }
        }

        private static void AddProductStateParameters(SqlCommand cmd, ProductState state)
        {
            cmd.Parameters.AddWithValue("@id", state.Id);
            cmd.Parameters.AddWithValue("@sku", state.Sku);
            cmd.Parameters.AddWithValue("@name", state.Name);
            cmd.Parameters.AddWithValue("@cat", state.CategoryId);
            cmd.Parameters.AddWithValue("@man", state.ManufacturerId);
            cmd.Parameters.AddWithValue("@sup", state.SupplierId);
            cmd.Parameters.AddWithValue("@unit", state.Unit);
            cmd.Parameters.AddWithValue("@price", state.Price);
            cmd.Parameters.AddWithValue("@disc", state.Discount);
            cmd.Parameters.AddWithValue("@stock", state.Stock);
            cmd.Parameters.AddWithValue("@desc", state.Description);
            cmd.Parameters.AddWithValue("@photo", string.IsNullOrWhiteSpace(state.Photo) ? (object)DBNull.Value : state.Photo);
        }

        private void RestorePhoto(ProductState target, ProductState other)
        {
            if (!string.IsNullOrWhiteSpace(target.Photo))
                PhotoStore.Write(target.Photo, target.PhotoBytes);
            else
                PhotoStore.Delete(other == null ? null : other.Photo);
        }

        private void RegisterInsert(ProductState state)
        {
            int id = state.Id;
            ActionHistory.Push(new HistoryEntry
            {
                Entity = "Товар",
                EntityId = id,
                Description = "Добавление товара (id " + id + ")",
                Undo = () =>
                {
                    using (var cmd = new SqlCommand("DELETE FROM Product WHERE id=@id", sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    PhotoStore.Delete(state.Photo);
                },
                Redo = () =>
                {
                    InsertProductState(state);
                    PhotoStore.Write(state.Photo, state.PhotoBytes);
                }
            });
        }

        private void RegisterUpdate(ProductState oldState, ProductState newState)
        {
            ActionHistory.Push(new HistoryEntry
            {
                Entity = "Товар",
                EntityId = newState.Id,
                Description = "Изменение товара (id " + newState.Id + ")",
                Undo = () =>
                {
                    ApplyProductState(oldState);
                    RestorePhoto(oldState, newState);
                },
                Redo = () =>
                {
                    ApplyProductState(newState);
                    RestorePhoto(newState, oldState);
                }
            });
        }

        private void RegisterDelete(ProductState oldState)
        {
            ActionHistory.Push(new HistoryEntry
            {
                Entity = "Товар",
                EntityId = oldState.Id,
                Description = "Удаление товара (id " + oldState.Id + ")",
                Undo = () =>
                {
                    InsertProductState(oldState);
                    PhotoStore.Write(oldState.Photo, oldState.PhotoBytes);
                },
                Redo = () =>
                {
                    using (var cmd = new SqlCommand("DELETE FROM Product WHERE id=@id", sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@id", oldState.Id);
                        cmd.ExecuteNonQuery();
                    }
                    PhotoStore.Delete(oldState.Photo);
                }
            });
        }

        private void buttonSelectPhoto_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Изображения (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var fileInfo = new FileInfo(dialog.FileName);
                    if (fileInfo.Length > MaxPhotoBytes)
                    {
                        MessageBox.Show("Размер файла изображения не должен превышать 500 КБ.", "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string filename = Path.GetFileNameWithoutExtension(dialog.FileName) + ".png";
                    string destinationDir = Path.Combine(Application.StartupPath, "resources", "img");
                    Directory.CreateDirectory(destinationDir);
                    string destinationFile = Path.Combine(destinationDir, filename);

                    try
                    {
                        using (var source = Image.FromFile(dialog.FileName))
                        using (var resized = new Bitmap(PhotoWidth, PhotoHeight))
                        {
                            using (var graphics = Graphics.FromImage(resized))
                            {
                                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                                graphics.SmoothingMode = SmoothingMode.HighQuality;
                                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                                graphics.DrawImage(source, 0, 0, PhotoWidth, PhotoHeight);
                            }
                            resized.Save(destinationFile, ImageFormat.Png);
                        }

                        if (!string.IsNullOrWhiteSpace(currentPhotoName) &&
                            !string.Equals(currentPhotoName, filename, StringComparison.OrdinalIgnoreCase))
                        {
                            TryDeletePhoto(currentPhotoName);
                        }

                        currentPhotoName = filename;
                        pictureBoxPhoto.Image = Image.FromFile(destinationFile);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Не удалось сохранить изображение: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void TryDeletePhoto(string filename)
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "resources", "img", filename);
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            string priceStr = textBoxPrice.Text.Replace('.', ',');
            if (!double.TryParse(priceStr, out double price) || price < 0)
            {
                MessageBox.Show("Цена должна быть положительной и не содержать дополнительных символов кроме цифр и запятой", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPrice.Clear();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxName.Text.Trim()))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrEmpty(editProductId))
                {
                    int newId;
                    using (var cmd = new SqlCommand(
                        "INSERT INTO Product (SKU, [Name], CategoryId, ManufacturerId, SupplierId, Unit, Price, Discount, Stock, [Description], Photo) " +
                        "VALUES (@sku, @name, @cat, @man, @sup, @unit, @price, @disc, @stock, @desc, @photo); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);", sqlConnection))
                    {
                        AddFormParameters(cmd, price);
                        newId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    ProductState state = CaptureProductState(newId);
                    RegisterInsert(state);
                    ActionJournal.Log(sqlConnection, AppSession.CurrentUser, "Добавление", "Товар", newId, "Добавлен товар: " + state.Name);
                }
                else
                {
                    int id = Convert.ToInt32(editProductId);
                    ProductState oldState = originalState ?? CaptureProductState(id);

                    using (var cmd = new SqlCommand(
                        "UPDATE Product SET SKU=@sku, [Name]=@name, CategoryId=@cat, ManufacturerId=@man, SupplierId=@sup, " +
                        "Unit=@unit, Price=@price, Discount=@disc, Stock=@stock, [Description]=@desc, Photo=@photo WHERE id=@id", sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        AddFormParameters(cmd, price);
                        cmd.ExecuteNonQuery();
                    }

                    ProductState newState = CaptureProductState(id);
                    RegisterUpdate(oldState, newState);
                    ActionJournal.Log(sqlConnection, AppSession.CurrentUser, "Изменение", "Товар", id, "Изменён товар: " + newState.Name);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ОШИБКА БД: " + ex.Message, "Ошибка записи", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddFormParameters(SqlCommand cmd, double price)
        {
            cmd.Parameters.AddWithValue("@sku", textBoxSku.Text);
            cmd.Parameters.AddWithValue("@name", textBoxName.Text);
            cmd.Parameters.AddWithValue("@cat", comboBoxCategory.SelectedValue);
            cmd.Parameters.AddWithValue("@man", comboBoxManufacturer.SelectedValue);
            cmd.Parameters.AddWithValue("@sup", comboBoxSupplier.SelectedValue);
            cmd.Parameters.AddWithValue("@unit", textBoxUnits.Text);
            cmd.Parameters.AddWithValue("@price", Math.Round(price, 2, MidpointRounding.AwayFromZero));
            cmd.Parameters.AddWithValue("@disc", Convert.ToInt32(numericUpDownDiscount.Value));
            cmd.Parameters.AddWithValue("@stock", Convert.ToInt32(numericUpDownStock.Value));
            cmd.Parameters.AddWithValue("@desc", textBoxDescription.Text);
            cmd.Parameters.AddWithValue("@photo", string.IsNullOrWhiteSpace(currentPhotoName) ? (object)DBNull.Value : currentPhotoName);
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите удалить этот товар? Это действие можно отменить в каталоге.", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(editProductId);
            ProductState oldState = originalState ?? CaptureProductState(id);

            try
            {
                using (var cmd = new SqlCommand("DELETE FROM Product WHERE id=@id", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                if (!string.IsNullOrWhiteSpace(currentPhotoName))
                {
                    TryDeletePhoto(currentPhotoName);
                }
                RegisterDelete(oldState);
                ActionJournal.Log(sqlConnection, AppSession.CurrentUser, "Удаление", "Товар", id, "Удалён товар: " + oldState.Name);
                MessageBox.Show("Товар был удален из БД (id: " + editProductId + ")", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Невозможно удалить товар, так как он присутствует в существующих заказах!", "Запрет удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
