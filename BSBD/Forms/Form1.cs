using BSBD.DatabaseWorker;

namespace BSBD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            User.Login = AppSession.CurrentUser;
            UserName.Text = $"Пользователь: {User.Login}";
        }

        private void UserName_Click(object sender, EventArgs e)
        {
            UserInfo userInfo = new UserInfo();
            userInfo.Show();
        }
    }
}
