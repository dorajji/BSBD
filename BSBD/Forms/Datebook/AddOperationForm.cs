using BSBD.DatabaseWorker.InsertDb;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BSBD.Forms.Datebook
{
    public partial class AddOperationForm : Form
    {
        public AddOperationForm()
        {
            InitializeComponent();
            radioButton1.Checked = true;
        }
        private void Add_Click(object sender, EventArgs e)
        {
            // 1. Валидация обязательных полей
            if (string.IsNullOrWhiteSpace(AccountIDBox.Text))
            {
                MessageBox.Show("Укажите ID счёта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(AccountIDBox.Text, out int accountId))
            {
                MessageBox.Show("ID счёта должен быть целым числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DateBox.Text))
            {
                MessageBox.Show("Укажите дату.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DateTime.TryParseExact(DateBox.Text, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
            {
                MessageBox.Show("Неверный формат даты. Используйте дд.мм.гггг", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(CategoryBox.Text))
            {
                MessageBox.Show("Укажите категорию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Выберите тип операции: Доход или Расход.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Получаем данные
            string type = radioButton1.Checked ? "Доход" : "Расход";
            string category = CategoryBox.Text.Trim();
            string note = NoteBox.Text.Trim();

            decimal? amount = null;
            if (!string.IsNullOrWhiteSpace(AmountBox.Text))
            {
                if (decimal.TryParse(AmountBox.Text.Replace('.', ','), out decimal a))
                    amount = a;
                else
                {
                    MessageBox.Show("Неверный формат суммы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // 3. Сохраняем в БД
            try
            {
                InsertOperation.Insert(accountId, date, amount, category, type, note);
                MessageBox.Show("Операция успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении операции:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
