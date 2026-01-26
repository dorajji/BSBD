namespace BSBD.Forms.Datebook
{
    partial class AddAccountForm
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
            NameBox = new TextBox();
            label5 = new Label();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // Add
            // 
            Add.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Add.Location = new Point(524, 42);
            Add.Name = "Add";
            Add.Size = new Size(145, 42);
            Add.TabIndex = 13;
            Add.Text = "Добавить";
            Add.UseVisualStyleBackColor = true;
            Add.Click += Add_Click;
            // 
            // NoteBox
            // 
            NoteBox.Location = new Point(103, 86);
            NoteBox.Multiline = true;
            NoteBox.Name = "NoteBox";
            NoteBox.Size = new Size(351, 34);
            NoteBox.TabIndex = 8;
            // 
            // AmountBox
            // 
            AmountBox.Location = new Point(90, 46);
            AmountBox.MaxLength = 11;
            AmountBox.Name = "AmountBox";
            AmountBox.Size = new Size(219, 34);
            AmountBox.TabIndex = 11;
            // 
            // NameBox
            // 
            NameBox.Location = new Point(118, 6);
            NameBox.MaxLength = 255;
            NameBox.Name = "NameBox";
            NameBox.Size = new Size(336, 34);
            NameBox.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 89);
            label5.Name = "label5";
            label5.Size = new Size(85, 28);
            label5.TabIndex = 3;
            label5.Text = "Заметка";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 49);
            label2.Name = "label2";
            label2.Size = new Size(72, 28);
            label2.TabIndex = 6;
            label2.Text = "Сумма";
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
            // AddAccountForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(745, 133);
            Controls.Add(Add);
            Controls.Add(NoteBox);
            Controls.Add(AmountBox);
            Controls.Add(NameBox);
            Controls.Add(label5);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "AddAccountForm";
            Text = "Добавить счет";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Add;
        private TextBox NoteBox;
        private TextBox AmountBox;
        private TextBox NameBox;
        private Label label5;
        private Label label2;
        private Label label1;
    }
}