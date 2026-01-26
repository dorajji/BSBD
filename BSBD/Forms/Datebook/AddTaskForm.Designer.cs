namespace BSBD.Forms.Datebook
{
    partial class AddTaskForm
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
            Add = new Button();
            DeadlineBox = new TextBox();
            NameBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            GoalIDBox = new TextBox();
            NoteBox = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // Add
            // 
            Add.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Add.Location = new Point(552, 42);
            Add.Name = "Add";
            Add.Size = new Size(145, 42);
            Add.TabIndex = 18;
            Add.Text = "Добавить";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // DeadlineBox
            // 
            DeadlineBox.Location = new Point(76, 86);
            DeadlineBox.MaxLength = 11;
            DeadlineBox.Name = "DeadlineBox";
            DeadlineBox.Size = new Size(153, 34);
            DeadlineBox.TabIndex = 16;
            // 
            // NameBox
            // 
            NameBox.Location = new Point(118, 46);
            NameBox.MaxLength = 255;
            NameBox.Name = "NameBox";
            NameBox.Size = new Size(336, 34);
            NameBox.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 89);
            label2.Name = "label2";
            label2.Size = new Size(58, 28);
            label2.TabIndex = 14;
            label2.Text = "Срок";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 49);
            label1.Name = "label1";
            label1.Size = new Size(100, 28);
            label1.TabIndex = 15;
            label1.Text = "Название";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 9);
            label3.Name = "label3";
            label3.Size = new Size(84, 28);
            label3.TabIndex = 15;
            label3.Text = "ID Цели";
            // 
            // GoalIDBox
            // 
            GoalIDBox.Location = new Point(118, 6);
            GoalIDBox.MaxLength = 255;
            GoalIDBox.Name = "GoalIDBox";
            GoalIDBox.Size = new Size(336, 34);
            GoalIDBox.TabIndex = 17;
            // 
            // NoteBox
            // 
            NoteBox.Location = new Point(103, 126);
            NoteBox.Multiline = true;
            NoteBox.Name = "NoteBox";
            NoteBox.Size = new Size(351, 34);
            NoteBox.TabIndex = 20;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 129);
            label5.Name = "label5";
            label5.Size = new Size(85, 28);
            label5.TabIndex = 19;
            label5.Text = "Заметка";
            // 
            // AddTaskForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 170);
            Controls.Add(NoteBox);
            Controls.Add(label5);
            Controls.Add(Add);
            Controls.Add(DeadlineBox);
            Controls.Add(GoalIDBox);
            Controls.Add(NameBox);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "AddTaskForm";
            Text = "Добавить задачу";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Add;
        private TextBox DeadlineBox;
        private TextBox NameBox;
        private Label label2;
        private Label label1;
        private Label label3;
        private TextBox GoalIDBox;
        private TextBox NoteBox;
        private Label label5;
    }
}