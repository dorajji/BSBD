namespace BSBD.Forms.Datebook
{
    partial class AddEventForm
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
            label1 = new Label();
            label2 = new Label();
            label5 = new Label();
            NameBox = new TextBox();
            DateBox = new TextBox();
            NoteBox = new TextBox();
            Add = new Button();
            label3 = new Label();
            label4 = new Label();
            TimeBox = new TextBox();
            LocationBox = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(100, 28);
            label1.TabIndex = 0;
            label1.Text = "Название";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 49);
            label2.Name = "label2";
            label2.Size = new Size(54, 28);
            label2.TabIndex = 0;
            label2.Text = "Дата";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 169);
            label5.Name = "label5";
            label5.Size = new Size(85, 28);
            label5.TabIndex = 0;
            label5.Text = "Заметка";
            // 
            // NameBox
            // 
            NameBox.Location = new Point(118, 6);
            NameBox.MaxLength = 255;
            NameBox.Name = "NameBox";
            NameBox.Size = new Size(336, 34);
            NameBox.TabIndex = 1;
            // 
            // DateBox
            // 
            DateBox.Location = new Point(72, 46);
            DateBox.MaxLength = 11;
            DateBox.Name = "DateBox";
            DateBox.Size = new Size(153, 34);
            DateBox.TabIndex = 1;
            // 
            // NoteBox
            // 
            NoteBox.Location = new Point(103, 166);
            NoteBox.Multiline = true;
            NoteBox.Name = "NoteBox";
            NoteBox.Size = new Size(351, 34);
            NoteBox.TabIndex = 1;
            // 
            // Add
            // 
            Add.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Add.Location = new Point(516, 82);
            Add.Name = "Add";
            Add.Size = new Size(145, 42);
            Add.TabIndex = 2;
            Add.Text = "Добавить";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 89);
            label3.Name = "label3";
            label3.Size = new Size(69, 28);
            label3.TabIndex = 0;
            label3.Text = "Время";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 129);
            label4.Name = "label4";
            label4.Size = new Size(69, 28);
            label4.TabIndex = 0;
            label4.Text = "Место";
            // 
            // TimeBox
            // 
            TimeBox.Location = new Point(87, 86);
            TimeBox.MaxLength = 5;
            TimeBox.Name = "TimeBox";
            TimeBox.Size = new Size(97, 34);
            TimeBox.TabIndex = 1;
            // 
            // LocationBox
            // 
            LocationBox.Location = new Point(87, 126);
            LocationBox.MaxLength = 255;
            LocationBox.Name = "LocationBox";
            LocationBox.Size = new Size(367, 34);
            LocationBox.TabIndex = 1;
            // 
            // AddEventForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(716, 213);
            Controls.Add(Add);
            Controls.Add(NoteBox);
            Controls.Add(LocationBox);
            Controls.Add(TimeBox);
            Controls.Add(DateBox);
            Controls.Add(NameBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "AddEventForm";
            Text = "Добавить событие";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label5;
        private TextBox NameBox;
        private TextBox DateBox;
        private TextBox NoteBox;
        private Button Add;
        private Label label3;
        private Label label4;
        private TextBox TimeBox;
        private TextBox LocationBox;
    }
}