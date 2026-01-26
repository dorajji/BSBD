using BSBD.DatabaseWorker.InsertDb;
using BSBD.DatabaseWorker;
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
    public partial class AddEventForm : Form
    {
        public AddEventForm()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            // 1. Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название события.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DateBox.Text))
            {
                MessageBox.Show("Укажите дату события.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = NameBox.Text.Trim();
            string location = LocationBox.Text.Trim();
            string note = NoteBox.Text.Trim();

            // 2. Парсинг даты
            if (!DateTime.TryParseExact(DateBox.Text, "dd.MM.yyyy", null,
                System.Globalization.DateTimeStyles.None, out DateTime date))
            {
                MessageBox.Show("Неверный формат даты. Используйте дд.мм.гггг",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Парсинг времени (опционально)
            TimeSpan? time = null;
            if (!string.IsNullOrWhiteSpace(TimeBox.Text))
            {
                // Поддерживаем форматы: "14:30", "14.30", "1430"
                string timeText = TimeBox.Text.Replace('.', ':');
                if (timeText.Length == 4 && !timeText.Contains(":"))
                    timeText = timeText.Insert(2, ":"); // "1430" → "14:30"

                if (TimeSpan.TryParseExact(timeText, @"hh\:mm", null, out TimeSpan parsedTime))
                {
                    time = parsedTime;
                }
                else
                {
                    MessageBox.Show("Неверный формат времени. Используйте чч:мм",
                                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // 4. Сохранение в базу данных
            try
            {
                InsertEvent.Insert(name, date, time, location, note);

                MessageBox.Show("Событие успешно добавлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении события:\n{ex.Message}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
