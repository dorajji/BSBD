namespace BSBD.Forms.Datebook
{
    partial class AddOperationForm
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
            NoteBox = new TextBox();
            AmountBox = new TextBox();
            label5 = new Label();
            label2 = new Label();
            label3 = new Label();
            DateBox = new TextBox();
            label4 = new Label();
            CategoryBox = new TextBox();
            label6 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            label7 = new Label();
            AccountIDBox = new TextBox();
            SuspendLayout();
            // 
            // Add
            // 
            Add.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Add.Location = new Point(517, 98);
            Add.Name = "Add";
            Add.Size = new Size(145, 42);
            Add.TabIndex = 20;
            Add.Text = "Добавить";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // NoteBox
            // 
            NoteBox.Location = new Point(103, 206);
            NoteBox.Multiline = true;
            NoteBox.Name = "NoteBox";
            NoteBox.Size = new Size(351, 34);
            NoteBox.TabIndex = 17;
            // 
            // AmountBox
            // 
            AmountBox.Location = new Point(90, 86);
            AmountBox.MaxLength = 11;
            AmountBox.Name = "AmountBox";
            AmountBox.Size = new Size(219, 34);
            AmountBox.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 209);
            label5.Name = "label5";
            label5.Size = new Size(85, 28);
            label5.TabIndex = 14;
            label5.Text = "Заметка";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 89);
            label2.Name = "label2";
            label2.Size = new Size(72, 28);
            label2.TabIndex = 15;
            label2.Text = "Сумма";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 49);
            label3.Name = "label3";
            label3.Size = new Size(54, 28);
            label3.TabIndex = 15;
            label3.Text = "Дата";
            // 
            // DateBox
            // 
            DateBox.Location = new Point(90, 46);
            DateBox.MaxLength = 11;
            DateBox.Name = "DateBox";
            DateBox.Size = new Size(219, 34);
            DateBox.TabIndex = 18;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 129);
            label4.Name = "label4";
            label4.Size = new Size(106, 28);
            label4.TabIndex = 14;
            label4.Text = "Категория";
            // 
            // CategoryBox
            // 
            CategoryBox.Location = new Point(118, 126);
            CategoryBox.Multiline = true;
            CategoryBox.Name = "CategoryBox";
            CategoryBox.Size = new Size(351, 34);
            CategoryBox.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 169);
            label6.Name = "label6";
            label6.Size = new Size(46, 28);
            label6.TabIndex = 14;
            label6.Text = "Тип";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(64, 167);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(91, 32);
            radioButton1.TabIndex = 21;
            radioButton1.TabStop = true;
            radioButton1.Text = "Доход";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(161, 167);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(95, 32);
            radioButton2.TabIndex = 21;
            radioButton2.TabStop = true;
            radioButton2.Text = "Расход";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 9);
            label7.Name = "label7";
            label7.Size = new Size(87, 28);
            label7.TabIndex = 16;
            label7.Text = "ID Счета";
            // 
            // AccountIDBox
            // 
            AccountIDBox.Location = new Point(118, 6);
            AccountIDBox.MaxLength = 255;
            AccountIDBox.Name = "AccountIDBox";
            AccountIDBox.Size = new Size(336, 34);
            AccountIDBox.TabIndex = 19;
            // 
            // AddOperationForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(698, 251);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(Add);
            Controls.Add(CategoryBox);
            Controls.Add(NoteBox);
            Controls.Add(DateBox);
            Controls.Add(AmountBox);
            Controls.Add(label6);
            Controls.Add(AccountIDBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label7);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "AddOperationForm";
            Text = "Добавить операцию";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Add;
        private TextBox NoteBox;
        private TextBox AmountBox;
        private Label label5;
        private Label label2;
        private Label label3;
        private TextBox DateBox;
        private Label label4;
        private TextBox CategoryBox;
        private Label label6;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Label label7;
        private TextBox AccountIDBox;
    }
}