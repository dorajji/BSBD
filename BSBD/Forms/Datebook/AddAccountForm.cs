using BSBD.DatabaseWorker.InsertDb;
using BSBD.DatabaseWorker;

namespace BSBD.Forms.Datebook
{
    public partial class AddAccountForm : Form
    {
        public AddAccountForm()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            // 1. Проверка обязательного поля: Название
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название счёта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = NameBox.Text.Trim();
            string note = NoteBox.Text.Trim();

            // 2. Парсинг суммы (опционально)
            decimal? amount = null;
            if (!string.IsNullOrWhiteSpace(AmountBox.Text))
            {
                // Поддержка как точки, так и запятой как десятичного разделителя
                var amountText = AmountBox.Text.Replace('.', ',');
                if (decimal.TryParse(amountText, out decimal parsedAmount))
                {
                    amount = parsedAmount;
                }
                else
                {
                    MessageBox.Show("Неверный формат суммы. Используйте цифры и, при необходимости, запятую или точку.",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // 3. Сохранение в базу данных
            try
            {
                // Передаём текущего пользователя (User.Login) и данные
                InsertAccount.Insert(name, amount, note);

                MessageBox.Show("Счёт успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении счёта:\n{ex.Message}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
