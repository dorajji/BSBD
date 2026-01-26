namespace BSBD
{
    partial class UserInfoForm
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
            components = new System.ComponentModel.Container();
            UserName = new Label();
            contextMenuStrip_UserName = new ContextMenuStrip(components);
            изменитьЛогинToolStripMenuItem = new ToolStripMenuItem();
            Password = new Label();
            contextMenuStrip_Password = new ContextMenuStrip(components);
            изменитьПарольToolStripMenuItem = new ToolStripMenuItem();
            AccountLevel = new Label();
            contextMenuStrip_AccountLevel = new ContextMenuStrip(components);
            изменитьУровеньАккаунтаToolStripMenuItem = new ToolStripMenuItem();
            Email = new Label();
            contextMenuStrip_Email = new ContextMenuStrip(components);
            изменитьEmailToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip_UserName.SuspendLayout();
            contextMenuStrip_Password.SuspendLayout();
            contextMenuStrip_AccountLevel.SuspendLayout();
            contextMenuStrip_Email.SuspendLayout();
            SuspendLayout();
            // 
            // UserName
            // 
            UserName.AutoSize = true;
            UserName.ContextMenuStrip = contextMenuStrip_UserName;
            UserName.Font = new Font("Segoe UI", 12F);
            UserName.Location = new Point(9, 9);
            UserName.Name = "UserName";
            UserName.Size = new Size(240, 28);
            UserName.TabIndex = 0;
            UserName.Text = "Пользователь: UserName";
            // 
            // contextMenuStrip_UserName
            // 
            contextMenuStrip_UserName.ImageScalingSize = new Size(20, 20);
            contextMenuStrip_UserName.Items.AddRange(new ToolStripItem[] { изменитьЛогинToolStripMenuItem });
            contextMenuStrip_UserName.Name = "contextMenuStrip_UserName";
            contextMenuStrip_UserName.Size = new Size(193, 28);
            // 
            // изменитьЛогинToolStripMenuItem
            // 
            изменитьЛогинToolStripMenuItem.Name = "изменитьЛогинToolStripMenuItem";
            изменитьЛогинToolStripMenuItem.Size = new Size(192, 24);
            изменитьЛогинToolStripMenuItem.Text = "Изменить логин";
            изменитьЛогинToolStripMenuItem.Click += изменитьЛогинToolStripMenuItem_Click;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.ContextMenuStrip = contextMenuStrip_Password;
            Password.Font = new Font("Segoe UI", 12F);
            Password.Location = new Point(9, 89);
            Password.Name = "Password";
            Password.Size = new Size(171, 28);
            Password.TabIndex = 0;
            Password.Text = "Пароль: Password";
            // 
            // contextMenuStrip_Password
            // 
            contextMenuStrip_Password.ImageScalingSize = new Size(20, 20);
            contextMenuStrip_Password.Items.AddRange(new ToolStripItem[] { изменитьПарольToolStripMenuItem });
            contextMenuStrip_Password.Name = "contextMenuStrip_Password";
            contextMenuStrip_Password.Size = new Size(203, 28);
            // 
            // изменитьПарольToolStripMenuItem
            // 
            изменитьПарольToolStripMenuItem.Name = "изменитьПарольToolStripMenuItem";
            изменитьПарольToolStripMenuItem.Size = new Size(202, 24);
            изменитьПарольToolStripMenuItem.Text = "Изменить пароль";
            изменитьПарольToolStripMenuItem.Click += изменитьПарольToolStripMenuItem_Click;
            // 
            // AccountLevel
            // 
            AccountLevel.AutoSize = true;
            AccountLevel.ContextMenuStrip = contextMenuStrip_AccountLevel;
            AccountLevel.Font = new Font("Segoe UI", 12F);
            AccountLevel.Location = new Point(9, 129);
            AccountLevel.Name = "AccountLevel";
            AccountLevel.Size = new Size(300, 28);
            AccountLevel.TabIndex = 0;
            AccountLevel.Text = "Уровень аккаунта: AccountLevel";
            // 
            // contextMenuStrip_AccountLevel
            // 
            contextMenuStrip_AccountLevel.ImageScalingSize = new Size(20, 20);
            contextMenuStrip_AccountLevel.Items.AddRange(new ToolStripItem[] { изменитьУровеньАккаунтаToolStripMenuItem });
            contextMenuStrip_AccountLevel.Name = "contextMenuStrip_AccountLevel";
            contextMenuStrip_AccountLevel.Size = new Size(274, 28);
            // 
            // изменитьУровеньАккаунтаToolStripMenuItem
            // 
            изменитьУровеньАккаунтаToolStripMenuItem.Name = "изменитьУровеньАккаунтаToolStripMenuItem";
            изменитьУровеньАккаунтаToolStripMenuItem.Size = new Size(273, 24);
            изменитьУровеньАккаунтаToolStripMenuItem.Text = "Изменить уровень аккаунта";
            изменитьУровеньАккаунтаToolStripMenuItem.Click += изменитьУровеньАккаунтаToolStripMenuItem_Click;
            // 
            // Email
            // 
            Email.AutoSize = true;
            Email.ContextMenuStrip = contextMenuStrip_Email;
            Email.Font = new Font("Segoe UI", 12F);
            Email.Location = new Point(9, 49);
            Email.Name = "Email";
            Email.Size = new Size(115, 28);
            Email.TabIndex = 0;
            Email.Text = "Email: Email";
            // 
            // contextMenuStrip_Email
            // 
            contextMenuStrip_Email.ImageScalingSize = new Size(20, 20);
            contextMenuStrip_Email.Items.AddRange(new ToolStripItem[] { изменитьEmailToolStripMenuItem });
            contextMenuStrip_Email.Name = "contextMenuStrip_Email";
            contextMenuStrip_Email.Size = new Size(189, 28);
            // 
            // изменитьEmailToolStripMenuItem
            // 
            изменитьEmailToolStripMenuItem.Name = "изменитьEmailToolStripMenuItem";
            изменитьEmailToolStripMenuItem.Size = new Size(188, 24);
            изменитьEmailToolStripMenuItem.Text = "Изменить Email";
            изменитьEmailToolStripMenuItem.Click += изменитьEmailToolStripMenuItem_Click;
            // 
            // UserInfoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(629, 175);
            Controls.Add(AccountLevel);
            Controls.Add(Email);
            Controls.Add(Password);
            Controls.Add(UserName);
            Name = "UserInfoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Информация о пользователе";
            Load += UserInfo_Load;
            contextMenuStrip_UserName.ResumeLayout(false);
            contextMenuStrip_Password.ResumeLayout(false);
            contextMenuStrip_AccountLevel.ResumeLayout(false);
            contextMenuStrip_Email.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label UserName;
        private Label Password;
        private Label AccountLevel;
        private Label Email;
        private ContextMenuStrip contextMenuStrip_UserName;
        private ToolStripMenuItem изменитьЛогинToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip_Password;
        private ToolStripMenuItem изменитьПарольToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip_AccountLevel;
        private ToolStripMenuItem изменитьУровеньАккаунтаToolStripMenuItem;
        private ContextMenuStrip contextMenuStrip_Email;
        private ToolStripMenuItem изменитьEmailToolStripMenuItem;
    }
}