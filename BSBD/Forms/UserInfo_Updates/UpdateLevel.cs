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

        private void Confirm_Click(object sender, EventArgs e)
        {
            string selectedLevel = "Премиум";

            if (radioButton_Premium.Checked)
                selectedLevel = radioButton_Premium.Text; // "Премиум"
            else if (radioButton_Standart.Checked)
                selectedLevel = radioButton_Standart.Text; // "Обычный"

            try
            {
                UserService.UpdateLevel(User.Login, selectedLevel);

                MessageBox.Show("Уровень успешно обновлён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось обновить уровень:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
