namespace BSBD
{
    partial class Form1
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
            Events = new Label();
            Accounts = new Label();
            Goals = new Label();
            Tasks = new Label();
            Operations = new Label();
            dataGridView1 = new DataGridView();
            UserName = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Events
            // 
            Events.AutoSize = true;
            Events.Cursor = Cursors.Hand;
            Events.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Events.Location = new Point(12, 9);
            Events.Name = "Events";
            Events.Size = new Size(97, 28);
            Events.TabIndex = 1;
            Events.Text = "События";
            // 
            // Accounts
            // 
            Accounts.AutoSize = true;
            Accounts.Cursor = Cursors.Hand;
            Accounts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Accounts.Location = new Point(12, 93);
            Accounts.Name = "Accounts";
            Accounts.Size = new Size(67, 28);
            Accounts.TabIndex = 4;
            Accounts.Text = "Счета";
            // 
            // Goals
            // 
            Goals.AutoSize = true;
            Goals.Cursor = Cursors.Hand;
            Goals.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Goals.Location = new Point(12, 37);
            Goals.Name = "Goals";
            Goals.Size = new Size(64, 28);
            Goals.TabIndex = 2;
            Goals.Text = "Цели";
            // 
            // Tasks
            // 
            Tasks.AutoSize = true;
            Tasks.Cursor = Cursors.Hand;
            Tasks.Font = new Font("Segoe UI", 12F);
            Tasks.Location = new Point(62, 65);
            Tasks.Name = "Tasks";
            Tasks.Size = new Size(77, 28);
            Tasks.TabIndex = 3;
            Tasks.Text = "Задачи";
            // 
            // Operations
            // 
            Operations.AutoSize = true;
            Operations.Cursor = Cursors.Hand;
            Operations.Font = new Font("Segoe UI", 12F);
            Operations.Location = new Point(62, 121);
            Operations.Name = "Operations";
            Operations.Size = new Size(107, 28);
            Operations.TabIndex = 5;
            Operations.Text = "Операции";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 157);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(890, 431);
            dataGridView1.TabIndex = 6;
            // 
            // UserName
            // 
            UserName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            UserName.AutoSize = true;
            UserName.Cursor = Cursors.Hand;
            UserName.Font = new Font("Segoe UI", 10F);
            UserName.Location = new Point(812, 9);
            UserName.Name = "UserName";
            UserName.Size = new Size(90, 23);
            UserName.TabIndex = 0;
            UserName.Text = "UserName";
            UserName.Click += UserName_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(UserName);
            Controls.Add(dataGridView1);
            Controls.Add(Tasks);
            Controls.Add(Operations);
            Controls.Add(Goals);
            Controls.Add(Accounts);
            Controls.Add(Events);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Events;
        private Label Accounts;
        private Label Goals;
        private Label Tasks;
        private Label Operations;
        private DataGridView dataGridView1;
        private Label UserName;
    }
}