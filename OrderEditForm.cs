using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Shoes
{
    public partial class OrderEditForm : Form
    {
        private readonly SqlConnection sqlConnection;
        private readonly string editOrderId;
        private OrderState originalState;

        public OrderEditForm(SqlConnection conn, string orderId)
        {
            InitializeComponent();
            AppIcon.Apply(this);
            sqlConnection = conn;
            editOrderId = orderId;
            LoadComboBoxes();
            if (string.IsNullOrEmpty(editOrderId))
            {
                Text = "Книжный магазин — Добавление заказа";
                buttonDelete.Visible = false;
                using (var cmd = new SqlCommand("SELECT ISNULL(MAX(Code), 100) + 1 FROM Orders", sqlConnection))
                {
                    textBoxCode.Text = cmd.ExecuteScalar().ToString();
                }
            }
            else
            {
                Text = "Книжный магазин — Редактирование заказа";
                buttonDelete.Visible = true;
                LoadOrderData();
            }
        }

        private sealed class OrderState
        {
            public int Id;
            public DateTime OrderDate;
            public DateTime DeliveryDate;
            public int PickupPointId;
            public int UserId;
            public int Code;
            public int StatusId;
        }

        private void LoadComboBoxes()
        {
            FillCombo(comboBoxStatus, "SELECT id, [Name] FROM OrderStatus", "Name", "id");
            FillCombo(comboBoxAddress, "SELECT id, [Address] FROM PickupPoint", "Address", "id");
            FillCombo(comboBoxClient, "SELECT id, FullName FROM Users", "FullName", "id");
        }

        private void FillCombo(ComboBox cb, string query, string display, string value)
        {
            var dt = new DataTable();
            using (var adapter = new SqlDataAdapter(query, sqlConnection))
            {
                adapter.Fill(dt);
            }
            cb.DataSource = dt;
            cb.DisplayMember = display;
            cb.ValueMember = value;
        }

        private void LoadOrderData()
        {
            using (var cmd = new SqlCommand("SELECT * FROM Orders WHERE id=@id", sqlConnection))
            {
                cmd.Parameters.AddWithValue("@id", editOrderId);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        textBoxCode.Text = reader["Code"].ToString();
                        comboBoxStatus.SelectedValue = reader["StatusId"];
                        comboBoxAddress.SelectedValue = reader["PickupPointId"];
                        comboBoxClient.SelectedValue = reader["UserId"];
                        dateTimePickerOrderDate.Value = Convert.ToDateTime(reader["OrderDate"]);
                        dateTimePickerDeliveryDate.Value = Convert.ToDateTime(reader["DeliveryDate"]);
                    }
                }
            }

            originalState = CaptureOrderState(Convert.ToInt32(editOrderId));
        }

        private OrderState CaptureOrderState(int id)
        {
            using (var cmd = new SqlCommand("SELECT * FROM Orders WHERE id=@id", sqlConnection))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new OrderState
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                            DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]),
                            PickupPointId = Convert.ToInt32(reader["PickupPointId"]),
                            UserId = Convert.ToInt32(reader["UserId"]),
                            Code = Convert.ToInt32(reader["Code"]),
                            StatusId = Convert.ToInt32(reader["StatusId"])
                        };
                    }
                }
            }
            return null;
        }

        private void ApplyOrderState(OrderState state)
        {
            using (var cmd = new SqlCommand(
                "UPDATE Orders SET OrderDate=@oDate, DeliveryDate=@dDate, PickupPointId=@pickup, UserId=@user, Code=@code, StatusId=@status WHERE id=@id", sqlConnection))
            {
                AddOrderStateParameters(cmd, state);
                cmd.ExecuteNonQuery();
            }
        }

        private void InsertOrderState(OrderState state)
        {
            using (var on = new SqlCommand("SET IDENTITY_INSERT Orders ON", sqlConnection))
                on.ExecuteNonQuery();
            try
            {
                using (var cmd = new SqlCommand(
                    "INSERT INTO Orders (id, OrderDate, DeliveryDate, PickupPointId, UserId, Code, StatusId) " +
                    "VALUES (@id, @oDate, @dDate, @pickup, @user, @code, @status)", sqlConnection))
                {
                    AddOrderStateParameters(cmd, state);
                    cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                using (var off = new SqlCommand("SET IDENTITY_INSERT Orders OFF", sqlConnection))
                    off.ExecuteNonQuery();
            }
        }

        private static void AddOrderStateParameters(SqlCommand cmd, OrderState state)
        {
            cmd.Parameters.AddWithValue("@id", state.Id);
            cmd.Parameters.AddWithValue("@oDate", state.OrderDate.Date);
            cmd.Parameters.AddWithValue("@dDate", state.DeliveryDate.Date);
            cmd.Parameters.AddWithValue("@pickup", state.PickupPointId);
            cmd.Parameters.AddWithValue("@user", state.UserId);
            cmd.Parameters.AddWithValue("@code", state.Code);
            cmd.Parameters.AddWithValue("@status", state.StatusId);
        }

        private void RegisterInsert(OrderState state)
        {
            int id = state.Id;
            ActionHistory.Push(new HistoryEntry
            {
                Entity = "Заказ",
                EntityId = id,
                Description = "Добавление заказа (id " + id + ")",
                Undo = () =>
                {
                    using (var cmd = new SqlCommand("DELETE FROM Orders WHERE id=@id", sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                },
                Redo = () => InsertOrderState(state)
            });
        }

        private void RegisterUpdate(OrderState oldState, OrderState newState)
        {
            ActionHistory.Push(new HistoryEntry
            {
                Entity = "Заказ",
                EntityId = newState.Id,
                Description = "Изменение заказа (id " + newState.Id + ")",
                Undo = () => ApplyOrderState(oldState),
                Redo = () => ApplyOrderState(newState)
            });
        }

        private void RegisterDelete(OrderState oldState)
        {
            ActionHistory.Push(new HistoryEntry
            {
                Entity = "Заказ",
                EntityId = oldState.Id,
                Description = "Удаление заказа (id " + oldState.Id + ")",
                Undo = () => InsertOrderState(oldState),
                Redo = () =>
                {
                    using (var cmd = new SqlCommand("DELETE FROM Orders WHERE id=@id", sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@id", oldState.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
            });
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxCode.Text.Trim(), out int code) || code <= 0)
            {
                MessageBox.Show("Артикул (код) заказа должен быть положительным целым числом!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dateTimePickerDeliveryDate.Value.Date < dateTimePickerOrderDate.Value.Date)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (string.IsNullOrEmpty(editOrderId))
                {
                    int newId;
                    using (var cmd = new SqlCommand(
                        "INSERT INTO Orders (OrderDate, DeliveryDate, PickupPointId, UserId, Code, StatusId) " +
                        "VALUES (@oDate, @dDate, @pickup, @user, @code, @status); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);", sqlConnection))
                    {
                        AddOrderParameters(cmd, code);
                        newId = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    OrderState state = CaptureOrderState(newId);
                    RegisterInsert(state);
                    ActionJournal.Log(sqlConnection, AppSession.CurrentUser, "Добавление", "Заказ", newId, "Добавлен заказ (код " + code + ")");
                }
                else
                {
                    int id = Convert.ToInt32(editOrderId);
                    OrderState oldState = originalState ?? CaptureOrderState(id);

                    using (var cmd = new SqlCommand(
                        "UPDATE Orders SET OrderDate=@oDate, DeliveryDate=@dDate, PickupPointId=@pickup, " +
                        "UserId=@user, Code=@code, StatusId=@status WHERE id=@id", sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        AddOrderParameters(cmd, code);
                        cmd.ExecuteNonQuery();
                    }

                    OrderState newState = CaptureOrderState(id);
                    RegisterUpdate(oldState, newState);
                    ActionJournal.Log(sqlConnection, AppSession.CurrentUser, "Изменение", "Заказ", id, "Изменён заказ (код " + code + ")");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627)
            {
                MessageBox.Show("Заказ с таким артикулом (кодом) уже существует!", "Дубликат артикула", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddOrderParameters(SqlCommand cmd, int code)
        {
            cmd.Parameters.AddWithValue("@oDate", dateTimePickerOrderDate.Value.Date);
            cmd.Parameters.AddWithValue("@dDate", dateTimePickerDeliveryDate.Value.Date);
            cmd.Parameters.AddWithValue("@pickup", comboBoxAddress.SelectedValue);
            cmd.Parameters.AddWithValue("@user", comboBoxClient.SelectedValue);
            cmd.Parameters.AddWithValue("@code", code);
            cmd.Parameters.AddWithValue("@status", comboBoxStatus.SelectedValue);
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите удалить этот заказ? Это действие можно отменить в каталоге.", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(editOrderId);
            OrderState oldState = originalState ?? CaptureOrderState(id);

            try
            {
                using (var cmd = new SqlCommand("DELETE FROM Orders WHERE id=@id", sqlConnection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                RegisterDelete(oldState);
                ActionJournal.Log(sqlConnection, AppSession.CurrentUser, "Удаление", "Заказ", id, "Удалён заказ (id " + id + ")");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
