using BSBD.DatabaseWorker;

namespace BSBD.Forms.UserInfo_Updates
{
    public partial class UpdateLogin : Form
    {
        public UpdateLogin()
        {
            InitializeComponent();
        }

        private void UpdateLogin_Load(object sender, EventArgs e)
        {
            OldUserName.Text = $"Старый логин: {User.Login}";
        }
    }
}
