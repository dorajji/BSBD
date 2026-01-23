namespace BSBD.Forms.UserInfo_Updates
{
    partial class UpdatePassword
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
            Confirm = new Button();
            NewPassword = new TextBox();
            NewPassword_label = new Label();
            OldPassword_label = new Label();
            OldPassword = new TextBox();
            SuspendLayout();
            // 
            // Confirm
            // 
            Confirm.Font = new Font("Segoe UI", 12F);
            Confirm.Location = new Point(130, 95);
            Confirm.Name = "Confirm";
            Confirm.Size = new Size(141, 36);
            Confirm.TabIndex = 6;
            Confirm.Text = "Подтвердить";
            Confirm.UseVisualStyleBackColor = true;
            Confirm.Click += Confirm_Click;
            // 
            // NewPassword
            // 
            NewPassword.Font = new Font("Segoe UI", 12F);
            NewPassword.Location = new Point(174, 52);
            NewPassword.MaxLength = 255;
            NewPassword.Name = "NewPassword";
            NewPassword.Size = new Size(229, 34);
            NewPassword.TabIndex = 5;
            // 
            // NewPassword_label
            // 
            NewPassword_label.AutoSize = true;
            NewPassword_label.Font = new Font("Segoe UI", 12F);
            NewPassword_label.Location = new Point(12, 55);
            NewPassword_label.Name = "NewPassword_label";
            NewPassword_label.Size = new Size(151, 28);
            NewPassword_label.TabIndex = 3;
            NewPassword_label.Text = "Новый пароль:";
            // 
            // OldPassword_label
            // 
            OldPassword_label.AutoSize = true;
            OldPassword_label.Font = new Font("Segoe UI", 12F);
            OldPassword_label.Location = new Point(12, 15);
            OldPassword_label.Name = "OldPassword_label";
            OldPassword_label.Size = new Size(156, 28);
            OldPassword_label.TabIndex = 4;
            OldPassword_label.Text = "Старый пароль:";
            // 
            // OldPassword
            // 
            OldPassword.Font = new Font("Segoe UI", 12F);
            OldPassword.Location = new Point(174, 12);
            OldPassword.MaxLength = 255;
            OldPassword.Name = "OldPassword";
            OldPassword.Size = new Size(229, 34);
            OldPassword.TabIndex = 5;
            // 
            // UpdatePassword
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(422, 140);
            Controls.Add(Confirm);
            Controls.Add(OldPassword);
            Controls.Add(NewPassword);
            Controls.Add(NewPassword_label);
            Controls.Add(OldPassword_label);
            Name = "UpdatePassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Изменение пароля";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Confirm;
        private Label NewPassword_label;
        private Label OldPassword_label;
        private TextBox OldPassword;
        private TextBox NewPassword;
    }
}