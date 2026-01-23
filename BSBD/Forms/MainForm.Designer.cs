namespace BSBD
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            UserName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            Login = new Button();
            Password = new MaskedTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Freestyle Script", 20F);
            label1.Location = new Point(349, 198);
            label1.Name = "label1";
            label1.Size = new Size(234, 40);
            label1.TabIndex = 1;
            label1.Text = "Вход в аккаунт";
            // 
            // UserName
            // 
            UserName.Cursor = Cursors.IBeam;
            UserName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            UserName.Location = new Point(304, 253);
            UserName.MaxLength = 255;
            UserName.Name = "UserName";
            UserName.Size = new Size(323, 34);
            UserName.TabIndex = 2;
            UserName.KeyDown += UserName_KeyDown;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Freestyle Script", 12F);
            label2.Location = new Point(224, 261);
            label2.Name = "label2";
            label2.Size = new Size(62, 25);
            label2.TabIndex = 1;
            label2.Text = "Логин";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Freestyle Script", 12F);
            label3.Location = new Point(224, 301);
            label3.Name = "label3";
            label3.Size = new Size(74, 25);
            label3.TabIndex = 1;
            label3.Text = "Пароль";
            // 
            // Login
            // 
            Login.Cursor = Cursors.Hand;
            Login.Font = new Font("Segoe UI", 12F);
            Login.Location = new Point(409, 333);
            Login.Name = "Login";
            Login.Size = new Size(113, 41);
            Login.TabIndex = 4;
            Login.Text = "Войти";
            Login.UseVisualStyleBackColor = true;
            Login.Click += Login_Click;
            // 
            // Password
            // 
            Password.Cursor = Cursors.IBeam;
            Password.Font = new Font("Segoe UI", 12F);
            Password.Location = new Point(304, 293);
            Password.Name = "Password";
            Password.PasswordChar = '*';
            Password.Size = new Size(323, 34);
            Password.TabIndex = 3;
            Password.KeyDown += Password_KeyDown;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(Password);
            Controls.Add(Login);
            Controls.Add(UserName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Главная - Вход в аккаунт";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private TextBox UserName;
        private Label label2;
        private Label label3;
        private Button Login;
        private MaskedTextBox Password;
    }
}
