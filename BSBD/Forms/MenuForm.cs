using BSBD.DatabaseWorker;
using BSBD.DatabaseWorker.UpdateDb;
using Microsoft.Data.SqlClient;
using System.Data;
using BSBD.DatabaseWorker.InsertDb;
using BSBD.Forms.Datebook;
using System.Windows.Forms;

namespace BSBD
{
    public partial class MenuForm : Form
    {
        private bool _accountsLoaded = false;
        private bool _operationsLoaded = false;

        public MenuForm()
        {
            InitializeComponent();
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            User.Login = AppSession.CurrentUser;
            UserName.Text = $"Пользователь: {User.Login}";

            LoadEvents();
            LoadGoals();
            LoadTasks();
        }

        private void UserName_Click(object sender, EventArgs e)
        {
            new UserInfoForm().Show();
        }

        // === КНОПКИ ДОБАВЛЕНИЯ ===

        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            using var form = new AddEventForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadEvents();
        }

        private void btnAddGoal_Click(object sender, EventArgs e)
        {
            using var form = new AddGoalForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadGoals();
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            using var form = new AddTaskForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadTasks();
        }

        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            using var form = new AddAccountForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadAccounts();
        }

        private void btnAddOperation_Click(object sender, EventArgs e)
        {
            using var form = new AddOperationForm();
            if (form.ShowDialog() == DialogResult.OK)
                LoadOperations();
        }

        // === ЗАГРУЗКА ДАННЫХ ===

        private void LoadEvents()
        {
            LoadDataFromFunction(dataGridViewEvents, "GetEventsByUser", new Dictionary<string, string>
            {
                ["EventID"] = "Id",
                ["Name"] = "Name",
                ["Date"] = "Date",
                ["Time"] = "Time",
                ["Location"] = "Location",
                ["Note"] = "Note"
            });
        }

        private void LoadGoals()
        {
            LoadDataFromFunction(dataGridViewGoals, "GetGoalsByUser", new Dictionary<string, string>
            {
                ["GoalID"] = "Id",
                ["Name"] = "Name",
                ["Deadline"] = "Deadline",
                ["Completeness"] = "Completeness",
                ["Note"] = "Note"
            });
        }

        private void LoadTasks()
        {
            LoadDataFromFunction(dataGridViewTasks, "GetTasksByUser", new Dictionary<string, string>
            {
                ["TaskID"] = "Id",
                ["GoalID"] = "GoalId",
                ["Name"] = "Name",
                ["Deadline"] = "Deadline",
                ["Completeness"] = "Completeness",
                ["Note"] = "Note"
            });
        }

        private void LoadAccounts()
        {
            try
            {
                LoadDataFromFunction(dataGridViewAccounts, "GetAccountsByUser", new Dictionary<string, string>
                {
                    ["AccountID"] = "Id",
                    ["Name"] = "Name",
                    ["Amount"] = "Amount",
                    ["Note"] = "Note"
                });
            }
            catch (SqlException ex) when (ex.Message.Contains("Запрещено разрешение") || ex.Number == 229)
            {
                // Очищаем таблицу
                dataGridViewAccounts.DataSource = null;
                dataGridViewAccounts.Rows.Clear();
                dataGridViewAccounts.Columns.Clear();

                // Показываем понятное сообщение
                MessageBox.Show(
                    "У вашего уровня аккаунта недостаточно прав для просмотра счетов.",
                    "Доступ запрещён",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                _accountsLoaded = false;
            }
            catch (Exception ex)
            {
                // Любая другая ошибка
                MessageBox.Show($"Ошибка загрузки счетов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _accountsLoaded = false;
            }
        }

        private void LoadOperations()
        {
            try
            {
                LoadDataFromFunction(dataGridViewOperations, "GetOperationsByUser", new Dictionary<string, string>
                {
                    ["OperationID"] = "Id",
                    ["AccountID"] = "AccountId",
                    ["Type"] = "Type",
                    ["Date"] = "Date",
                    ["Amount"] = "Amount",
                    ["Category"] = "Category",
                    ["Note"] = "Note"
                });
            }
            catch (SqlException ex) when (ex.Message.Contains("Запрещено разрешение") || ex.Number == 229)
            {
                dataGridViewOperations.DataSource = null;
                dataGridViewOperations.Rows.Clear();
                dataGridViewOperations.Columns.Clear();

                MessageBox.Show(
                    "У вашего уровня аккаунта недостаточно прав для просмотра операций.",
                    "Доступ запрещён",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                _operationsLoaded = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки операций: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                _operationsLoaded = false;
            }
        }

        // === УНИВЕРСАЛЬНЫЙ МЕТОД ЗАГРУЗКИ ===

        private void LoadDataFromFunction(DataGridView grid, string functionName, Dictionary<string, string> columnMappings)
        {
            const string queryTemplate = "SELECT * FROM dbo.{0}(@Login)";

            using var connection = new SqlConnection(AppSession.ConnectionString);
            using var command = new SqlCommand(string.Format(queryTemplate, functionName), connection);
            command.Parameters.Add("@Login", SqlDbType.NVarChar, 50).Value = User.Login;

            using var adapter = new SqlDataAdapter(command);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            foreach (var mapping in columnMappings)
            {
                if (dataTable.Columns.Contains(mapping.Key))
                    dataTable.Columns[mapping.Key].ColumnName = mapping.Value;
            }

            grid.DataSource = dataTable;
            ConfigureGrid(grid);
        }

        // === НАСТРОЙКА СЕТКИ ===

        private void ConfigureGrid(DataGridView grid)
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.Automatic;
                if (col.Name is "Date" or "Deadline")
                    col.DefaultCellStyle.Format = "dd.MM.yyyy";
            }

            SetColumnHeader(grid, "Id", "ID");
            SetColumnHeader(grid, "Name", "Название");
            SetColumnHeader(grid, "Date", "Дата");
            SetColumnHeader(grid, "Time", "Время");
            SetColumnHeader(grid, "Location", "Место");
            SetColumnHeader(grid, "Note", "Заметки");
            SetColumnHeader(grid, "Deadline", "Срок");
            SetColumnHeader(grid, "Completeness", "Завершенность");
            SetColumnHeader(grid, "Amount", "Сумма");
            SetColumnHeader(grid, "Type", "Тип");
            SetColumnHeader(grid, "Category", "Категория");
            SetColumnHeader(grid, "GoalId", "ID цели");
            SetColumnHeader(grid, "AccountId", "ID счёта");
        }

        private void SetColumnHeader(DataGridView grid, string columnName, string headerText)
        {
            if (grid.Columns[columnName] != null)
                grid.Columns[columnName].HeaderText = headerText;
        }

        // === ОБРАБОТЧИКИ РЕДАКТИРОВАНИЯ ===

        private void dataGridViewEvents_CellEndEdit(object sender, DataGridViewCellEventArgs e) =>
            HandleEventEdit(e);

        private void dataGridViewGoals_CellEndEdit(object sender, DataGridViewCellEventArgs e) =>
            HandleGoalEdit(e);

        private void dataGridViewTasks_CellEndEdit(object sender, DataGridViewCellEventArgs e) =>
            HandleTaskEdit(e);

        private void dataGridViewAccounts_CellEndEdit(object sender, DataGridViewCellEventArgs e) =>
            HandleAccountEdit(e);

        private void dataGridViewOperations_CellEndEdit(object sender, DataGridViewCellEventArgs e) =>
            HandleOperationEdit(e);

        // === ЧАСТНЫЕ МЕТОДЫ ОБРАБОТКИ ===

        private void HandleEventEdit(DataGridViewCellEventArgs e) =>
            HandleRowEdit(dataGridViewEvents, e, (id, col, val) =>
            {
                switch (col)
                {
                    case "Name": UpdateEvent.UpdateEventName(id, val); break;
                    case "Date": if (DateTime.TryParse(val, out var d)) UpdateEvent.UpdateEventDate(id, d); break;
                    case "Time": if (TimeSpan.TryParse(val, out var t)) UpdateEvent.UpdateEventTime(id, t); break;
                    case "Location": UpdateEvent.UpdateEventLocation(id, val); break;
                    case "Note": UpdateEvent.UpdateEventNote(id, val); break;
                }
            });

        private void HandleGoalEdit(DataGridViewCellEventArgs e) =>
            HandleRowEdit(dataGridViewGoals, e, (id, col, val) =>
            {
                switch (col)
                {
                    case "Name": UpdateGoal.UpdateGoalName(id, val); break;
                    case "Deadline": if (DateTime.TryParse(val, out var d)) UpdateGoal.UpdateGoalDeadline(id, d); break;
                    case "Completeness": UpdateGoal.UpdateGoalCompleteness(id, val); break;
                    case "Note": UpdateGoal.UpdateGoalNote(id, val); break;
                }
            });

        private void HandleTaskEdit(DataGridViewCellEventArgs e) =>
            HandleRowEdit(dataGridViewTasks, e, (id, col, val) =>
            {
                switch (col)
                {
                    case "Name": UpdateTask.UpdateTaskName(id, val); break;
                    case "Deadline": if (DateTime.TryParse(val, out var d)) UpdateTask.UpdateTaskDeadline(id, d); break;
                    case "Completeness": UpdateTask.UpdateTaskCompleteness(id, val); break;
                    case "Note": UpdateTask.UpdateTaskNote(id, val); break;
                }
            });

        private void HandleAccountEdit(DataGridViewCellEventArgs e) =>
            HandleRowEdit(dataGridViewAccounts, e, (id, col, val) =>
            {
                switch (col)
                {
                    case "Name": UpdateAccount.UpdateAccountName(id, val); break;
                    case "Amount": if (decimal.TryParse(val, out var a)) UpdateAccount.UpdateAccountAmount(id, a); break;
                    case "Note": UpdateAccount.UpdateAccountNote(id, val); break;
                }
            });

        private void HandleOperationEdit(DataGridViewCellEventArgs e) =>
            HandleRowEdit(dataGridViewOperations, e, (id, col, val) =>
            {
                switch (col)
                {
                    case "Type": UpdateOperation.UpdateOperationType(id, val); break;
                    case "Date": if (DateTime.TryParse(val, out var d)) UpdateOperation.UpdateOperationDate(id, d); break;
                    case "Amount": if (decimal.TryParse(val, out var a)) UpdateOperation.UpdateOperationAmount(id, a); break;
                    case "Category": UpdateOperation.UpdateOperationCategory(id, val); break;
                    case "Note": UpdateOperation.UpdateOperationNote(id, val); break;
                }
            });

        // === УНИВЕРСАЛЬНЫЙ ОБРАБОТЧИК РЕДАКТИРОВАНИЯ СТРОКИ ===

        private void HandleRowEdit(DataGridView grid, DataGridViewCellEventArgs e, Action<int, string, string> updater)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = grid.Rows[e.RowIndex];
            var column = grid.Columns[e.ColumnIndex];

            if (!int.TryParse(row.Cells["Id"]?.Value?.ToString(), out int id)) return;

            var newValue = row.Cells[e.ColumnIndex].Value?.ToString() ?? "";

            try
            {
                updater(id, column.Name, newValue);
                MessageBox.Show("Данные успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (grid == dataGridViewEvents) LoadEvents();
                else if (grid == dataGridViewGoals) LoadGoals();
                else if (grid == dataGridViewTasks) LoadTasks();
                else if (grid == dataGridViewAccounts) LoadAccounts();
                else if (grid == dataGridViewOperations) LoadOperations();
            }
        }
        private void DeleteRow(DataGridView grid, string procedureName, string idColumnName = "Id")
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = grid.SelectedRows[0];
            if (!int.TryParse(row.Cells[idColumnName]?.Value?.ToString(), out int id))
            {
                MessageBox.Show("Не удалось определить ID записи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить эту запись?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes) return;

            try
            {
                ExecuteDeleteProcedure(procedureName, id);

                MessageBox.Show("Запись успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Перезагружаем данные
                if (grid == dataGridViewEvents) LoadEvents();
                else if (grid == dataGridViewGoals) LoadGoals();
                else if (grid == dataGridViewTasks) LoadTasks();
                else if (grid == dataGridViewAccounts) LoadAccounts();
                else if (grid == dataGridViewOperations) LoadOperations();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExecuteDeleteProcedure(string procedureName, int id)
        {
            using var connection = new SqlConnection(AppSession.ConnectionString);
            using var command = new SqlCommand($"dbo.{procedureName}", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            connection.Open();
            command.ExecuteNonQuery();
        }
        private void btnDeleteEvent_Click(object sender, EventArgs e)
        {
            DeleteRow(dataGridViewEvents, "DeleteEvent");
        }

        private void btnDeleteGoal_Click(object sender, EventArgs e)
        {
            DeleteRow(dataGridViewGoals, "DeleteGoal");
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            DeleteRow(dataGridViewTasks, "DeleteTask");
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            DeleteRow(dataGridViewAccounts, "DeleteAccount");
        }

        private void btnDeleteOperation_Click(object sender, EventArgs e)
        {
            DeleteRow(dataGridViewOperations, "DeleteOperation");
        }

        private void tabControl_Selected(object sender, TabControlEventArgs e)
        {
            var tabPage = e.TabPage;

            if (tabPage.Name == "accountsPage" && !_accountsLoaded)
            {
                LoadAccounts();
                _accountsLoaded = true;
            }
            else if (tabPage.Name == "operationsPage" && !_operationsLoaded)
            {
                LoadOperations();
                _operationsLoaded = true;
            }
        }
    }
}