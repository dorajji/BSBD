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
            btnAddEvent = new Button();
            dataGridViewEvents = new DataGridView();
            goalsPage = new TabPage();
            btnAddGoal = new Button();
            dataGridViewGoals = new DataGridView();
            tasksPage = new TabPage();
            btnAddTask = new Button();
            dataGridViewTasks = new DataGridView();
            accountsPage = new TabPage();
            btnAddAccount = new Button();
            dataGridViewAccounts = new DataGridView();
            operationsPage = new TabPage();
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
            // 
            // eventsPage
            // 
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
            // 
            // tasksPage
            // 
            tasksPage.Controls.Add(btnAddTask);
            tasksPage.Controls.Add(dataGridViewTasks);
            tasksPage.Font = new Font("Segoe UI", 9F);
            tasksPage.Location = new Point(4, 32);
            tasksPage.Name = "tasksPage";
            tasksPage.Size = new Size(820, 435);
            tasksPage.TabIndex = 2;
            tasksPage.Text = "Задачи";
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
            // 
            // accountsPage
            // 
            accountsPage.Controls.Add(btnAddAccount);
            accountsPage.Controls.Add(dataGridViewAccounts);
            accountsPage.Font = new Font("Segoe UI", 9F);
            accountsPage.Location = new Point(4, 32);
            accountsPage.Name = "accountsPage";
            accountsPage.Size = new Size(820, 435);
            accountsPage.TabIndex = 3;
            accountsPage.Text = "Счета";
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
            // 
            // operationsPage
            // 
            operationsPage.Controls.Add(btnAddOperation);
            operationsPage.Controls.Add(dataGridViewOperations);
            operationsPage.Font = new Font("Segoe UI", 9F);
            operationsPage.Location = new Point(4, 32);
            operationsPage.Name = "operationsPage";
            operationsPage.Size = new Size(820, 435);
            operationsPage.TabIndex = 4;
            operationsPage.Text = "Операции";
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
    }
}