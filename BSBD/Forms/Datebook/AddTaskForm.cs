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
    public partial class AddTaskForm : Form
    {
        public AddTaskForm()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            // 1. Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(GoalIDBox.Text))
            {
                MessageBox.Show("Укажите ID цели.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(GoalIDBox.Text, out int goalId))
            {
                MessageBox.Show("ID цели должен быть целым числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название задачи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                // Передаём: GoalID, Название, Срок (или сегодня), Завершённость ("0"), Заметку
                InsertTask.Insert(goalId, name, deadline ?? DateTime.Today, "", note);

                MessageBox.Show("Задача успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении задачи:\n{ex.Message}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
