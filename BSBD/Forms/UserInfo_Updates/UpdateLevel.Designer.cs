namespace BSBD.Forms.UserInfo_Updates
{
    partial class UpdateLevel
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
            radioButton_Premium = new RadioButton();
            radioButton_Standart = new RadioButton();
            Confirm = new Button();
            SuspendLayout();
            // 
            // radioButton_Premium
            // 
            radioButton_Premium.AutoSize = true;
            radioButton_Premium.Font = new Font("Segoe UI", 12F);
            radioButton_Premium.Location = new Point(12, 12);
            radioButton_Premium.Name = "radioButton_Premium";
            radioButton_Premium.Size = new Size(119, 32);
            radioButton_Premium.TabIndex = 0;
            radioButton_Premium.TabStop = true;
            radioButton_Premium.Text = "Премиум";
            radioButton_Premium.UseVisualStyleBackColor = true;
            // 
            // radioButton_Standart
            // 
            radioButton_Standart.AutoSize = true;
            radioButton_Standart.Font = new Font("Segoe UI", 12F);
            radioButton_Standart.Location = new Point(12, 50);
            radioButton_Standart.Name = "radioButton_Standart";
            radioButton_Standart.Size = new Size(123, 32);
            radioButton_Standart.TabIndex = 0;
            radioButton_Standart.TabStop = true;
            radioButton_Standart.Text = "Обычный";
            radioButton_Standart.UseVisualStyleBackColor = true;
            // 
            // Confirm
            // 
            Confirm.Font = new Font("Segoe UI", 12F);
            Confirm.Location = new Point(130, 88);
            Confirm.Name = "Confirm";
            Confirm.Size = new Size(141, 36);
            Confirm.TabIndex = 7;
            Confirm.Text = "Подтвердить";
            Confirm.UseVisualStyleBackColor = true;
            Confirm.Click += Confirm_Click;
            // 
            // UpdateLevel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 136);
            Controls.Add(Confirm);
            Controls.Add(radioButton_Standart);
            Controls.Add(radioButton_Premium);
            Name = "UpdateLevel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Изменение Уровня аккаунта";
            Load += UpdateLevel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton radioButton_Premium;
        private RadioButton radioButton_Standart;
        private Button Confirm;
    }
}