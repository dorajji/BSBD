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
    public partial class AddGoalForm : Form
    {
        public AddGoalForm()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            // 1. Проверка обязательного поля: Название
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название цели.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = NameBox.Text.Trim();
            string note = NoteBox.Text.Trim();

            // 2. Парсинг даты срока (опционально)
            DateTime? deadline = null;
            if (!string.IsNullOrWhiteSpace(DeadlineBox.Text))
            {
                if (DateTime.TryParseExact(DeadlineBox.Text, "dd.MM.yyyy", null,
                    System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                {
                    deadline = parsedDate;
                }
                else
                {
                    MessageBox.Show("Неверный формат даты. Используйте дд.мм.гггг",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // 3. Сохранение в базу данных
            try
            {
                InsertGoal.Insert(name, deadline ?? DateTime.Today, "", note);

                MessageBox.Show("Цель успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении цели:\n{ex.Message}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
