using BSBD.DatabaseWorker;
using Microsoft.Data.SqlClient;

namespace BSBD.Forms.UserInfo_Updates
{
    public partial class UpdatePassword : Form
    {
        public UpdatePassword()
        {
            InitializeComponent();
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            string oldPassword = OldPassword.Text;
            string newPassword = NewPassword.Text;

            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UserService.UpdatePassword(User.Login, oldPassword, newPassword);

                MessageBox.Show("Пароль успешно обновлён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex) when (ex.Message.Contains("неверный старый пароль") || ex.Message.Contains("not found"))
            {
                MessageBox.Show("Старый пароль указан неверно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось обновить пароль:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
