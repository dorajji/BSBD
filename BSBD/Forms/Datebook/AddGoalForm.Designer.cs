namespace BSBD.Forms.Datebook
{
    partial class AddGoalForm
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
            label6 = new Label();
            NoteBox = new TextBox();
            SuspendLayout();
            // 
            // Add
            // 
            Add.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Add.Location = new Point(553, 25);
            Add.Name = "Add";
            Add.Size = new Size(145, 42);
            Add.TabIndex = 13;
            Add.Text = "Добавить";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // DeadlineBox
            // 
            DeadlineBox.Location = new Point(76, 46);
            DeadlineBox.MaxLength = 11;
            DeadlineBox.Name = "DeadlineBox";
            DeadlineBox.Size = new Size(153, 34);
            DeadlineBox.TabIndex = 11;
            // 
            // NameBox
            // 
            NameBox.Location = new Point(118, 6);
            NameBox.MaxLength = 255;
            NameBox.Name = "NameBox";
            NameBox.Size = new Size(336, 34);
            NameBox.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 49);
            label2.Name = "label2";
            label2.Size = new Size(58, 28);
            label2.TabIndex = 6;
            label2.Text = "Срок";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(100, 28);
            label1.TabIndex = 7;
            label1.Text = "Название";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 89);
            label6.Name = "label6";
            label6.Size = new Size(85, 28);
            label6.TabIndex = 6;
            label6.Text = "Заметка";
            // 
            // NoteBox
            // 
            NoteBox.Location = new Point(103, 86);
            NoteBox.MaxLength = 11;
            NoteBox.Multiline = true;
            NoteBox.Name = "NoteBox";
            NoteBox.Size = new Size(351, 34);
            NoteBox.TabIndex = 11;
            // 
            // AddGoalForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(753, 134);
            Controls.Add(Add);
            Controls.Add(NoteBox);
            Controls.Add(DeadlineBox);
            Controls.Add(NameBox);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "AddGoalForm";
            Text = "Добавить цель";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Add;
        private TextBox NoteBox;
        private TextBox LocationBox;
        private TextBox TimeBox;
        private TextBox DeadlineBox;
        private TextBox NameBox;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label6;
    }
}