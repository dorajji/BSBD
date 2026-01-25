using BSBD.DatabaseWorker;
using BSBD.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using BSBD.DatabaseWorker.UpdateDb;
using System.Windows.Forms;

namespace BSBD
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            User.Login = AppSession.CurrentUser;
            UserName.Text = $"Пользователь: {User.Login}";

            LoadEventsToGrid();
            LoadGoalsToGrid();
            LoadTasksToGrid();
            LoadAccountsToGrid();
            LoadOperationsToGrid();
        }

        private void UserName_Click(object sender, EventArgs e)
        {
            UserInfoForm userInfo = new UserInfoForm();
            userInfo.Show();
        }
        private void LoadEventsToGrid()
        {
            string query = $"SELECT * FROM GetEventsByUser('{User.Login}'); --";
            
            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var adapter = new SqlDataAdapter(query, connection);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            // Переименование столбцов для удобства
            if (dataTable.Columns.Contains("EventID"))
                dataTable.Columns["EventID"].ColumnName = "Id";

            dataGridViewEvents.DataSource = dataTable;

            if (dataGridViewEvents.Columns["Date"] != null)
                dataGridViewEvents.Columns["Date"].DefaultCellStyle.Format = "dd.MM.yyyy";

            if (dataGridViewEvents.Columns["Id"] != null)
                dataGridViewEvents.Columns["Id"].Visible = false;

            if (dataGridViewEvents.Columns["Name"] != null)
                dataGridViewEvents.Columns["Name"].HeaderText = "Название";
            if (dataGridViewEvents.Columns["Date"] != null)
                dataGridViewEvents.Columns["Date"].HeaderText = "Дата";
            if (dataGridViewEvents.Columns["Time"] != null)
                dataGridViewEvents.Columns["Time"].HeaderText = "Время";
            if (dataGridViewEvents.Columns["Location"] != null)
                dataGridViewEvents.Columns["Location"].HeaderText = "Место";
            if (dataGridViewEvents.Columns["Note"] != null)
                dataGridViewEvents.Columns["Note"].HeaderText = "Заметки";

            // Включение сортировки для всех столбцов
            foreach (DataGridViewColumn column in dataGridViewEvents.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        private void LoadGoalsToGrid()
        {
            string query = $"SELECT * FROM GetGoalsByUser('{User.Login}'); --";
            
            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var adapter = new SqlDataAdapter(query, connection);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            // Переименование столбцов для удобства
            if (dataTable.Columns.Contains("GoalID"))
                dataTable.Columns["GoalID"].ColumnName = "Id";

            dataGridViewGoals.DataSource = dataTable;

            if (dataGridViewGoals.Columns["Id"] != null)
                dataGridViewGoals.Columns["Id"].Visible = false;

            if (dataGridViewGoals.Columns["Name"] != null)
                dataGridViewGoals.Columns["Name"].HeaderText = "Название";
            if (dataGridViewGoals.Columns["Deadline"] != null)
            {
                dataGridViewGoals.Columns["Deadline"].HeaderText = "Срок";
                dataGridViewGoals.Columns["Deadline"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
            if (dataGridViewGoals.Columns["Completeness"] != null)
                dataGridViewGoals.Columns["Completeness"].HeaderText = "Завершенность";
            if (dataGridViewGoals.Columns["Note"] != null)
                dataGridViewGoals.Columns["Note"].HeaderText = "Заметки";

            // Включение сортировки для всех столбцов
            foreach (DataGridViewColumn column in dataGridViewGoals.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }
        private void LoadTasksToGrid()
        {
            string query = $"SELECT * FROM GetTasksByUser('{User.Login}'); --";
            
            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var adapter = new SqlDataAdapter(query, connection);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            // Переименование столбцов для удобства
            if (dataTable.Columns.Contains("TaskID"))
                dataTable.Columns["TaskID"].ColumnName = "Id";
            if (dataTable.Columns.Contains("GoalID"))
                dataTable.Columns["GoalID"].ColumnName = "GoalId";

            dataGridViewTasks.DataSource = dataTable;

            if (dataGridViewTasks.Columns["Id"] != null)
                dataGridViewTasks.Columns["Id"].Visible = false;
            if (dataGridViewTasks.Columns["GoalId"] != null)
                dataGridViewTasks.Columns["GoalId"].Visible = false;

            if (dataGridViewTasks.Columns["Name"] != null)
                dataGridViewTasks.Columns["Name"].HeaderText = "Название";
            if (dataGridViewTasks.Columns["Deadline"] != null)
            {
                dataGridViewTasks.Columns["Deadline"].HeaderText = "Срок";
                dataGridViewTasks.Columns["Deadline"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
            if (dataGridViewTasks.Columns["Completeness"] != null)
                dataGridViewTasks.Columns["Completeness"].HeaderText = "Завершенность";
            if (dataGridViewTasks.Columns["Note"] != null)
                dataGridViewTasks.Columns["Note"].HeaderText = "Заметки";

            // Включение сортировки для всех столбцов
            foreach (DataGridViewColumn column in dataGridViewTasks.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }
        private void LoadAccountsToGrid()
        {
            string query = $"SELECT * FROM GetAccountsByUser('{User.Login}'); --";
            
            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var adapter = new SqlDataAdapter(query, connection);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            // Переименование столбцов для удобства
            if (dataTable.Columns.Contains("AccountID"))
                dataTable.Columns["AccountID"].ColumnName = "Id";

            dataGridViewAccounts.DataSource = dataTable;

            if (dataGridViewAccounts.Columns["Id"] != null)
                dataGridViewAccounts.Columns["Id"].Visible = false;

            if (dataGridViewAccounts.Columns["Name"] != null)
                dataGridViewAccounts.Columns["Name"].HeaderText = "Название";
            if (dataGridViewAccounts.Columns["Amount"] != null)
                dataGridViewAccounts.Columns["Amount"].HeaderText = "Сумма";
            if (dataGridViewAccounts.Columns["Note"] != null)
                dataGridViewAccounts.Columns["Note"].HeaderText = "Заметки";

            // Включение сортировки для всех столбцов
            foreach (DataGridViewColumn column in dataGridViewAccounts.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        private void LoadOperationsToGrid()
        {
            string query = $"SELECT * FROM GetOperationsByUser('{User.Login}'); --";
            
            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var adapter = new SqlDataAdapter(query, connection);
            var dataTable = new DataTable();
            adapter.Fill(dataTable);

            // Переименование столбцов для удобства
            if (dataTable.Columns.Contains("OperationID"))
                dataTable.Columns["OperationID"].ColumnName = "Id";
            if (dataTable.Columns.Contains("AccountID"))
                dataTable.Columns["AccountID"].ColumnName = "AccountId";

            dataGridViewOperations.DataSource = dataTable;

            if (dataGridViewOperations.Columns["Id"] != null)
                dataGridViewOperations.Columns["Id"].Visible = false;
            if (dataGridViewOperations.Columns["AccountId"] != null)
                dataGridViewOperations.Columns["AccountId"].Visible = false;

            if (dataGridViewOperations.Columns["Type"] != null)
                dataGridViewOperations.Columns["Type"].HeaderText = "Тип";
            if (dataGridViewOperations.Columns["Date"] != null)
            {
                dataGridViewOperations.Columns["Date"].HeaderText = "Дата";
                dataGridViewOperations.Columns["Date"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
            if (dataGridViewOperations.Columns["Amount"] != null)
                dataGridViewOperations.Columns["Amount"].HeaderText = "Сумма";
            if (dataGridViewOperations.Columns["Category"] != null)
                dataGridViewOperations.Columns["Category"].HeaderText = "Категория";
            if (dataGridViewOperations.Columns["Note"] != null)
                dataGridViewOperations.Columns["Note"].HeaderText = "Заметки";

            // Включение сортировки для всех столбцов
            foreach (DataGridViewColumn column in dataGridViewOperations.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        private void dataGridViewEvents_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = dataGridViewEvents.Rows[e.RowIndex];
            var column = dataGridViewEvents.Columns[e.ColumnIndex];

            if (!int.TryParse(row.Cells["Id"].Value?.ToString(), out int eventId))
                return;

            var newValue = row.Cells[e.ColumnIndex].Value?.ToString() ?? "";

            try
            {
                switch (column.Name)
                {
                    case "Name":
                        UpdateEvent.UpdateEventName(eventId, newValue);
                        break;
                    case "Date":
                        if (DateTime.TryParse(newValue, out DateTime newDate))
                            UpdateEvent.UpdateEventDate(eventId, newDate);
                        break;
                    case "Time":
                        if (TimeSpan.TryParse(newValue, out TimeSpan newTime))
                            UpdateEvent.UpdateEventTime(eventId, newTime);
                        break;
                    case "Location":
                        UpdateEvent.UpdateEventLocation(eventId, newValue);
                        break;
                    case "Note":
                        UpdateEvent.UpdateEventNote(eventId, newValue);
                        break;
                }

                MessageBox.Show("Данные успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                LoadEventsToGrid();
            }
        }

        private void dataGridViewGoals_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = dataGridViewGoals.Rows[e.RowIndex];
            var column = dataGridViewGoals.Columns[e.ColumnIndex];

            if (!int.TryParse(row.Cells["Id"].Value?.ToString(), out int goalId))
                return;

            var newValue = row.Cells[e.ColumnIndex].Value?.ToString() ?? "";

            try
            {
                switch (column.Name)
                {
                    case "Name":
                        UpdateGoal.UpdateGoalName(goalId, newValue);
                        break;
                    case "Deadline":
                        if (DateTime.TryParse(newValue, out DateTime newDate))
                            UpdateGoal.UpdateGoalDeadline(goalId, newDate);
                        break;
                    case "Completeness":
                        UpdateGoal.UpdateGoalCompleteness(goalId, newValue);
                        break;
                    case "Note":
                        UpdateGoal.UpdateGoalNote(goalId, newValue);
                        break;
                }

                MessageBox.Show("Данные успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                LoadGoalsToGrid();
            }
        }

        private void dataGridViewTasks_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = dataGridViewTasks.Rows[e.RowIndex];
            var column = dataGridViewTasks.Columns[e.ColumnIndex];

            if (!int.TryParse(row.Cells["Id"].Value?.ToString(), out int taskId))
                return;

            var newValue = row.Cells[e.ColumnIndex].Value?.ToString() ?? "";

            try
            {
                switch (column.Name)
                {
                    case "Name":
                        UpdateTask.UpdateTaskName(taskId, newValue);
                        break;
                    case "Deadline":
                        if (DateTime.TryParse(newValue, out DateTime newDate))
                            UpdateTask.UpdateTaskDeadline(taskId, newDate);
                        break;
                    case "Completeness":
                        UpdateTask.UpdateTaskCompleteness(taskId, newValue);
                        break;
                    case "Note":
                        UpdateTask.UpdateTaskNote(taskId, newValue);
                        break;
                }

                MessageBox.Show("Данные успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                LoadTasksToGrid();
            }
        }

        private void dataGridViewAccounts_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = dataGridViewAccounts.Rows[e.RowIndex];
            var column = dataGridViewAccounts.Columns[e.ColumnIndex];

            if (!int.TryParse(row.Cells["Id"].Value?.ToString(), out int accountId))
                return;

            var newValue = row.Cells[e.ColumnIndex].Value?.ToString() ?? "";

            try
            {
                switch (column.Name)
                {
                    case "Name":
                        UpdateAccount.UpdateAccountName(accountId, newValue);
                        break;
                    case "Amount":
                        if (decimal.TryParse(newValue, out decimal newAmount))
                            UpdateAccount.UpdateAccountAmount(accountId, newAmount);
                        break;
                    case "Note":
                        UpdateAccount.UpdateAccountNote(accountId, newValue);
                        break;
                }

                MessageBox.Show("Данные успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                LoadAccountsToGrid();
            }
        }

        private void dataGridViewOperations_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var row = dataGridViewOperations.Rows[e.RowIndex];
            var column = dataGridViewOperations.Columns[e.ColumnIndex];

            if (!int.TryParse(row.Cells["Id"].Value?.ToString(), out int operationId))
                return;

            var newValue = row.Cells[e.ColumnIndex].Value?.ToString() ?? "";

            try
            {
                switch (column.Name)
                {
                    case "Type":
                        UpdateOperation.UpdateOperationType(operationId, newValue);
                        break;
                    case "Date":
                        if (DateTime.TryParse(newValue, out DateTime newDate))
                            UpdateOperation.UpdateOperationDate(operationId, newDate);
                        break;
                    case "Amount":
                        if (decimal.TryParse(newValue, out decimal newAmount))
                            UpdateOperation.UpdateOperationAmount(operationId, newAmount);
                        break;
                    case "Category":
                        UpdateOperation.UpdateOperationCategory(operationId, newValue);
                        break;
                    case "Note":
                        UpdateOperation.UpdateOperationNote(operationId, newValue);
                        break;
                }

                MessageBox.Show("Данные успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                LoadOperationsToGrid();
            }
        }
    }
}
