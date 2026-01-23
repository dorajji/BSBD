using BSBD.DatabaseWorker;

namespace BSBD.Forms.UserInfo_Updates
{
    public partial class UpdateEmail : Form
    {
        public UpdateEmail()
        {
            InitializeComponent();
        }

        private void UpdateEmail_Load(object sender, EventArgs e)
        {
            OldEmail.Text = $"Старая почта: {User.Email}";
        }
    }
}
