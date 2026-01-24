using BSBD.DatabaseWorker;
using BSBD.Forms.UserInfo_Updates;

namespace BSBD
{
    public partial class UserInfoForm : Form
    {
        public UserInfoForm()
        {
            InitializeComponent();
        }

        private void UserInfo_Load(object sender, EventArgs e)
        {
            User.Email = UserService.GetUserEmail(User.Login);
            User.AccountLevel = UserService.GetUserAccountLevel(User.Login);

            UserName.Text = $"Пользователь: {User.Login}";
            Email.Text = $"Email: {User.Email}";
            Password.Text = $"Пароль: {UserService.GetUserPassword(User.Login)}";
            AccountLevel.Text = $"Уровень аккаунта: {User.AccountLevel}";
        }

        private void изменитьЛогинToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            UpdateLogin updlogin = new UpdateLogin();
            updlogin.ShowDialog();
        }

        private void изменитьEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            UpdateEmail updemail = new UpdateEmail();
            updemail.ShowDialog();
        }

        private void изменитьПарольToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            UpdatePassword updpassword = new UpdatePassword();
            updpassword.ShowDialog();
        }

        private void изменитьУровеньАккаунтаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            UpdateLevel updlevel = new UpdateLevel();
            updlevel.ShowDialog();
        }
    }
}
