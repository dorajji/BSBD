namespace BSBD.Forms.UserInfo_Updates
{
    partial class UpdateEmail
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
            Email = new TextBox();
            NewEmail = new Label();
            OldEmail = new Label();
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
            // Email
            // 
            Email.Font = new Font("Segoe UI", 12F);
            Email.Location = new Point(149, 46);
            Email.MaxLength = 255;
            Email.Name = "Email";
            Email.Size = new Size(237, 34);
            Email.TabIndex = 5;
            // 
            // NewEmail
            // 
            NewEmail.AutoSize = true;
            NewEmail.Font = new Font("Segoe UI", 12F);
            NewEmail.Location = new Point(12, 49);
            NewEmail.Name = "NewEmail";
            NewEmail.Size = new Size(131, 28);
            NewEmail.TabIndex = 3;
            NewEmail.Text = "Новая почта:";
            // 
            // OldEmail
            // 
            OldEmail.AutoSize = true;
            OldEmail.Font = new Font("Segoe UI", 12F);
            OldEmail.Location = new Point(12, 9);
            OldEmail.Name = "OldEmail";
            OldEmail.Size = new Size(188, 28);
            OldEmail.TabIndex = 4;
            OldEmail.Text = "Старая почта: Email";
            // 
            // UpdateEmail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 147);
            Controls.Add(Confirm);
            Controls.Add(Email);
            Controls.Add(NewEmail);
            Controls.Add(OldEmail);
            Name = "UpdateEmail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Изменение Почты";
            Load += UpdateEmail_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Confirm;
        private TextBox Email;
        private Label NewEmail;
        private Label OldEmail;
    }
}