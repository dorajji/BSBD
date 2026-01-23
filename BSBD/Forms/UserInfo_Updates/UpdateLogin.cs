using BSBD.DatabaseWorker;
using Microsoft.Data.SqlClient;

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

        private void Confirm_Click(object sender, EventArgs e)
        {
            string newLogin = UserName.Text.Trim();

            if (string.IsNullOrEmpty(newLogin))
            {
                MessageBox.Show("Пожалуйста, введите новый логин.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UserService.UpdateLogin(User.Login, newLogin);

                MessageBox.Show("Логин успешно обновлён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                User.Login = newLogin;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Такой логин уже используется.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось обновить логин:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
