using BSBD.DatabaseWorker;
using BSBD.Models;
using Microsoft.Data.SqlClient;
using System.Data;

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
            var events = new List<Event>();

            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                events.Add(new Event
                {
                    Id = reader.GetInt32("EventID"),
                    Name = reader.GetString("Name"),
                    Date = reader.GetDateTime("Date").ToString("dd.MM.yyyy"),
                    Time = reader.IsDBNull("Time") ? string.Empty : reader.GetString("Time"),
                    Location = reader.IsDBNull("Time") ? string.Empty : reader.GetString("Location"),
                    Note = reader.IsDBNull("Time") ? string.Empty : reader.GetString("Note")
                });
            }

            dataGridViewEvents.DataSource = events;

            dataGridViewEvents.Columns["Id"].Visible = false;

            dataGridViewEvents.Columns["Name"].HeaderText = "Название";
            dataGridViewEvents.Columns["Date"].HeaderText = "Дата";
            dataGridViewEvents.Columns["Time"].HeaderText = "Время";
            dataGridViewEvents.Columns["Location"].HeaderText = "Место проведения";
            dataGridViewEvents.Columns["Note"].HeaderText = "Заметки";
        }

        private void LoadGoalsToGrid()
        {
            string query = $"SELECT * FROM GetGoalsByUser('{User.Login}'); --";
            var goals = new List<Goal>();

            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                goals.Add(new Goal
                {
                    Id = reader.GetInt32("GoalID"),
                    Name = reader.GetString("Name"),
                    Deadline = reader.GetDateTime("Deadline").ToString("dd.MM.yyyy"),
                    Completeness = reader.IsDBNull("Completeness") ? string.Empty : reader.GetString("Time"),
                    Note = reader.IsDBNull("Note") ? string.Empty : reader.GetString("Note")
                });
            }

            dataGridViewGoals.DataSource = goals;

            dataGridViewGoals.Columns["Id"].Visible = false;

            dataGridViewGoals.Columns["Name"].HeaderText = "Название";
            dataGridViewGoals.Columns["Deadline"].HeaderText = "Срок";
            dataGridViewGoals.Columns["Completeness"].HeaderText = "Завершенность";
            dataGridViewGoals.Columns["Note"].HeaderText = "Заметки";
        }
        private void LoadTasksToGrid()
        {
            string query = $"SELECT * FROM GetTasksByUser('{User.Login}'); --";
            var tasks = new List<Models.Task>();

            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                tasks.Add(new Models.Task
                {
                    Id = reader.GetInt32("TaskID"),
                    GoalId = reader.GetInt32("GoalID"),
                    Name = reader.GetString("Name"),
                    Deadline = reader.GetDateTime("Deadline").ToString("dd.MM.yyyy"),
                    Completeness = reader.IsDBNull("Completeness") ? string.Empty : reader.GetString("Time"),
                    Note = reader.IsDBNull("Note") ? string.Empty : reader.GetString("Note")
                });
            }

            dataGridViewTasks.DataSource = tasks;

            dataGridViewTasks.Columns["Id"].Visible = false;
            dataGridViewTasks.Columns["GoalId"].Visible = false;

            dataGridViewTasks.Columns["Name"].HeaderText = "Название";
            dataGridViewTasks.Columns["Deadline"].HeaderText = "Срок";
            dataGridViewTasks.Columns["Completeness"].HeaderText = "Завершенность";
            dataGridViewTasks.Columns["Note"].HeaderText = "Заметки";
        }
        private void LoadAccountsToGrid()
        {
            string query = $"SELECT * FROM GetAccountsByUser('{User.Login}'); --";
            var account = new List<Account>();

            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                account.Add(new Account
                {
                    Id = reader.GetInt32("AccountID"),
                    Name = reader.GetString("Name"),
                    Amount = reader.GetDecimal("Amount"),
                    Note = reader.IsDBNull("Note") ? string.Empty : reader.GetString("Note")
                });
            }

            dataGridViewAccounts.DataSource = account;

            dataGridViewAccounts.Columns["Id"].Visible = false;

            dataGridViewAccounts.Columns["Name"].HeaderText = "Название";
            dataGridViewAccounts.Columns["Amount"].HeaderText = "Сумма";
            dataGridViewAccounts.Columns["Note"].HeaderText = "Заметки";
        }
        private void LoadOperationsToGrid()
        {
            string query = $"SELECT * FROM GetOperationsByUser('{User.Login}'); --";
            var operation = new List<Operation>();

            using var connection = new SqlConnection(AppSession.ConnectionString);
            connection.Open();
            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                operation.Add(new Operation
                {
                    Id = reader.GetInt32("OperationID"),
                    AccountId = reader.GetInt32("AccountID"),
                    Type = reader.GetString("Type"),
                    Date = reader.GetDateTime("Date").ToString("dd.MM.yyyy"),
                    Amount = reader.GetDecimal("Amount"),
                    Category = reader.GetString("Category"),
                    Note = reader.IsDBNull("Note") ? string.Empty : reader.GetString("Note")
                });
            }

            dataGridViewOperations.DataSource = operation;

            dataGridViewOperations.Columns["Id"].Visible = false;

            dataGridViewOperations.Columns["Id"].Visible = false;
            dataGridViewOperations.Columns["AccountId"].Visible = false;

            dataGridViewOperations.Columns["Type"].HeaderText = "Тип";
            dataGridViewOperations.Columns["Date"].HeaderText = "Дата";
            dataGridViewOperations.Columns["Amount"].HeaderText = "Сумма";
            dataGridViewOperations.Columns["Category"].HeaderText = "Категория";
            dataGridViewOperations.Columns["Note"].HeaderText = "Заметки";
        }
    }
}
