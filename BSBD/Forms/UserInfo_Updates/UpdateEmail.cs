using BSBD.DatabaseWorker;
using Microsoft.Data.SqlClient;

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

        private void Confirm_Click(object sender, EventArgs e)
        {
            string newEmail = Email.Text.Trim();

            if (string.IsNullOrEmpty(newEmail))
            {
                MessageBox.Show("Пожалуйста, введите новый email.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                UserService.UpdateEmail(User.Login, newEmail);

                MessageBox.Show("Email успешно обновлён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                User.Email = newEmail;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Этот email уже используется другим аккаунтом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex) when (ex.Message.Contains("не найден"))
            {
                MessageBox.Show("Ваш аккаунт не найден. Попробуйте войти снова.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось обновить email:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
