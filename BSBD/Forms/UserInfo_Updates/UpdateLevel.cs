using BSBD.DatabaseWorker;

namespace BSBD.Forms.UserInfo_Updates
{
    public partial class UpdateLevel : Form
    {
        public UpdateLevel()
        {
            InitializeComponent();
        }

        private void UpdateLevel_Load(object sender, EventArgs e)
        {
            if (User.AccountLevel == "Премиум")
            {
                radioButton_Premium.Checked = true;
            }
            else
            {
                radioButton_Standart.Checked = true;
            }
        }
    }
}
