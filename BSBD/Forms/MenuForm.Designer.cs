namespace BSBD
{
    partial class MenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            UserName = new Label();
            tabControl = new TabControl();
            eventsPage = new TabPage();
            btnDeleteEvent = new Button();
            btnAddEvent = new Button();
            dataGridViewEvents = new DataGridView();
            goalsPage = new TabPage();
            btnDeleteGoal = new Button();
            btnAddGoal = new Button();
            dataGridViewGoals = new DataGridView();
            tasksPage = new TabPage();
            btnDeleteTask = new Button();
            btnAddTask = new Button();
            dataGridViewTasks = new DataGridView();
            accountsPage = new TabPage();
            btnDeleteAccount = new Button();
            btnAddAccount = new Button();
            dataGridViewAccounts = new DataGridView();
            operationsPage = new TabPage();
            btnDeleteOperation = new Button();
            btnAddOperation = new Button();
            dataGridViewOperations = new DataGridView();
            tabControl.SuspendLayout();
            eventsPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEvents).BeginInit();
            goalsPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGoals).BeginInit();
            tasksPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTasks).BeginInit();
            accountsPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAccounts).BeginInit();
            operationsPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOperations).BeginInit();
            SuspendLayout();
            // 
            // UserName
            // 
            UserName.AutoSize = true;
            UserName.Cursor = Cursors.Hand;
            UserName.Font = new Font("Segoe UI", 10F);
            UserName.Location = new Point(12, 9);
            UserName.Name = "UserName";
            UserName.Size = new Size(90, 23);
            UserName.TabIndex = 0;
            UserName.Text = "UserName";
            UserName.Click += UserName_Click;
            // 
            // tabControl
            // 
            tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl.Controls.Add(eventsPage);
            tabControl.Controls.Add(goalsPage);
            tabControl.Controls.Add(tasksPage);
            tabControl.Controls.Add(accountsPage);
            tabControl.Controls.Add(operationsPage);
            tabControl.Font = new Font("Segoe UI", 10.2F);
            tabControl.Location = new Point(1, 35);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(828, 471);
            tabControl.TabIndex = 6;
            tabControl.Selected += tabControl_Selected;
            // 
            // eventsPage
            // 
            eventsPage.Controls.Add(btnDeleteEvent);
            eventsPage.Controls.Add(btnAddEvent);
            eventsPage.Controls.Add(dataGridViewEvents);
            eventsPage.Font = new Font("Segoe UI", 9F);
            eventsPage.Location = new Point(4, 32);
            eventsPage.Name = "eventsPage";
            eventsPage.Padding = new Padding(3);
            eventsPage.Size = new Size(820, 435);
            eventsPage.TabIndex = 0;
            eventsPage.Text = "События";
            // 
            // btnDeleteEvent
            // 
            btnDeleteEvent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteEvent.Location = new Point(586, 6);
            btnDeleteEvent.Name = "btnDeleteEvent";
            btnDeleteEvent.Size = new Size(111, 29);
            btnDeleteEvent.TabIndex = 1;
            btnDeleteEvent.Text = "Удалить";
            btnDeleteEvent.UseVisualStyleBackColor = true;
            btnDeleteEvent.Click += btnDeleteEvent_Click;
            // 
            // btnAddEvent
            // 
            btnAddEvent.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddEvent.Location = new Point(703, 6);
            btnAddEvent.Name = "btnAddEvent";
            btnAddEvent.Size = new Size(111, 29);
            btnAddEvent.TabIndex = 1;
            btnAddEvent.Text = "Добавить";
            btnAddEvent.UseVisualStyleBackColor = true;
            btnAddEvent.Click += btnAddEvent_Click;
            // 
            // dataGridViewEvents
            // 
            dataGridViewEvents.AllowUserToAddRows = false;
            dataGridViewEvents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewEvents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEvents.Location = new Point(7, 42);
            dataGridViewEvents.Name = "dataGridViewEvents";
            dataGridViewEvents.RowHeadersWidth = 51;
            dataGridViewEvents.Size = new Size(806, 387);
            dataGridViewEvents.TabIndex = 0;
            dataGridViewEvents.CellEndEdit += dataGridViewEvents_CellEndEdit;
            // 
            // goalsPage
            // 
            goalsPage.Controls.Add(btnDeleteGoal);
            goalsPage.Controls.Add(btnAddGoal);
            goalsPage.Controls.Add(dataGridViewGoals);
            goalsPage.Font = new Font("Segoe UI", 9F);
            goalsPage.Location = new Point(4, 32);
            goalsPage.Name = "goalsPage";
            goalsPage.Padding = new Padding(3);
            goalsPage.Size = new Size(820, 435);
            goalsPage.TabIndex = 1;
            goalsPage.Text = "Цели";
            // 
            // btnDeleteGoal
            // 
            btnDeleteGoal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteGoal.Location = new Point(586, 6);
            btnDeleteGoal.Name = "btnDeleteGoal";
            btnDeleteGoal.Size = new Size(111, 29);
            btnDeleteGoal.TabIndex = 1;
            btnDeleteGoal.Text = "Удалить";
            btnDeleteGoal.UseVisualStyleBackColor = true;
            btnDeleteGoal.Click += btnDeleteGoal_Click;
            // 
            // btnAddGoal
            // 
            btnAddGoal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddGoal.Location = new Point(703, 6);
            btnAddGoal.Name = "btnAddGoal";
            btnAddGoal.Size = new Size(111, 29);
            btnAddGoal.TabIndex = 1;
            btnAddGoal.Text = "Добавить";
            btnAddGoal.UseVisualStyleBackColor = true;
            btnAddGoal.Click += btnAddGoal_Click;
            // 
            // dataGridViewGoals
            // 
            dataGridViewGoals.AllowUserToAddRows = false;
            dataGridViewGoals.AllowUserToOrderColumns = true;
            dataGridViewGoals.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewGoals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGoals.Location = new Point(7, 42);
            dataGridViewGoals.Name = "dataGridViewGoals";
            dataGridViewGoals.RowHeadersWidth = 51;
            dataGridViewGoals.Size = new Size(806, 387);
            dataGridViewGoals.TabIndex = 0;
            dataGridViewGoals.CellEndEdit += dataGridViewGoals_CellEndEdit;
            // 
            // tasksPage
            // 
            tasksPage.Controls.Add(btnDeleteTask);
            tasksPage.Controls.Add(btnAddTask);
            tasksPage.Controls.Add(dataGridViewTasks);
            tasksPage.Font = new Font("Segoe UI", 9F);
            tasksPage.Location = new Point(4, 32);
            tasksPage.Name = "tasksPage";
            tasksPage.Size = new Size(820, 435);
            tasksPage.TabIndex = 2;
            tasksPage.Text = "Задачи";
            // 
            // btnDeleteTask
            // 
            btnDeleteTask.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteTask.Location = new Point(586, 6);
            btnDeleteTask.Name = "btnDeleteTask";
            btnDeleteTask.Size = new Size(111, 29);
            btnDeleteTask.TabIndex = 1;
            btnDeleteTask.Text = "Удалить";
            btnDeleteTask.UseVisualStyleBackColor = true;
            btnDeleteTask.Click += btnDeleteTask_Click;
            // 
            // btnAddTask
            // 
            btnAddTask.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddTask.Location = new Point(703, 6);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(111, 29);
            btnAddTask.TabIndex = 1;
            btnAddTask.Text = "Добавить";
            btnAddTask.UseVisualStyleBackColor = true;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // dataGridViewTasks
            // 
            dataGridViewTasks.AllowUserToAddRows = false;
            dataGridViewTasks.AllowUserToOrderColumns = true;
            dataGridViewTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewTasks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTasks.Location = new Point(7, 42);
            dataGridViewTasks.Name = "dataGridViewTasks";
            dataGridViewTasks.RowHeadersWidth = 51;
            dataGridViewTasks.Size = new Size(806, 387);
            dataGridViewTasks.TabIndex = 0;
            dataGridViewTasks.CellEndEdit += dataGridViewTasks_CellEndEdit;
            // 
            // accountsPage
            // 
            accountsPage.Controls.Add(btnDeleteAccount);
            accountsPage.Controls.Add(btnAddAccount);
            accountsPage.Controls.Add(dataGridViewAccounts);
            accountsPage.Font = new Font("Segoe UI", 9F);
            accountsPage.Location = new Point(4, 32);
            accountsPage.Name = "accountsPage";
            accountsPage.Size = new Size(820, 435);
            accountsPage.TabIndex = 3;
            accountsPage.Text = "Счета";
            // 
            // btnDeleteAccount
            // 
            btnDeleteAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteAccount.Location = new Point(586, 6);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.Size = new Size(111, 29);
            btnDeleteAccount.TabIndex = 1;
            btnDeleteAccount.Text = "Удалить";
            btnDeleteAccount.UseVisualStyleBackColor = true;
            btnDeleteAccount.Click += btnDeleteAccount_Click;
            // 
            // btnAddAccount
            // 
            btnAddAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddAccount.Location = new Point(703, 6);
            btnAddAccount.Name = "btnAddAccount";
            btnAddAccount.Size = new Size(111, 29);
            btnAddAccount.TabIndex = 1;
            btnAddAccount.Text = "Добавить";
            btnAddAccount.UseVisualStyleBackColor = true;
            btnAddAccount.Click += btnAddAccount_Click;
            // 
            // dataGridViewAccounts
            // 
            dataGridViewAccounts.AllowUserToAddRows = false;
            dataGridViewAccounts.AllowUserToOrderColumns = true;
            dataGridViewAccounts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAccounts.Location = new Point(7, 42);
            dataGridViewAccounts.Name = "dataGridViewAccounts";
            dataGridViewAccounts.RowHeadersWidth = 51;
            dataGridViewAccounts.Size = new Size(806, 387);
            dataGridViewAccounts.TabIndex = 1;
            dataGridViewAccounts.CellEndEdit += dataGridViewAccounts_CellEndEdit;
            // 
            // operationsPage
            // 
            operationsPage.Controls.Add(btnDeleteOperation);
            operationsPage.Controls.Add(btnAddOperation);
            operationsPage.Controls.Add(dataGridViewOperations);
            operationsPage.Font = new Font("Segoe UI", 9F);
            operationsPage.Location = new Point(4, 32);
            operationsPage.Name = "operationsPage";
            operationsPage.Size = new Size(820, 435);
            operationsPage.TabIndex = 4;
            operationsPage.Text = "Операции";
            // 
            // btnDeleteOperation
            // 
            btnDeleteOperation.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteOperation.Location = new Point(586, 6);
            btnDeleteOperation.Name = "btnDeleteOperation";
            btnDeleteOperation.Size = new Size(111, 29);
            btnDeleteOperation.TabIndex = 1;
            btnDeleteOperation.Text = "Удалить";
            btnDeleteOperation.UseVisualStyleBackColor = true;
            btnDeleteOperation.Click += btnDeleteOperation_Click;
            // 
            // btnAddOperation
            // 
            btnAddOperation.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddOperation.Location = new Point(703, 6);
            btnAddOperation.Name = "btnAddOperation";
            btnAddOperation.Size = new Size(111, 29);
            btnAddOperation.TabIndex = 1;
            btnAddOperation.Text = "Добавить";
            btnAddOperation.UseVisualStyleBackColor = true;
            btnAddOperation.Click += btnAddOperation_Click;
            // 
            // dataGridViewOperations
            // 
            dataGridViewOperations.AllowUserToAddRows = false;
            dataGridViewOperations.AllowUserToOrderColumns = true;
            dataGridViewOperations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewOperations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOperations.Location = new Point(7, 42);
            dataGridViewOperations.Name = "dataGridViewOperations";
            dataGridViewOperations.RowHeadersWidth = 51;
            dataGridViewOperations.Size = new Size(806, 387);
            dataGridViewOperations.TabIndex = 1;
            dataGridViewOperations.CellEndEdit += dataGridViewOperations_CellEndEdit;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 506);
            Controls.Add(tabControl);
            Controls.Add(UserName);
            Name = "MenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ежедневник";
            Load += MenuForm_Load;
            tabControl.ResumeLayout(false);
            eventsPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEvents).EndInit();
            goalsPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewGoals).EndInit();
            tasksPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewTasks).EndInit();
            accountsPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewAccounts).EndInit();
            operationsPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOperations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label UserName;
        private TabControl tabControl;
        private TabPage eventsPage;
        private TabPage goalsPage;
        private TabPage tasksPage;
        private TabPage accountsPage;
        private TabPage operationsPage;
        private DataGridView dataGridViewEvents;
        private DataGridView dataGridViewGoals;
        private DataGridView dataGridViewTasks;
        private DataGridView dataGridViewAccounts;
        private DataGridView dataGridViewOperations;
        private Button btnAddEvent;
        private Button btnAddGoal;
        private Button btnAddTask;
        private Button btnAddAccount;
        private Button btnAddOperation;
        private Button btnDeleteEvent;
        private Button btnDeleteGoal;
        private Button btnDeleteTask;
        private Button btnDeleteAccount;
        private Button btnDeleteOperation;
    }
}