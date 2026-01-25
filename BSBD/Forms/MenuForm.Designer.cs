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
            Apply_Events = new Button();
            dataGridViewEvents = new DataGridView();
            goalsPage = new TabPage();
            Apply_Goals = new Button();
            dataGridViewGoals = new DataGridView();
            tasksPage = new TabPage();
            Apply_Tasks = new Button();
            dataGridViewTasks = new DataGridView();
            accountsPage = new TabPage();
            Apply_Accounts = new Button();
            dataGridViewAccounts = new DataGridView();
            operationsPage = new TabPage();
            Apply_Operations = new Button();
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
            eventsPage.Controls.Add(Apply_Events);
            eventsPage.Controls.Add(dataGridViewEvents);
            eventsPage.Font = new Font("Segoe UI", 9F);
            eventsPage.Location = new Point(4, 32);
            eventsPage.Name = "eventsPage";
            eventsPage.Padding = new Padding(3);
            eventsPage.Size = new Size(820, 435);
            eventsPage.TabIndex = 0;
            eventsPage.Text = "События";
            // 
            // Apply_Events
            // 
            Apply_Events.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Apply_Events.Location = new Point(703, 6);
            Apply_Events.Name = "Apply_Events";
            Apply_Events.Size = new Size(111, 29);
            Apply_Events.TabIndex = 1;
            Apply_Events.Text = "Обновить";
            Apply_Events.UseVisualStyleBackColor = true;
            // 
            // dataGridViewEvents
            // 
            dataGridViewEvents.AllowUserToOrderColumns = true;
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
            goalsPage.Controls.Add(Apply_Goals);
            goalsPage.Controls.Add(dataGridViewGoals);
            goalsPage.Font = new Font("Segoe UI", 9F);
            goalsPage.Location = new Point(4, 32);
            goalsPage.Name = "goalsPage";
            goalsPage.Padding = new Padding(3);
            goalsPage.Size = new Size(820, 435);
            goalsPage.TabIndex = 1;
            goalsPage.Text = "Цели";
            // 
            // Apply_Goals
            // 
            Apply_Goals.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Apply_Goals.Location = new Point(703, 6);
            Apply_Goals.Name = "Apply_Goals";
            Apply_Goals.Size = new Size(111, 29);
            Apply_Goals.TabIndex = 1;
            Apply_Goals.Text = "Обновить";
            Apply_Goals.UseVisualStyleBackColor = true;
            // 
            // dataGridViewGoals
            // 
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
            tasksPage.Controls.Add(Apply_Tasks);
            tasksPage.Controls.Add(dataGridViewTasks);
            tasksPage.Font = new Font("Segoe UI", 9F);
            tasksPage.Location = new Point(4, 32);
            tasksPage.Name = "tasksPage";
            tasksPage.Size = new Size(820, 435);
            tasksPage.TabIndex = 2;
            tasksPage.Text = "Задачи";
            // 
            // Apply_Tasks
            // 
            Apply_Tasks.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Apply_Tasks.Location = new Point(703, 6);
            Apply_Tasks.Name = "Apply_Tasks";
            Apply_Tasks.Size = new Size(111, 29);
            Apply_Tasks.TabIndex = 1;
            Apply_Tasks.Text = "Обновить";
            Apply_Tasks.UseVisualStyleBackColor = true;
            // 
            // dataGridViewTasks
            // 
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
            accountsPage.Controls.Add(Apply_Accounts);
            accountsPage.Controls.Add(dataGridViewAccounts);
            accountsPage.Font = new Font("Segoe UI", 9F);
            accountsPage.Location = new Point(4, 32);
            accountsPage.Name = "accountsPage";
            accountsPage.Size = new Size(820, 435);
            accountsPage.TabIndex = 3;
            accountsPage.Text = "Счета";
            // 
            // Apply_Accounts
            // 
            Apply_Accounts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Apply_Accounts.Location = new Point(703, 6);
            Apply_Accounts.Name = "Apply_Accounts";
            Apply_Accounts.Size = new Size(111, 29);
            Apply_Accounts.TabIndex = 1;
            Apply_Accounts.Text = "Обновить";
            Apply_Accounts.UseVisualStyleBackColor = true;
            // 
            // dataGridViewAccounts
            // 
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
            operationsPage.Controls.Add(Apply_Operations);
            operationsPage.Controls.Add(dataGridViewOperations);
            operationsPage.Font = new Font("Segoe UI", 9F);
            operationsPage.Location = new Point(4, 32);
            operationsPage.Name = "operationsPage";
            operationsPage.Size = new Size(820, 435);
            operationsPage.TabIndex = 4;
            operationsPage.Text = "Операции";
            // 
            // Apply_Operations
            // 
            Apply_Operations.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Apply_Operations.Location = new Point(703, 6);
            Apply_Operations.Name = "Apply_Operations";
            Apply_Operations.Size = new Size(111, 29);
            Apply_Operations.TabIndex = 1;
            Apply_Operations.Text = "Обновить";
            Apply_Operations.UseVisualStyleBackColor = true;
            // 
            // dataGridViewOperations
            // 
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
            Load += Form1_Load;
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
        private Button Apply_Events;
        private Button Apply_Goals;
        private Button Apply_Tasks;
        private Button Apply_Accounts;
        private Button Apply_Operations;
    }
}