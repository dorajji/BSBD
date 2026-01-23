namespace BSBD.Forms.UserInfo_Updates
{
    partial class UpdateLogin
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
            OldUserName = new Label();
            NewUserName = new Label();
            UserName = new TextBox();
            Confirm = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // OldUserName
            // 
            OldUserName.AutoSize = true;
            OldUserName.Font = new Font("Segoe UI", 12F);
            OldUserName.Location = new Point(12, 9);
            OldUserName.Name = "OldUserName";
            OldUserName.Size = new Size(240, 28);
            OldUserName.TabIndex = 0;
            OldUserName.Text = "Старый логин: UserName";
            // 
            // NewUserName
            // 
            NewUserName.AutoSize = true;
            NewUserName.Font = new Font("Segoe UI", 12F);
            NewUserName.Location = new Point(12, 49);
            NewUserName.Name = "NewUserName";
            NewUserName.Size = new Size(139, 28);
            NewUserName.TabIndex = 0;
            NewUserName.Text = "Новый логин:";
            // 
            // UserName
            // 
            UserName.Font = new Font("Segoe UI", 12F);
            UserName.Location = new Point(157, 46);
            UserName.MaxLength = 255;
            UserName.Name = "UserName";
            UserName.Size = new Size(229, 34);
            UserName.TabIndex = 1;
            // 
            // Confirm
            // 
            Confirm.Font = new Font("Segoe UI", 12F);
            Confirm.Location = new Point(130, 95);
            Confirm.Name = "Confirm";
            Confirm.Size = new Size(141, 36);
            Confirm.TabIndex = 2;
            Confirm.Text = "Подтвердить";
            Confirm.UseVisualStyleBackColor = true;
            Confirm.Click += Confirm_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(60, 134);
            label1.Name = "label1";
            label1.Size = new Size(279, 20);
            label1.TabIndex = 3;
            label1.Text = "лучше не использовать, все сломается";
            // 
            // UpdateLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 161);
            Controls.Add(label1);
            Controls.Add(Confirm);
            Controls.Add(UserName);
            Controls.Add(NewUserName);
            Controls.Add(OldUserName);
            Name = "UpdateLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Изменение Логина";
            Load += UpdateLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label OldUserName;
        private Label NewUserName;
        private TextBox UserName;
        private Button Confirm;
        private Label label1;
    }
}